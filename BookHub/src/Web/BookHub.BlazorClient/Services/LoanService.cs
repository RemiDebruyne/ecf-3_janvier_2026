using BookHub.Shared.DTOs;
using System.Net.Http.Json;

namespace BookHub.BlazorClient.Services;

public class LoanService(HttpClient httpClient) : ILoanService
{
    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto)
    {
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/Loans", createLoanDto);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        return await response.Content.ReadFromJsonAsync<LoanDto>();
    }

    public async Task<IEnumerable<LoanDto>> GetAllByBookId(Guid bookId)
    {
        var response = await httpClient.GetFromJsonAsync<IEnumerable<LoanDto>>($"api/Loans/books/{bookId}");
        return response ?? [];
    }

    public Task<IEnumerable<LoanDto>> GetOverdueLoansAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<LoanDto>> GetUserLoansAsync(Guid userId)
    {
        throw new NotImplementedException();
    }

    public Task<LoanDto?> ReturnLoanAsync(Guid loanId)
    {
        throw new NotImplementedException();
    }
}
