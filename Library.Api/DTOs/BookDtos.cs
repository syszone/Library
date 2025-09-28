namespace Library.Api.DTOs;

public record CreateBookDto(string Isbn, string Title, string? Author, int TotalCopies);
public record UpdateBookDto(string Isbn, string Title, string? Author, int TotalCopies);
public record BookDto(int Id, string Isbn, string Title, string? Author, int TotalCopies, int AvailableCopies, bool IsAvailable);
