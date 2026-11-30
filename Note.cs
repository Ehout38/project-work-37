using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class Note
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
}
