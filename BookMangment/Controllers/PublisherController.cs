// BookMangment/Controllers/PublisherController.cs
using Microsoft.AspNetCore.Mvc;
using BookMangment.Repositories;
using BookMangment.DTOs;
using BookMangment.Model;
using static BookMangment.DTO.PublisherDTOs;
using Microsoft.AspNetCore.Authorization;

namespace BookMangment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PublisherController : ControllerBase
    {
        private readonly IPublisherRepository _publisherRepository;
        private readonly ILogger<PublisherController> _logger;


        public PublisherController(IPublisherRepository publisherRepository, ILogger<PublisherController> logger    )
        {
            _publisherRepository = publisherRepository;
            _logger = logger;
        }

        // GET: api/Publisher
        [HttpGet]
        public async Task<ActionResult> GetPublishers(
    string sort = null,
    int pageNumber = 1,
    int pageSize = 10)
        {
            var result = await _publisherRepository.GetAllAsync(sort, pageNumber, pageSize);

            try
            {
                _logger.LogInformation("this just log");
                return Ok(new
                {
                    Total = result.TotalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = result.Data.Select(p => new PublisherResponseDto
                    {
                        Id = p.Id,
                        Name = p.Name
                    })
                });
            }
            catch (Exception)
            {
                return BadRequest("Sorry , we cant load the publisher");
            }
        }


        // GET: api/Publisher/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PublisherResponseDto>> GetPublisher(int id)
        {
            var publisher = await _publisherRepository.GetByIdAsync(id);
            if (publisher == null)
                return NotFound($"Publisher with ID {id} not found");

            return Ok( new PublisherResponseDto
            {
                Id = publisher.Id,
                Name = publisher.Name
            });
        }

        // POST: api/Publisher
        [HttpPost]
        public async Task<ActionResult<PublisherResponseDto>> CreatePublisher(PublisherCreateDto createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.Name))
                return BadRequest("Name is required");

            var publisher = new Publisher
            {
                Name = createDto.Name.Trim()
            };

            var createdPublisher = await _publisherRepository.AddAsync(publisher);

            return CreatedAtAction(nameof(GetPublisher), new { id = createdPublisher.Id }, new PublisherResponseDto
            {
                Id = createdPublisher.Id,
                Name = createdPublisher.Name
            });
        }

        // PUT: api/Publisher/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublisher(int id, PublisherUpdateDto updateDto)
        {
            if (string.IsNullOrWhiteSpace(updateDto.Name))
                return BadRequest("Name is required");

            var publisher = await _publisherRepository.GetByIdAsync(id);
            if (publisher == null)
                return NotFound($"Publisher with ID {id} not found");

            publisher.Name = updateDto.Name.Trim();
            await _publisherRepository.UpdateAsync(publisher);
            return NoContent();
        }

        // DELETE: api/Publisher/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublisher(int id)
        {
            var result = await _publisherRepository.DeleteAsync(id);
            if (!result)
                return NotFound($"Publisher with ID {id} not found");

            return NoContent();
        }
    }
}