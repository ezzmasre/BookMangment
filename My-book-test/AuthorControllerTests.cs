using BookMangment.Controllers;
using BookMangment.DTOs;
using BookMangment.Model;
using BookMangment.Reposotiry;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static BookMangment.DTO.AuthorDTOs;

[TestFixture]
public class AuthorControllerTests
{
    private Mock<IAuthorRepository> _mockRepo;
    private AuthorController _controller;

    [SetUp]
    public void Setup()
    {
        _mockRepo = new Mock<IAuthorRepository>();
        _controller = new AuthorController(_mockRepo.Object);
    }

    // --- GET ALL TEST ---
    [Test]
    public async Task GetAuthors_ShouldReturnOkWithAllAuthors()
    {
        // Arrange
        var authors = new List<Author>
        {
            new Author { Id = 1, Name = "A1" },
            new Author { Id = 2, Name = "A2" }
        };
        _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(authors);

        // Act
        var result = await _controller.GetAuthors();

        // Assert
        var actionResultValue = Assert.IsInstanceOf<List<AuthorResponseDto>>(result.Value);
        Assert.That(actionResultValue.Count, Is.EqualTo(2));
        Assert.That(actionResultValue.First().Name, Is.EqualTo("A1"));
        _mockRepo.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    // --- GET BY ID TEST ---
    [Test]
    public async Task GetAuthor_ShouldReturnAuthor_WhenFound()
    {
        // Arrange
        var author = new Author { Id = 5, Name = "Test Author" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(5)).ReturnsAsync(author);

        // Act
        var result = await _controller.GetAuthor(5);

        // Assert
        var actionResultValue = Assert.IsInstanceOf<AuthorResponseDto>(result.Value);
        Assert.That(actionResultValue.Id, Is.EqualTo(5));
    }

    [Test]
    public async Task GetAuthor_ShouldReturnNotFound_WhenNotFound()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Author)null);

        // Act
        var result = await _controller.GetAuthor(99);

        // Assert
        Assert.IsInstanceOf<NotFoundObjectResult>(result.Result);
    }

    // --- POST/CREATE TEST ---
    [Test]
    public async Task CreateAuthor_ShouldReturnCreatedAtAction()
    {
        // Arrange
        var createDto = new AuthorCreateDto { Name = "New Author" };
        var createdAuthor = new Author { Id = 10, Name = "New Author" };

        _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Author>()))
                .ReturnsAsync(createdAuthor);

        // Act
        var result = await _controller.CreateAuthor(createDto);

        // Assert
        var createdAtActionResult = Assert.IsInstanceOf<CreatedAtActionResult>(result.Result);
        var returnedDto = Assert.IsInstanceOf<AuthorResponseDto>(createdAtActionResult.Value);
        Assert.That(returnedDto.Id, Is.EqualTo(10));
        _mockRepo.Verify(repo => repo.AddAsync(It.Is<Author>(a => a.Name == "New Author")), Times.Once);
    }

    [Test]
    public async Task CreateAuthor_ShouldReturnBadRequest_WhenNameIsMissing()
    {
        // Arrange
        var createDto = new AuthorCreateDto { Name = "" };

        // Act
        var result = await _controller.CreateAuthor(createDto);

        // Assert
        Assert.IsInstanceOf<BadRequestObjectResult>(result.Result);
        _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Author>()), Times.Never);
    }

    // --- PUT/UPDATE TEST ---
    [Test]
    public async Task UpdateAuthor_ShouldReturnNoContent_WhenSuccessful()
    {
        // Arrange
        var existingAuthor = new Author { Id = 5, Name = "Old Name" };
        var updateDto = new AuthorUpdateDto { Name = "Updated Name" };

        _mockRepo.Setup(repo => repo.GetByIdAsync(5)).ReturnsAsync(existingAuthor);
        _mockRepo.Setup(repo => repo.UpdateAsync(It.IsAny<Author>())).ReturnsAsync(existingAuthor);

        // Act
        var result = await _controller.UpdateAuthor(5, updateDto);

        // Assert
        Assert.IsInstanceOf<NoContentResult>(result);
        _mockRepo.Verify(repo => repo.GetByIdAsync(5), Times.Once);
        // Verify that the UpdateAsync was called with the modified author object
        _mockRepo.Verify(repo => repo.UpdateAsync(It.Is<Author>(a => a.Name == "Updated Name" && a.Id == 5)), Times.Once);
    }

    [Test]
    public async Task UpdateAuthor_ShouldReturnNotFound_WhenAuthorDoesNotExist()
    {
        // Arrange
        var updateDto = new AuthorUpdateDto { Name = "Updated Name" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Author)null);

        // Act
        var result = await _controller.UpdateAuthor(99, updateDto);

        // Assert
        Assert.IsInstanceOf<NotFoundObjectResult>(result);
        _mockRepo.Verify(repo => repo.UpdateAsync(It.IsAny<Author>()), Times.Never);
    }

    [Test]
    public async Task UpdateAuthor_ShouldReturnBadRequest_WhenNameIsMissing()
    {
        // Arrange
        var updateDto = new AuthorUpdateDto { Name = " " };

        // Act
        var result = await _controller.UpdateAuthor(1, updateDto);

        // Assert
        Assert.IsInstanceOf<BadRequestObjectResult>(result);
        _mockRepo.Verify(repo => repo.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    // --- DELETE TEST ---
    [Test]
    public async Task DeleteAuthor_ShouldReturnNoContent_WhenSuccessful()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.DeleteAsync(5)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteAuthor(5);

        // Assert
        Assert.IsInstanceOf<NoContentResult>(result);
        _mockRepo.Verify(repo => repo.DeleteAsync(5), Times.Once);
    }

    [Test]
    public async Task DeleteAuthor_ShouldReturnNotFound_WhenNotFound()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.DeleteAsync(99)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteAuthor(99);

        // Assert
        Assert.IsInstanceOf<NotFoundObjectResult>(result);
    }
}