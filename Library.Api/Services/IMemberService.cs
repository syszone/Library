using Library.Api.DTOs;

namespace Library.Api.Services;

public interface IMemberService
{
    Task<List<MemberDto>> GetAllAsync(CancellationToken ct = default);
    Task<MemberDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateMemberDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
