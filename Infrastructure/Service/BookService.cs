using Domain;
using Infrastructure.Data;
using Infrastructure.DTOs.Book;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class BookService(DataContext context) : IBookService
{
    public async Task<int> CreateAsync(CreateBookDto dto)
    {

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            ISBN = dto.ISBN,
            Pages = dto.Pages,
            Description = dto.Description,
            AuthorId = dto.AuthorId,
            GenreId = dto.GenreId
        };


         context.Books.Add(book);
         return await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if(entity is null)
        {
            return false;
        }

        context.Books.Remove(entity);
         await context.SaveChangesAsync();
         return true;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await context.Books.ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await context.Books.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> UpdateAsync(int id, UpdateBookDto dto)
    {
        var entity = await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if(entity is null)
        {
            return false;
        }

        entity.Title = dto.Title;
        entity.Year = dto.Year;
        entity.ISBN = dto.ISBN;
        entity.Pages = dto.Pages;
        entity.Description = dto.Description;
        entity.GenreId = dto.GenreId;
        entity.AuthorId = dto.AuthorId;

         await context.SaveChangesAsync();
         return true;
    }

}
