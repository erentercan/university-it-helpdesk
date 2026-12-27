var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

// A basic operational smoke-check endpoint, not a ticket business rule.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Required by ASP.NET Core integration tests.
public partial class Program { }
