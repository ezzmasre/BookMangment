using BookMangment.Data;
using BookMangment.Model;
using BookMangment.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace My_book_test
{
    public class PublisherServiceTests
    {
        private DbContextApp _context;
        private PublisherService _publisherService;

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
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            _context?.Database.EnsureDeleted();
            _context?.Dispose();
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

        // -----------------------------------------------------------
        // TESTS
        // -----------------------------------------------------------

        [Test]
        public async Task GetAll_NoSort_NoPaging_ReturnsAll()
        {
            var result = await _publisherService.GetAllAsync("");

            Assert.That(result.TotalCount, Is.EqualTo(3));
            Assert.That(result.Data.Count(), Is.EqualTo(3));
        }

        [Test]
        public async Task GetAll_WithSort_ReturnsFiltered()
        {
            var result = await _publisherService.GetAllAsync("ez");

            Assert.That(result.TotalCount, Is.EqualTo(1));
            Assert.That(result.Data.First().Name, Is.EqualTo("ezz"));
        }

        [Test]
        public async Task GetAll_WithPaging_ReturnsCorrectPage()
        {
            var result = await _publisherService.GetAllAsync("", pageNumber: 2, pageSize: 1);

            Assert.That(result.TotalCount, Is.EqualTo(3));
            Assert.That(result.Data.Count(), Is.EqualTo(1));
        }



        // -----------------------------------------------------------
        // GetById
        // -----------------------------------------------------------
        [Test]
        public async Task GetById_ExistingId_ReturnsPublisher()
        {
            var publisher = await _publisherService.GetByIdAsync(1);

            Assert.IsNotNull(publisher);
            Assert.That(publisher.Name, Is.EqualTo("ezz"));
        }

        [Test]
        public async Task GetById_NotExistingId_ReturnsNull()
        {
            var publisher = await _publisherService.GetByIdAsync(999);

            Assert.IsNull(publisher);
        }


        // -----------------------------------------------------------
        // Add
        // -----------------------------------------------------------
        [Test]
        public async Task AddAsync_AddsPublisherSuccessfully()
        {
            var newPublisher = new Publisher { Id = 10, Name = "newPub" };

            var result = await _publisherService.AddAsync(newPublisher);

            Assert.That(result.Name, Is.EqualTo("newPub"));
            Assert.That(_context.publishers.Count(), Is.EqualTo(4));
        }


        // -----------------------------------------------------------
        // Update
        // -----------------------------------------------------------
        [Test]
        public async Task UpdateAsync_UpdatesPublisherSuccessfully()
        {
            var pub = await _publisherService.GetByIdAsync(1);
            pub.Name = "updatedName";

            var result = await _publisherService.UpdateAsync(pub);

            Assert.That(result.Name, Is.EqualTo("updatedName"));
        }


        // -----------------------------------------------------------
        // Delete
        // -----------------------------------------------------------
        [Test]
        public async Task DeleteAsync_ExistingId_ReturnsTrue()
        {
            var result = await _publisherService.DeleteAsync(2);

            Assert.IsTrue(result);
            Assert.That(_context.publishers.Any(p => p.Id == 2), Is.False);
        }

        [Test]
        public async Task DeleteAsync_NotExistingId_ReturnsFalse()
        {
            var result = await _publisherService.DeleteAsync(1000);

            Assert.IsFalse(result);
        }
    }
}
