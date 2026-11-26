using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public class AssignTagsRequest
{
    [Required]
    public List<int> TagIds { get; set; } = new();
}