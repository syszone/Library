using Library.Api.DTOs;
using Library.Domain.Models;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Services;

public class BookService(AppDbContext db) : IBookService
{
    public async Task<List<BookDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Books.AsNoTracking()
            .Select(b => ToDto(b))
            .ToListAsync(ct);

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var b = await db.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return b is null ? null : ToDto(b);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default)
    {
        if (dto.TotalCopies < 1) throw new InvalidOperationException("TotalCopies must be >= 1.");

        var isbnExists = await db.Books.AnyAsync(x => x.Isbn == dto.Isbn, ct);
        if (isbnExists) throw new InvalidOperationException("ISBN already exists.");

        var b = new Book
        {
            Isbn = dto.Isbn,
            Title = dto.Title,
            Author = dto.Author,
            TotalCopies = dto.TotalCopies,
            AvailableCopies = dto.TotalCopies
        };

        db.Books.Add(b);
        await db.SaveChangesAsync(ct);
        return ToDto(b);
    }

    public async Task UpdateAsync(int id, UpdateBookDto dto, CancellationToken ct = default)
    {
        if (dto.TotalCopies < 0) throw new InvalidOperationException("TotalCopies must be >= 0.");

        var b = await db.Books.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Book not found.");

        var isbnClash = await db.Books.AnyAsync(x => x.Isbn == dto.Isbn && x.Id != id, ct);
        if (isbnClash) throw new InvalidOperationException("Another book already uses this ISBN.");

        var delta = dto.TotalCopies - b.TotalCopies;

        b.Isbn = dto.Isbn;
        b.Title = dto.Title;
        b.Author = dto.Author;
        b.TotalCopies = dto.TotalCopies;
        b.AvailableCopies = Math.Max(0, b.AvailableCopies + delta);

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var b = await db.Books.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Book not found.");

        // Block delete if there are active loans for this book
        var hasActiveLoans = await db.Loans.AnyAsync(l => l.BookId == id && l.ReturnedAt == null, ct);
        if (hasActiveLoans) throw new InvalidOperationException("Cannot delete a book with active loans.");

        db.Books.Remove(b);
        await db.SaveChangesAsync(ct);
    }

    private static BookDto ToDto(Book b) =>
        new(b.Id, b.Isbn, b.Title, b.Author, b.TotalCopies, b.AvailableCopies, b.AvailableCopies > 0);
}
