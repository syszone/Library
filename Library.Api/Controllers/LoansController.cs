using Library.Api.DTOs;
using Library.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController(ILoanService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<LoanListItemDto>> Get(CancellationToken ct) =>
        await svc.GetAllAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await svc.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : dto;
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<LoanDto>> Checkout(CheckoutRequest req, CancellationToken ct)
    {
        try
        {
            var loan = await svc.CheckoutAsync(req, ct);
            return Ok(loan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("return")]
    public async Task<ActionResult<LoanDto>> Return(ReturnRequest req, CancellationToken ct)
    {
        try
        {
            var loan = await svc.ReturnAsync(req, ct);
            return Ok(loan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
