using Library.Api.DTOs;

namespace Library.Api.Services;

public interface ILoanService
{
    Task<List<LoanListItemDto>> GetAllAsync(CancellationToken ct = default);
    Task<LoanDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LoanDto> CheckoutAsync(CheckoutRequest req, CancellationToken ct = default);
    Task<LoanDto> ReturnAsync(ReturnRequest req, CancellationToken ct = default);
}
