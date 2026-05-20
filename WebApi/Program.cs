using Infrastructure.Data;
using Infrastructure.Interface;
using Infrastructure.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBookService , BookService>();
builder.Services.AddScoped<IGenreService , GenreService>();
builder.Services.AddScoped<IAuthorService , AuthorService>();

builder.Services.AddDbContext<DataContext>(opt  =>
         opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapControllers();


app.Run();

internal class AppDbContext
{
}