// TokenAuthenticationMiddleware.cs
public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string AUTH_HEADER = "Authorization";
    private const string VALID_TOKEN = "your-secret-token"; // Replace with your validation logic

    public TokenAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(AUTH_HEADER, out var token) || !IsValidToken(token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await _next(context);
    }

    private bool IsValidToken(string token)
    {
        // Example: Bearer token validation
        if (token.StartsWith("Bearer "))
        {
            var actualToken = token.Substring("Bearer ".Length).Trim();
            return actualToken == VALID_TOKEN;
        }
        return false;
    }
}
