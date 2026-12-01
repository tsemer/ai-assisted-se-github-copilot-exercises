using Bookstore.Store;
using Xunit;

namespace Bookstore.Tests;

public class BookStoreTests
{
    [Fact]
    public void SearchMatchesTitlesAndReturnsAuthors()
    {
        using var env = new TestKit();
        var matches = env.Books.Search("1984");
        var result = Assert.Single(matches);
        Assert.Equal("1984", result.Book.Title);
        Assert.Equal("George Orwell", result.Author?.Name);
        Assert.Empty(env.Books.Search("not a title"));
    }

    [Fact]
    public void SearchPreservesBooksWithoutAuthors()
    {
        using var env = new TestKit();
        env.Books.Create(new("Unmatched author", 99999, "", 2000));
        Assert.Null(Assert.Single(env.Books.Search("Unmatched author")).Author);
    }

    [Fact]
    public void CreatedAuthorsCanBeRetrievedWithTheirBooks()
    {
        using var env = new TestKit();
        var authors = new AuthorStore(env.Database);
        var author = authors.Create("New author", "Biography");
        var book = env.Books.Create(new("New title", author.Id, "978-x", 2024));
        Assert.Equal(author, authors.Get(author.Id));
        Assert.Equal(book, Assert.Single(authors.BooksByAuthor(author.Id)));
    }

    [Fact]
    public void SeedIsPersistentAndReseedReplacesData()
    {
        using var env = new TestKit();
        env.Books.Create(new("Extra", 1, "", 2000));
        env.Database.Initialize();
        Assert.Single(env.Books.Search("Extra"));
        env.Database.Initialize(reseed: true);
        Assert.Empty(env.Books.Search("Extra"));
        Assert.Equal(15, env.Books.List(100, 0).Count);
        Assert.Equal(5, new AuthorStore(env.Database).List().Count);
    }
}
