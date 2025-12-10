using BookMangment.Controllers;
using BookMangment.Data;
using BookMangment.Model;
using BookMangment.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using static BookMangment.DTO.PublisherDTOs;

namespace My_book_test
{
    public class PublsherControllerTest
    {
        private DbContextApp _context;
        private PublisherService _publisherService;
        private PublisherController publisherController;

        [OneTimeSetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<DbContextApp>()
                .UseInMemoryDatabase("BookDbTest")
                .Options;

            _context = new DbContextApp(options);
            _context.Database.EnsureCreated();

            SeedDatabase();

            _publisherService = new PublisherService(_context);
            publisherController = new PublisherController(
                _publisherService,
                new NullLogger<PublisherController>()
            );
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            _context?.Database.EnsureDeleted();
            _context?.Dispose();            // ✅ FIX: Dispose context
        }

        private void SeedDatabase()
        {
            var publishers = new List<Publisher>
            {
                new Publisher { Id = 1, Name = "ezz" },
                new Publisher { Id = 2, Name = "sana" },
                new Publisher { Id = 3, Name = "aseel" }
            };

            _context.publishers.AddRange(publishers);
            _context.SaveChanges();
        }

        [Test]
        public async Task HttpGet_GetPublishers()
        {
            // Act
            IActionResult actionResult = await publisherController.GetPublishers("", 1, 10);

            // Assert
            Assert.That(actionResult, Is.TypeOf<OkObjectResult>());

            var okResult = actionResult as OkObjectResult;
            var response = okResult.Value;

            var dataProperty = response.GetType().GetProperty("Data");
            var data = dataProperty.GetValue(response) as IEnumerable<PublisherResponseDto>;

            var totalProperty = response.GetType().GetProperty("Total");
            var total = (int)totalProperty.GetValue(response);
          

            Assert.That(data.Count(), Is.EqualTo(3));
            Assert.That(data.Count(), Is.EqualTo(3));
            Assert.That(data.FirstOrDefault(p => p.Id == 1).Name, Is.EqualTo("ezz"));


            Assert.That(total, Is.EqualTo(3));
        }
        [Test]
        public async Task HttpGet_GetPublisherbyId_ReturnsOkWithPublisherDto()
        {
            // Arrange
            var mockRepo = new Mock<IPublisherRepository>();

            // 1. Define the entity the repository will return
            var repositoryPublisher = new Publisher
            {
                Id = 1,
                Name = "ezz"
            };

            // 2. Setup the mock repository call
            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(repositoryPublisher);

            var logger = new NullLogger<PublisherController>();
            var publisherController = new PublisherController(mockRepo.Object, logger);

            // Act
            // Use the specific generic type for the result
            ActionResult<PublisherResponseDto> actionResult = await publisherController.GetPublisher(1);

            // Assert

            // 1. Verify the repository method was called
            mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);

            // 2. *** KEY FIX: Assert that the .Result is an OkObjectResult (HTTP 200) ***
            //    When the controller uses 'return Ok(...);', the result is found here.
            Assert.That(actionResult.Result, Is.Not.Null, "Expected action result to be set.");
            Assert.That(actionResult.Result, Is.InstanceOf<OkObjectResult>(),
                "Controller did not return an OkObjectResult. Check if it hit the 'NotFound' path.");

            // 3. Extract the OkObjectResult and its value
            var okResult = (OkObjectResult)actionResult.Result;
            Assert.That(okResult.Value, Is.Not.Null, "OkObjectResult value should contain the DTO.");

            // 4. Assert the properties of the returned DTO object
            Assert.That(okResult.Value, Is.InstanceOf<PublisherResponseDto>());
            var returnedDto = (PublisherResponseDto)okResult.Value;

            Assert.That(returnedDto.Id, Is.EqualTo(1));
            Assert.That(returnedDto.Name, Is.EqualTo("ezz"));
        }
        [Test]
        public async Task HttpPost_CreatePublisher_ReturnsCreatedResult()
        {
            // Arrange
            var mockRepo = new Mock<IPublisherRepository>();

            var createDto = new PublisherCreateDto { Name = "omer" };

            // Simulate the entity the repository returns after creation (with generated ID)
            var createdPublisher = new Publisher
            {
                Id = 1,
                Name = "omer"
            };

            // Setup the mock to return the created Publisher when AddAsync is called
            mockRepo.Setup(r => r.AddAsync(It.IsAny<Publisher>()))
                    .ReturnsAsync(createdPublisher);

            var logger = new NullLogger<PublisherController>();
            var controller = new PublisherController(mockRepo.Object, logger);

            // Act
            var actionResult = await controller.CreatePublisher(createDto);

            // Assert

            // 1. Verify the repository was called with the correct Name (trimmed)
            mockRepo.Verify(r => r.AddAsync(It.Is<Publisher>(p => p.Name == "omer")), Times.Once);

            // 2. Assert that the result type is CreatedAtActionResult (HTTP 201)
            Assert.That(actionResult.Result, Is.InstanceOf<CreatedAtActionResult>(),
                "Expected CreatedAtActionResult but received a different result type.");

            var createdResult = (CreatedAtActionResult)actionResult.Result;

            // 3. Assert the value within the Created result is the DTO
            Assert.That(createdResult.Value, Is.InstanceOf<PublisherResponseDto>());
            var returnedDto = (PublisherResponseDto)createdResult.Value;

            // 4. Assert the DTO properties
            Assert.That(returnedDto.Id, Is.EqualTo(1));
            Assert.That(returnedDto.Name, Is.EqualTo("omer"));

            // 5. Assert the CreatedAtAction details (optional but good practice)
            Assert.That(createdResult.ActionName, Is.EqualTo(nameof(controller.GetPublisher)));
        }
    }
}
