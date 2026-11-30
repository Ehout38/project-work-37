using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class AccountInput
{
    [Required, StringLength(60, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;
    [Required, MinLength(8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
