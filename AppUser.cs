using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class AppUser
{
    public int Id { get; set; }
    [Required, StringLength(60)]
    public string Username { get; set; } = string.Empty;
    public string NormalizedUsername { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public List<Note> Notes { get; set; } = [];
}
