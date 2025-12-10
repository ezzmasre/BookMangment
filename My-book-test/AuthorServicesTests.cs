using BookMangment.Data;
using BookMangment.Model;
using BookMangment.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

[TestFixture]
public class AuthorServicesTests
{
    // Helper method to create a fresh in-memory DbContext
    private DbContextApp GetContext()
    {
        // Use a unique name for each test database to ensure isolation
        var options = new DbContextOptionsBuilder<DbContextApp>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{TestContext.CurrentContext.Test.Name}_{System.Guid.NewGuid()}")
            .Options;

        var context = new DbContextApp(options);
        context.Database.EnsureDeleted(); // Start fresh
        context.Database.EnsureCreated(); // Ensure the DB structure is created
        return context;
    }

    // --- GET ALL TEST ---
    [Test]
    public async Task GetAllAsync_ShouldReturnAllAuthors()
    {
        // Arrange
        using (var context = GetContext())
        {
            context.authors.Add(new Author { Id = 1, Name = "Author One" });
            context.authors.Add(new Author { Id = 2, Name = "Author Two" });
            await context.SaveChangesAsync();
            var service = new AuthorServices(context);

            // Act
            var result = (await service.GetAllAsync()).ToList();

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.Any(a => a.Name == "Author One"), Is.True);
        }
    }

    // --- GET BY ID TEST ---
    [Test]
    public async Task GetByIdAsync_ShouldReturnAuthor_WhenAuthorExists()
    {
        // Arrange
        using (var context = GetContext())
        {
            var author = new Author { Id = 10, Name = "Test Author" };
            context.authors.Add(author);
            await context.SaveChangesAsync();
            var service = new AuthorServices(context);

            // Act
            var result = await service.GetByIdAsync(10);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(10));
        }
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenAuthorDoesNotExist()
    {
        // Arrange
        using (var context = GetContext())
        {
            var service = new AuthorServices(context);

            // Act
            var result = await service.GetByIdAsync(999);

            // Assert
            Assert.That(result, Is.Null);
        }
    }

    // --- ADD TEST ---
    [Test]
    public async Task AddAsync_ShouldAddAuthorAndAssignId()
    {
        // Arrange
        using (var context = GetContext())
        {
            var service = new AuthorServices(context);
            var newAuthor = new Author { Name = "New Author" };

            // Act
            var createdAuthor = await service.AddAsync(newAuthor);

            // Assert
            Assert.That(createdAuthor.Id, Is.GreaterThan(0));

            // Verify it's in the database
            var savedAuthor = await context.authors.FindAsync(createdAuthor.Id);
            Assert.That(savedAuthor.Name, Is.EqualTo("New Author"));
        }
    }

    // --- UPDATE TEST ---
    [Test]
    public async Task UpdateAsync_ShouldUpdateAuthorDetails()
    {
        // Arrange
        using (var context = GetContext())
        {
            var existingAuthor = new Author { Id = 5, Name = "Old Name" };
            context.authors.Add(existingAuthor);
            await context.SaveChangesAsync();

            var service = new AuthorServices(context);

            // Detach the entity to simulate a new instance being passed for update
            context.Entry(existingAuthor).State = EntityState.Detached;

            var updatedAuthor = new Author { Id = 5, Name = "Updated Name" };

            // Act
            var result = await service.UpdateAsync(updatedAuthor);

            // Assert
            Assert.That(result.Name, Is.EqualTo("Updated Name"));

            // Verify the change in the database
            var savedAuthor = await context.authors.FindAsync(5);
            Assert.That(savedAuthor.Name, Is.EqualTo("Updated Name"));
        }
    }

    // --- DELETE TEST ---
    [Test]
    public async Task DeleteAsync_ShouldReturnTrueAndDeleteAuthor_WhenAuthorExists()
    {
        // Arrange
        using (var context = GetContext())
        {
            var authorToDelete = new Author { Id = 8, Name = "To Delete" };
            context.authors.Add(authorToDelete);
            await context.SaveChangesAsync();

            var service = new AuthorServices(context);

            // Act
            var result = await service.DeleteAsync(8);

            // Assert
            Assert.That(result, Is.True);

            // Verify deletion
            var deletedAuthor = await context.authors.FindAsync(8);
            Assert.That(deletedAuthor, Is.Null);
        }
    }

    [Test]
    public async Task DeleteAsync_ShouldReturnFalse_WhenAuthorDoesNotExist()
    {
        // Arrange
        using (var context = GetContext())
        {
            var service = new AuthorServices(context);

            // Act
            var result = await service.DeleteAsync(999);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}