using System.ComponentModel.DataAnnotations;

namespace TodoNet.Models;

public class TodoItem
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    public bool IsCompleted { get; private set; } = false;
    public DateTime CreatedAt { get; private set; }= DateTime.UtcNow;

    public TodoItem() { }

    public TodoItem(string Name, bool IsCompleted)
    {
        SetName(Name);
        this.IsCompleted = IsCompleted;
    }

    public TodoItem(string Name)
    {
        SetName(Name);
    }

    public void SetId(int NewId)
    {
        if (NewId < 0)
            throw new ValidationException("Id cannot be negative.");
        this.Id = NewId;
    }

    public void SetName(string NewName)
    {
        if (!string.IsNullOrWhiteSpace(NewName))
            this.Name = NewName.Trim();
        else
            throw new ValidationException("Name cannot be empty.");
    }

    public void MarkCompleted() => this.IsCompleted = true;
    public void MarkUncompleted() => this.IsCompleted = false;
}