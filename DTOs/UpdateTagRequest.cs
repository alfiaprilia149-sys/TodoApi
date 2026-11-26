using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public class UpdateTagRequest
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = "";
}