using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/todos")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirst(
            ClaimTypes.NameIdentifier
        )?.Value;

        if (string.IsNullOrEmpty(userId) ||
            !int.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "User ID tidak ditemukan dalam token."
            );
        }

        return parsedUserId;
    }

    private static TodoResponse ToResponse(Todo todo)
    {
        return new TodoResponse
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted,
            CategoryId = todo.CategoryId,
            DueDate = todo.DueDate,
            Category = todo.Category == null ? null : new CategoryResponse
            {
                Id = todo.Category.Id,
                Name = todo.Category.Name
            }
        };
    }

    [HttpGet]
    public async Task<ActionResult<List<TodoResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? categoryId)
    {
        var userId = GetCurrentUserId();
        var todos = await _todoService.GetAllAsync(
            userId,
            search,
            categoryId
        );
        var response = todos.Select(ToResponse).ToList();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoResponse>> GetById(int id)
    {
        var userId = GetCurrentUserId();
        var todo = await _todoService.GetByIdAsync(id, userId);
        if (todo == null)
        {
            return NotFound("Todo tidak ditemukan");
        }
        return Ok(ToResponse(todo));
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(
        CreateTodoRequest request)
    {
        var userId = GetCurrentUserId();
        var categoryExists = await _todoService
            .CategoryExistsAsync(request.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("CategoryId tidak ditemukan");
        }
        var todo = await _todoService.CreateAsync(
            request.Title,
            request.IsCompleted,
            request.CategoryId,
            request.DueDate,
            userId
        );
        var response = ToResponse(todo);
        return CreatedAtAction(
            nameof(GetById),
            new { id = todo.Id },
            response
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoResponse>> Update(
        int id,
        UpdateTodoRequest request)
    {
        var userId = GetCurrentUserId();
        var categoryExists = await _todoService
            .CategoryExistsAsync(request.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("CategoryId tidak ditemukan");
        }
        var todo = await _todoService.UpdateAsync(
            id,
            request.Title,
            request.IsCompleted,
            request.CategoryId,
            request.DueDate,
            userId
        );
        if (todo == null)
        {
            return NotFound("Todo tidak ditemukan");
        }
        return Ok(ToResponse(todo));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var success = await _todoService.DeleteAsync(id, userId);
        if (!success)
        {
            return NotFound("Todo tidak ditemukan");
        }
        return Ok(new
        {
            message = "Todo dengan ID " + id + " berhasil dihapus"
        });
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<List<TodoResponse>>> GetByCategoryId(
        int categoryId)
    {
        var userId = GetCurrentUserId();
        var todos = await _todoService.GetAllAsync(
            userId,
            categoryId: categoryId
        );
        var response = todos.Select(ToResponse).ToList();
        return Ok(response);
    }

    [HttpPut("{id}/tags")]
    public async Task<IActionResult> AssignTags(
        int id,
        AssignTagsRequest request)
    {
        var userId = GetCurrentUserId();
        var success = await _todoService.AssignTagsAsync(
            id,
            request.TagIds,
            userId
        );
        if (!success)
        {
            return BadRequest(new
            {
                message = "Todo tidak ditemukan atau terdapat Tag ID yang tidak valid."
            });
        }
        return Ok(new
        {
            message = "Tag berhasil dihubungkan dengan Todo."
        });
    }

    [HttpGet("{id}/tags")]
    public async Task<ActionResult<List<TagResponse>>> GetTags(int id)
    {
        var userId = GetCurrentUserId();
        var todo = await _todoService.GetByIdAsync(id, userId);
        if (todo == null)
        {
            return NotFound(new
            {
                message = "Todo tidak ditemukan."
            });
        }
        var tags = await _todoService.GetTagsByTodoIdAsync(
            id,
            userId
        );
        var response = tags.Select(tag => new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        }).ToList();
        return Ok(response);
    }
}
