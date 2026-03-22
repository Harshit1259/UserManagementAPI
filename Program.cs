using UserManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
