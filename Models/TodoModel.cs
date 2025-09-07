using System.ComponentModel.DataAnnotations;

namespace MyTodoApp.Models;

public class Todo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task is required.")]
    [StringLength(100, ErrorMessage = "Task cannot be longer than 100 characters.")]
    [RegularExpression(@"^[a-zA-Z0-9\s.,!?-]+$", ErrorMessage = "Only letters, numbers, spaces, and basic punctuation are allowed.")]
    public required string Task { get; set; }

    public bool IsCompleted { get; set; }
}
