namespace Library.Domain.Models;
public class Book {
    public int Id { get; set; }
    public string Isbn { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Author { get; set; }
    public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;
    public bool IsAvailable => AvailableCopies > 0;
}
