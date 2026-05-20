using Domain;
using Infrastructure.DTOs.Book;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/books")]

public class BookController(IBookService bookService) 
{
    [HttpPost]
    public async Task<int> CreateAsync(CreateBookDto dto)
    {
        return await bookService.CreateAsync(dto);
    }

    [HttpDelete("{id:int}")]

    public async Task<bool> DeleteAsync(int id)
    {
        return await bookService.DeleteAsync(id);
    }

    [HttpGet]

    public async Task<List<Book>> GetAllAsync()
    {
        return await bookService.GetAllAsync();
    }

    [HttpGet("{id:int}")]

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await bookService.GetByIdAsync(id);
    }

    [HttpPut("{id:int}")]

    public async Task<bool> UpdateAsync(int id, UpdateBookDto dto)
    {
        return await bookService.UpdateAsync(id , dto);
    }

}
