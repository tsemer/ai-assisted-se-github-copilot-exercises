using System.Text.Json;
using Bookstore.Handler;
using Bookstore.Store;

var reseed = args.Contains("--seed");
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--seed").ToArray());
builder.WebHost.UseUrls("http://127.0.0.1:8080");
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddSingleton(new Database("store.db"));
builder.Services.AddSingleton<AuthorStore>();
builder.Services.AddSingleton<BookStore>();
builder.Services.AddSingleton<ReviewStore>();

var app = builder.Build();
app.Services.GetRequiredService<Database>().Initialize(reseed);
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (BadHttpRequestException exception)
    {
        if (context.Response.HasStarted) throw;
        app.Logger.LogInformation("Invalid request: {Message}", exception.Message);
        context.Response.StatusCode = exception.StatusCode;
        await context.Response.WriteAsJsonAsync(new { error = "invalid body" });
    }
    catch (Exception exception)
    {
        app.Logger.LogError(exception, "Request failed");
        if (context.Response.HasStarted) throw;
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { error = "internal error" });
    }
});

app.MapGet("/api/books", BookHandler.ListBooks);
app.MapPost("/api/books", BookHandler.CreateBook);
app.MapGet("/api/books/{id}", BookHandler.GetBook);
app.MapDelete("/api/books/{id}", BookHandler.DeleteBook);
app.MapGet("/api/authors", AuthorHandler.ListAuthors);
app.MapGet("/api/authors/{id}", AuthorHandler.GetAuthor);
app.MapGet("/api/books/{id}/reviews", ReviewHandler.ListReviews);
app.MapPost("/api/books/{id}/reviews", ReviewHandler.CreateReview);
app.MapFallback(() => Results.Json(new { error = "not found" }, statusCode: 404));
app.Run();

public partial class Program;
