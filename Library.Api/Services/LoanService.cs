using Library.Api.DTOs;
using Library.Domain.Models;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Services;

public class LoanService(AppDbContext db) : ILoanService
{
    private const int LoanDays = 14;

    public async Task<List<LoanListItemDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .AsNoTracking()
            .Select(l => new LoanListItemDto(
                l.Id,
                l.BookId,
                l.Book!.Title,
                l.Book.Isbn,
                l.MemberId,
                l.Member!.FullName,
                l.LoanedAt,
                l.DueAt,
                l.ReturnedAt
            ))
            .ToListAsync(ct);

    public async Task<LoanDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var l = await db.Loans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return l is null ? null : ToDto(l);
    }

    public async Task<LoanDto> CheckoutAsync(CheckoutRequest req, CancellationToken ct = default)
    {
        var book = await db.Books.FirstOrDefaultAsync(b => b.Id == req.BookId, ct)
                   ?? throw new InvalidOperationException("Book not found.");

        if (book.AvailableCopies <= 0)
            throw new InvalidOperationException("No copies available.");

        var member = await db.Members.FirstOrDefaultAsync(m => m.Id == req.MemberId && m.IsActive, ct)
                     ?? throw new InvalidOperationException("Member not found or inactive.");

        // optional: prevent duplicate active loan of same book by same member
        // var duplicate = await db.Loans.AnyAsync(l => l.BookId == req.BookId && l.MemberId == req.MemberId && l.ReturnedAt == null, ct);
        // if (duplicate) throw new InvalidOperationException("Member already holds this book.");

        book.AvailableCopies -= 1;

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanedAt = DateTime.UtcNow,
            DueAt = DateTime.UtcNow.AddDays(LoanDays)
        };

        db.Loans.Add(loan);
        await db.SaveChangesAsync(ct);
        return ToDto(loan);
    }

    public async Task<LoanDto> ReturnAsync(ReturnRequest req, CancellationToken ct = default)
    {
        var loan = await db.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == req.LoanId, ct)
                   ?? throw new InvalidOperationException("Loan not found.");

        if (loan.ReturnedAt is null)
        {
            loan.ReturnedAt = DateTime.UtcNow;
            if (loan.Book is not null) loan.Book.AvailableCopies += 1;
            await db.SaveChangesAsync(ct);
        }
        return ToDto(loan);
    }

    private static LoanDto ToDto(Loan l) =>
        new(l.Id, l.BookId, l.MemberId, l.LoanedAt, l.DueAt, l.ReturnedAt);
}
