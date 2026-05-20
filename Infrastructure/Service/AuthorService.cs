using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.DTOs.Author;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Service;

public class AuthorService(DataContext context) : IAuthorService
{
    public async Task<int> CreateAsync(CreateAuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name,
            BirthYear = dto.BirthYear,
            Country = dto.Country,
            Biography = dto.Biography
        };

        context.Authors.Add(author);
        return await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if(entity is null)
        {
            return false;
        }

        context.Authors.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Author>> GetAllAsync()
    {
        return await context.Authors.ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        
    }

    public async Task<bool> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        var entity = await context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if(entity is null)
        {
            return false;
        }

        entity.Name = dto.Name;
        entity.BirthYear = dto.BirthYear;
        entity.Country = dto.Country;
        entity.Biography = dto.Biography;

         await context.SaveChangesAsync();
         return true;

    }

}
