using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Bookstore.Tests;

public class HandlerTests
{
    [Fact]
    public async Task BookAndAuthorRoutes()
    {
        using var env = new TestKit();
        var client = env.Client;
        using var list = JsonDocument.Parse(await client.GetStringAsync("/api/books?page=2&size=10"));
        Assert.Equal(5, list.RootElement.GetArrayLength());
        using var detail = JsonDocument.Parse(await client.GetStringAsync("/api/books/1"));
        Assert.Equal("1984", detail.RootElement.GetProperty("book").GetProperty("title").GetString());
        Assert.Equal("George Orwell", detail.RootElement.GetProperty("author").GetProperty("name").GetString());
        using var authors = JsonDocument.Parse(await client.GetStringAsync("/api/authors"));
        Assert.Equal(5, authors.RootElement.GetArrayLength());
        using var author = JsonDocument.Parse(await client.GetStringAsync("/api/authors/1"));
        Assert.Equal(3, author.RootElement.GetProperty("books").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/books/99999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/authors/99999")).StatusCode);
        Assert.Equal(HttpStatusCode.InternalServerError, (await client.GetAsync("/api/books/not-a-number")).StatusCode);

        var created = await client.PostAsJsonAsync("/api/books", new { title = "New book", author_id = 1, isbn = "x", year = 2024 });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var body = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = body.RootElement.GetProperty("id").GetInt64();
        Assert.Equal(1, body.RootElement.GetProperty("author_id").GetInt64());
        var deleted = await client.DeleteAsync($"/api/books/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("", await deleted.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/books/{id}")).StatusCode);
        var invalid = await client.PostAsync("/api/books", new StringContent("{", Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task ReviewRoutes()
    {
        using var env = new TestKit();
        var client = env.Client;
        using var before = JsonDocument.Parse(await client.GetStringAsync("/api/books/1/reviews"));
        Assert.Single(before.RootElement.EnumerateArray());
        var created = await client.PostAsJsonAsync("/api/books/1/reviews", new { rating = 4, review_text = "Solid book." });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var body = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        Assert.Equal(1, body.RootElement.GetProperty("book_id").GetInt64());
        using var after = JsonDocument.Parse(await client.GetStringAsync("/api/books/1/reviews"));
        Assert.Equal(2, after.RootElement.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsJsonAsync("/api/books/99999/reviews",
            new { rating = 5, review_text = "Missing book." })).StatusCode);
        using var empty = JsonDocument.Parse(await client.GetStringAsync("/api/books/99999/reviews"));
        Assert.Equal(0, empty.RootElement.GetArrayLength());
    }

    // This intentionally fails until participants implement review validation.
    [Theory]
    [InlineData(0, "Some text here.")]
    [InlineData(-1, "Some text here.")]
    [InlineData(999, "Some text here.")]
    [InlineData(3, "")]
    public async Task CreateReviewValidation(int rating, string text)
    {
        using var env = new TestKit();
        var response = await env.Client.PostAsJsonAsync("/api/books/1/reviews", new { rating, review_text = text });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
