using Library.Api.DTOs;
using Library.Domain.Models;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Services;

public class MemberService(AppDbContext db) : IMemberService
{
    public async Task<List<MemberDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Members.AsNoTracking()
            .Select(m => ToDto(m))
            .ToListAsync(ct);

    public async Task<MemberDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var m = await db.Members.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return m is null ? null : ToDto(m);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new InvalidOperationException("FullName is required.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new InvalidOperationException("Email is required.");

        var member = new Member { FullName = dto.FullName, Email = dto.Email, IsActive = true };
        db.Members.Add(member);
        await db.SaveChangesAsync(ct);
        return ToDto(member);
    }

    public async Task UpdateAsync(int id, UpdateMemberDto dto, CancellationToken ct = default)
    {
        var m = await db.Members.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Member not found.");

        m.FullName = dto.FullName;
        m.Email = dto.Email;
        m.IsActive = dto.IsActive;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var m = await db.Members.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Member not found.");

        var hasActiveLoans = await db.Loans.AnyAsync(l => l.MemberId == id && l.ReturnedAt == null, ct);
        if (hasActiveLoans) throw new InvalidOperationException("Cannot delete a member with active loans.");

        db.Members.Remove(m);
        await db.SaveChangesAsync(ct);
    }

    private static MemberDto ToDto(Member m) =>
        new(m.Id, m.FullName, m.Email, m.JoinedAt, m.IsActive);
}
