using Domain.Entities;
using Infrastructure.DTOs.Author;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[ApiController]
[Route("api/authors")]

public class AuthorController(IAuthorService authorService)
{
    
    
    [HttpPost]
    public async Task<int> CreateAsync(CreateAuthorDto dto)
    {
        return await authorService.CreateAsync(dto);
    }

    [HttpDelete("{id:int}")]

    public async Task<bool> DeleteAsync(int id)
    {
        return await authorService.DeleteAsync(id);
    }

    [HttpGet]

    public async Task<List<Author>> GetAllAsync()
    {
        return await authorService.GetAllAsync();
    }

    [HttpGet("{id:int}")]

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await authorService.GetByIdAsync(id);
    }

    [HttpPut("{id:int}")]

    public async Task<bool> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        return await authorService.UpdateAsync(id , dto);
    }
}
