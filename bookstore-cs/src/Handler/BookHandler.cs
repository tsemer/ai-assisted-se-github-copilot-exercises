using Bookstore.Store;

namespace Bookstore.Handler;

public static class BookHandler
{
    public static IResult ListBooks(HttpRequest request, BookStore books)
    {
        int.TryParse(request.Query["page"], out var page);
        int.TryParse(request.Query["size"], out var size);
        if (size == 0) size = 10;
        var offset = ((long)Math.Max(page, 1) - 1) * size;
        return Results.Ok(books.List(size, offset));
    }

    public static IResult GetBook(string id, BookStore books, AuthorStore authors)
    {
        if (!long.TryParse(id, out var bookId)) return Errors.InvalidId();
        var book = books.Get(bookId);
        return book is null
            ? Errors.NotFound("book not found")
            : Results.Ok(new { book, author = authors.Get(book.AuthorId) });
    }

    public static IResult CreateBook(CreateBookRequest request, BookStore books)
    {
        var book = books.Create(request);
        return Results.Json(book, statusCode: 201);
    }

    public static IResult DeleteBook(string id, BookStore books)
    {
        if (!long.TryParse(id, out var bookId)) return Errors.InvalidId();
        books.Delete(bookId);
        return Results.NoContent();
    }
}
