
using Domain;
using Domain.Entities;
using Infrastructure.Canfigurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Book> Books {get ; set;}
    public DbSet<Author> Authors {get ; set;}
    public DbSet<Genre> Genres {get ; set;}


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookConfiguration).Assembly);
    }
}

