using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public class UpdateProfileRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";
}