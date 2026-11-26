using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public class RegisterRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string Password { get; set; } = "";
}