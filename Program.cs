using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Repositories;
using TodoApp.Services;
using TodoApp.Middleware;
using TodoApp.Endpoints;

var builder = WebApplication.CreateBuilder();

builder.Services.AddDbContext<TodoDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("SQLiteConnection")));
builder.Services.AddScoped<ITodoRepository, TodoEfRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

app.UseErrorHandling();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRequestLogging();

app.MapTodoEndpoints();

app.Run();