namespace Library.Api.DTOs;

// Commands (requests)
public record CheckoutRequest(int BookId, int MemberId);
public record ReturnRequest(int LoanId);

// Queries (responses)
public record LoanDto(
    int Id,
    int BookId,
    int MemberId,
    DateTime LoanedAt,
    DateTime DueAt,
    DateTime? ReturnedAt
);

public record LoanListItemDto( // handy for listing with names
    int Id,
    int BookId,
    string BookTitle,
    string BookIsbn,
    int MemberId,
    string MemberName,
    DateTime LoanedAt,
    DateTime DueAt,
    DateTime? ReturnedAt
);
