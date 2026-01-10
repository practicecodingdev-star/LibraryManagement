using LibraryManagement.Models.DTOs;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("book")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }
        [Authorize(Roles = "Librarian,Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddBook([FromBody] BookDTO dto)
        {
            await _service.AddBookAsync(dto);
            return Ok("Book is added");
        }
    }
}
