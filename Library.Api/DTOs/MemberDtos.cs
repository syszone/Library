namespace Library.Api.DTOs;

public record CreateMemberDto(string FullName, string Email);
public record UpdateMemberDto(string FullName, string Email, bool IsActive);
public record MemberDto(int Id, string FullName, string Email, DateTime JoinedAt, bool IsActive);
