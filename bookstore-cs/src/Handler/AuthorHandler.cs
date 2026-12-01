using Bookstore.Store;

namespace Bookstore.Handler;

public static class AuthorHandler
{
    public static IResult ListAuthors(AuthorStore authors) => Results.Ok(authors.List());

    public static IResult GetAuthor(string id, AuthorStore authors)
    {
        if (!long.TryParse(id, out var authorId)) return Errors.InvalidId();
        var author = authors.Get(authorId);
        return author is null
            ? Errors.NotFound("author not found")
            : Results.Ok(new { author, books = authors.BooksByAuthor(authorId) });
    }
}
