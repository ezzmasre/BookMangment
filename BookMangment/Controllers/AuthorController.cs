// BookMangment/Controllers/AuthorController.cs
using Microsoft.AspNetCore.Mvc;
using BookMangment.Repositories;
using BookMangment.DTOs;
using BookMangment.Model;
using BookMangment.Reposotiry;
using static BookMangment.DTO.AuthorDTOs;

namespace BookMangment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorController(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        // GET: api/Author
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorResponseDto>>> GetAuthors()
        {
            var authors = await _authorRepository.GetAllAsync();
            return authors.Select(a => new AuthorResponseDto
            {
                Id = a.Id,
                Name = a.Name
            }).ToList();
        }

        // GET: api/Author/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorResponseDto>> GetAuthor(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null)
                return NotFound($"Author with ID {id} not found");

            return new AuthorResponseDto
            {
                Id = author.Id,
                Name = author.Name
            };
        }

        // POST: api/Author
        [HttpPost]
        public async Task<ActionResult<AuthorResponseDto>> CreateAuthor(AuthorCreateDto createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.Name))
                return BadRequest("Name is required");

            var author = new Author
            {
                Name = createDto.Name.Trim()
            };

            var createdAuthor = await _authorRepository.AddAsync(author);

            return CreatedAtAction(nameof(GetAuthor), new { id = createdAuthor.Id }, new AuthorResponseDto
            {
                Id = createdAuthor.Id,
                Name = createdAuthor.Name
            });
        }

        // PUT: api/Author/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, AuthorUpdateDto updateDto)
        {
            if (string.IsNullOrWhiteSpace(updateDto.Name))
                return BadRequest("Name is required");

            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null)
                return NotFound($"Author with ID {id} not found");

            author.Name = updateDto.Name.Trim();
            await _authorRepository.UpdateAsync(author);
            return NoContent();
        }

        // DELETE: api/Author/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var result = await _authorRepository.DeleteAsync(id);
            if (!result)
                return NotFound($"Author with ID {id} not found");

            return NoContent();
        }
    }
}