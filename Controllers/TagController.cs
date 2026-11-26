using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly TagService _tagService;
    public TagsController(TagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TagResponse>>> GetAll()
    {
        var tags = await _tagService.GetAllAsync();
        var response = tags.Select(tag => new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        }).ToList();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TagResponse>> GetById(int id)
    {
        var tag = await _tagService.GetByIdAsync(id);
        if (tag == null)
            return NotFound(new { message = "Tag tidak ditemukan." });
        var response = new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        };
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TagResponse>> Create(
        CreateTagRequest request)
    {
        var tag = await _tagService.CreateAsync(request.Name);
        var response = new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        };
        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<TagResponse>> Update(
        int id,
        UpdateTagRequest request)
    {
        var tag = await _tagService.UpdateAsync(id, request.Name);
        if (tag == null)
            return NotFound(new { message = "Tag tidak ditemukan." });
        var response = new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        };
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _tagService.DeleteAsync(id);
        if (!success)
            return NotFound(new { message = "Tag tidak ditemukan." });
        return Ok(new { message = "Tag berhasil dihapus." });
    }
}