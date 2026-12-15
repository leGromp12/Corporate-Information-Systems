using Microsoft.EntityFrameworkCore;
using StudentPerformanceSignalR;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("StudentPerformance")
    ?? throw new InvalidOperationException("Немає рядка підключення StudentPerformance.");
builder.Services.AddJournal(options => options.UseSqlServer(connection));

var app = builder.Build();
app.MapJournal();
app.Run();
