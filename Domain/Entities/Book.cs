using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Domain;

public class Book
{
    [Key]
    public int Id { get; set; }
    [Required , MaxLength(100)]
    public string Title { get; set; } = null!;
    [Range(1450 , 2100)]
    public int Year { get; set; }
    [Required , MinLength(10) , MaxLength(13)]
    public string ISBN { get; set; } = null!;
    public int Pages { get; set; }
    [MaxLength(500)]
    public string Description { get; set; } = null!;
    public int AuthorId { get; set; }
    public int GenreId { get; set; }
    public  Author Author { get; set; } = null!;
    public  Genre Genre { get; set; } = null!;
    
}

