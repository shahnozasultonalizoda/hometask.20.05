using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.DTOs.Genre;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class GenreService(DataContext context) : IGenreService
{
    public async Task<int> CreateAsync(CreateGenreDto dto)
    {
        var genre = new Genre
        {
            Name = dto.Name,
            Description = dto.Description,
            IsFiction = dto.IsFiction,
            Popularity = dto.Popularity
        };

         context.Genres.Add(genre);
         return await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await context.Genres.FirstOrDefaultAsync(g => g.Id == id);
        if(entity is null)
        {
            return false;
        }

         context.Genres.Remove(entity);
         await context.SaveChangesAsync();
         return true;
    }

    public async Task<List<Genre>> GetAllAsync()
    {
        return await context.Genres.ToListAsync();
    }

    public async Task<Genre?> GetByIdAsync(int id)
    {
        return await context.Genres.FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<bool> UpdateAsync(int id, UpdateGenreDto dto)
    {

        var entity = await context.Genres.FirstOrDefaultAsync(g => g.Id == id);
        if(entity is null)
        {
            return false;
        }

           entity.Name = dto.Name;
           entity.Description = dto.Description;
           entity.IsFiction = dto.IsFiction;
           entity.Popularity = dto.Popularity;

        await context.SaveChangesAsync();
        return true;
    }

}
