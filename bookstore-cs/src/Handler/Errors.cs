namespace Bookstore.Handler;

internal static class Errors
{
    public static IResult InvalidId(string message = "invalid id") =>
        Results.Json(new { error = message }, statusCode: 500);

    public static IResult NotFound(string message) =>
        Results.Json(new { error = message }, statusCode: 404);
}
