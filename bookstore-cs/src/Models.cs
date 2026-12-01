namespace Bookstore;

public record Author(long Id, string Name, string Bio);
public record Book(long Id, string Title, long AuthorId, string Isbn, int Year, string CreatedAt);
public record Review(long Id, long BookId, int Rating, string ReviewText, string CreatedAt);
public record BookWithAuthor(Book Book, Author? Author);
public record CreateBookRequest(string Title = "", long AuthorId = 0, string Isbn = "", int Year = 0);
public record CreateReviewRequest(int Rating = 0, string ReviewText = "");
