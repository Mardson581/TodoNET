using System.ComponentModel.DataAnnotations;

namespace TodoNet.Models.DTOs;

public class TodoItemDTO
{
    public int Id { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public DateTime CreatedAt { get; set; }

}