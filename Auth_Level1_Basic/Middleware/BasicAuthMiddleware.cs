using System.Net.Http.Headers;
using System.Text;
using Auth_Level1_Basic.Data;
using Auth_Level1_Basic.Models;
using Microsoft.EntityFrameworkCore;

namespace Auth_Level1_Basic.Middleware;


public class SomeRandomMiddleware
{
    private readonly RequestDelegate _next;

    public SomeRandomMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task Invoke(HttpContext context)
    {
       
        var temp = context.Request.Headers;
        Console.WriteLine("Hello from SomeRandomMiddleware");
    }
}


public class BasicAuthMiddleware
{
    private readonly RequestDelegate _next;

    public BasicAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, AppDbContext db)

    {
        // If no Authorization header found, just return 401
        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeaderValue))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        
            if (string.IsNullOrWhiteSpace(authHeaderValue))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

        try
        {
            var authHeader = AuthenticationHeaderValue.Parse(authHeaderValue!);

            if (string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);


            if (credentials.Length != 2)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var username = credentials[0];
            var password = credentials[1];

            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            // Success! Attach user to context
            context.Items["User"] = user;
        }
        catch
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
                await _next(context);
            }
    }
 
  
              
