using BookHub.LoanService.Application.Services;
using BookHub.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookHub.LoanService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController(ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await loanService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var loan = await loanService.GetLoanByIdAsync(id, cancellationToken);
        if (loan == null) return NotFound();
        return Ok(loan);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var loans = await loanService.GetLoansByUserIdAsync(userId, cancellationToken);
        return Ok(loans);
    }

    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdue(CancellationToken cancellationToken)
    {
        var loans = await loanService.GetOverdueLoansAsync(cancellationToken);
        return Ok(loans);
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanDto dto, CancellationToken cancellationToken)
    {
        var loan = await loanService.CreateLoanAsync(dto, cancellationToken);

        return Ok(loan);
    }

    [HttpPut("{id:guid}/return")]
    public async Task<ActionResult<LoanDto>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await loanService.ReturnLoanAsync(id, cancellationToken);

        return Ok(loan);
    }

    [HttpGet("books/{id:guid}")]
    [Authorize(Roles = "Admin")]

    public async Task<ActionResult<IEnumerable<LoanDto>>> GetByBookId(Guid id, CancellationToken cancellationToken)
    {
        var loans = await loanService.GetAllByBookIdAsync(id, cancellationToken);
        return Ok(loans);
    }
}
