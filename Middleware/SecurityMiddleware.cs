using Microsoft.Extensions.Options;
using XmlaServer.Models;

namespace XmlaServer.Middleware;

public class SecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly XmlaConfiguration _configuration;
    private readonly ILogger<SecurityMiddleware> _logger;

    public SecurityMiddleware(
        RequestDelegate next,
        IOptions<XmlaConfiguration> configuration,
        ILogger<SecurityMiddleware> logger)
    {
        _next = next;
        _configuration = configuration.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check HTTPS requirement
        if (_configuration.Security.RequireHttps && !context.Request.IsHttps)
        {
            _logger.LogWarning("HTTPS required but request is not secure: {RequestPath}", context.Request.Path);
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("HTTPS is required");
            return;
        }

        // Check CORS
        if (!IsOriginAllowed(context))
        {
            _logger.LogWarning("Origin not allowed: {Origin}", context.Request.Headers["Origin"].ToString());
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Origin not allowed");
            return;
        }

        // Add security headers
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");

        // Basic authentication check (if enabled)
        if (_configuration.Security.EnableAuthentication)
        {
            if (!IsAuthenticated(context))
            {
                _logger.LogWarning("Authentication failed for request: {RequestPath}", context.Request.Path);
                context.Response.StatusCode = 401;
                context.Response.Headers.Add("WWW-Authenticate", "Basic realm=\"XMLA Server\"");
                await context.Response.WriteAsync("Authentication required");
                return;
            }
        }

        await _next(context);
    }

    private bool IsOriginAllowed(HttpContext context)
    {
        var allowedOrigins = _configuration.Security.AllowedOrigins;
        if (allowedOrigins == null || allowedOrigins.Contains("*"))
        {
            return true;
        }

        var origin = context.Request.Headers["Origin"].ToString();
        if (string.IsNullOrEmpty(origin))
        {
            return true; // Allow requests without Origin header (non-browser requests)
        }

        return allowedOrigins.Any(allowed => 
            string.Equals(allowed, origin, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsAuthenticated(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic "))
        {
            return false;
        }

        try
        {
            var encodedCredentials = authHeader.Substring("Basic ".Length);
            var credentials = System.Text.Encoding.UTF8.GetString(
                Convert.FromBase64String(encodedCredentials));
            var parts = credentials.Split(':', 2);
            
            if (parts.Length != 2)
            {
                return false;
            }

            var username = parts[0];
            var password = parts[1];

            // Basic validation - in production, use proper authentication
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
        }
        catch
        {
            return false;
        }
    }
}