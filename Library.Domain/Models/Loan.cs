namespace Library.Domain.Models;

public class Loan
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }         

    public int MemberId { get; set; }
    public Member? Member { get; set; }     

    public DateTime LoanedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}
