using Domain.Entities;
using Infrastructure.DTOs.Genre;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/genres")]

public class GenreController(IGenreService genreService) 
{
    
    [HttpPost]
    public async Task<int> CreateAsync(CreateGenreDto dto)
    {
        return await genreService.CreateAsync(dto);
    }

    [HttpDelete("{id:int}")]

    public async Task<bool> DeleteAsync(int id)
    {
        return await genreService.DeleteAsync(id);
    }

    [HttpGet]

    public async Task<List<Genre>> GetAllAsync()
    {
        return await genreService.GetAllAsync();
    }

    [HttpGet("{id:int}")]

    public async Task<Genre?> GetByIdAsync(int id)
    {
        return await genreService.GetByIdAsync(id);
    }

    [HttpPut("{id:int}")]

    public async Task<bool> UpdateAsync(int id, UpdateGenreDto dto)
    {
        return await genreService.UpdateAsync(id , dto);
    }
}
