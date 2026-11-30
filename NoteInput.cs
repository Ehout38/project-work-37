using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class NoteInput
{
    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}
