using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase {
        private readonly AuthorService _service;
        public AuthorsController(AuthorService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) {
            var author = await _service.GetByIdAsync(id);
            return author == null ? NotFound() : Ok(author);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Author author) => Ok(await _service.AddAsync(author));

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Author author) => Ok(await _service.UpdateAsync(id, author));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
