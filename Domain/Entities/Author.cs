using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Author
{
    [Key]
    public int Id { get; set; }
    [Required , MaxLength(30)]
    public string Name { get; set; } = null!;
    public int BirthYear { get; set; }
    [MaxLength(50)]
    public string Country { get; set; } = null!;
    [MinLength(200)]
    public string Biography { get; set; } = null!;
    public  List<Book> Books { get; set; } = [];

}
