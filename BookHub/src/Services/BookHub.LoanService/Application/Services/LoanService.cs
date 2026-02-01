using BookHub.LoanService.Domain.Entities;
using BookHub.LoanService.Domain.Ports;
using BookHub.Shared.DTOs;
using Microsoft.EntityFrameworkCore.Query;
using System.Threading.Tasks;

namespace BookHub.LoanService.Application.Services;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken cancellationToken = default);
    Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<LoanDto>> GetOverdueLoansAsync(CancellationToken cancellationToken = default);
    Task<LoanDto> CreateLoanAsync(CreateLoanDto dto, CancellationToken cancellationToken = default);
    Task<LoanDto?> ReturnLoanAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LoanDto?> GetActiveByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task<int> GetActiveLoansCountByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<LoanDto>> GetAllByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
}

public class LoanService(
    ILoanRepository repository,
    ICatalogServiceClient catalogClient,
    IUserServiceClient userClient,
    ILogger<LoanService> logger) : ILoanService
{
    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await repository.GetAllAsync(cancellationToken);
        return loans.Select(MapToDto);
    }

    public async Task<LoanDto?> GetLoanByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var loan = await repository.GetByIdAsync(id, cancellationToken);
        return loan == null ? null : MapToDto(loan);
    }

    public async Task<IEnumerable<LoanDto>> GetLoansByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var loans = await repository.GetByUserIdAsync(userId, cancellationToken);
        return loans.Select(MapToDto);
    }

    public async Task<IEnumerable<LoanDto>> GetOverdueLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await repository.GetOverdueLoansAsync();

        return loans.Select(MapToDto);
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto dto, CancellationToken cancellationToken = default)
    {
        UserDto? user = await userClient.GetUserAsync(dto.UserId, cancellationToken) ?? throw new InvalidOperationException($"An error occured while getting user: {dto.UserId}");

        int currentLoansCount = await GetActiveLoansCountByUserAsync(dto.UserId, cancellationToken);

        if (currentLoansCount >= 5)
        {
            throw new InvalidOperationException($"User cannot borrow more than 5 books. Current book borrowed : {currentLoansCount}");
        }

        BookDto? book = await catalogClient.GetBookAsync(dto.BookId, cancellationToken) ?? throw new InvalidOperationException($"An error occured while getting book: {dto.BookId}");

        LoanDto? activeLoan = await GetActiveByBookIdAsync(dto.BookId, cancellationToken) ?? throw new InvalidOperationException($"Book {dto.BookId} is already borrowed");

        bool IsBookAvailable = await catalogClient.DecrementAvailabilityAsync(dto.BookId, cancellationToken);

        if (!IsBookAvailable)
        {
            throw new InvalidOperationException($"Book {dto.BookId} does not have any available coppy");
        }

        var loan = await repository.AddAsync(Loan.Create(dto.UserId, dto.BookId, book.Title, user.Email), cancellationToken);

        return MapToDto(loan);
    }

    public async Task<LoanDto?> ReturnLoanAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Loan? loan = await repository.GetByIdAsync(id, cancellationToken) ?? throw new InvalidOperationException($"Not found loan: {id}");

        loan.Return();

        return MapToDto(await repository.UpdateAsync(loan, cancellationToken)); 

    }
    public async Task<LoanDto?> GetActiveByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var loan = await repository.GetActiveByBookIdAsync(bookId, cancellationToken);

        return loan == null ? null : MapToDto(loan);
    }

    public async Task<int> GetActiveLoansCountByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await repository.GetActiveLoansCountByUserAsync(userId, cancellationToken);
    }

    public async Task<IEnumerable<LoanDto>> GetAllByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var loans = await repository.GetAllByBookIdAsync(bookId, cancellationToken);

        return loans.Select(MapToDto);
    }

    private static LoanDto MapToDto(Loan loan) => new(
        loan.Id,
        loan.UserId,
        loan.BookId,
        loan.BookTitle,
        loan.UserEmail,
        loan.LoanDate,
        loan.DueDate,
        loan.ReturnDate,
        (Shared.DTOs.LoanStatus)(int)loan.Status,
        loan.IsOverdue ? loan.CalculatePenalty() : loan.PenaltyAmount
    );


}
