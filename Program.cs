var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Endpoint 1: GET /
app.MapGet("/", () => Results.Ok(new { message = "API is running" }));

// Endpoint 2: GET /health
app.MapGet("/health", () => Results.Ok(new { message = "healthy" }));

// Endpoint 3: GET /me
app.MapGet("/me", () => Results.Ok(new 
{ 
    name = "Tisloh Bot", // <-- CHANGE THIS
    email = "tislohbot2022@gmail.com", // <-- CHANGE THIS
    github = "https://github.com/Noxx2005" // <-- CHANGE THIS
}));

// This forces the server to bypass some overhead
await app.RunAsync("http://127.0.0.1:5000");