using Moq;
using TodoApi.Repositories.Interfaces;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests.Services;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly TodoService _todoService;

    public TodoServiceTests()
    {
        _mockRepository = new Mock<ITodoRepository>();

        _todoService = new TodoService(
            _mockRepository.Object
        );
    }

    [Fact]
    public async Task CategoryExistsAsync_WhenCategoryIdIsNull_ReturnsTrue()
    {
        // Act
        var result = await _todoService.CategoryExistsAsync(null);

        // Assert
        Assert.True(result);

        _mockRepository.Verify(
            repo => repo.CategoryExistsAsync(It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    public async Task CategoryExistsAsync_WhenCategoryExists_ReturnsTrue()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _todoService.CategoryExistsAsync(1);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CategoryExistsAsync_WhenCategoryDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        // Act
        var result = await _todoService.CategoryExistsAsync(99);

        // Assert
        Assert.False(result);
    }
}
