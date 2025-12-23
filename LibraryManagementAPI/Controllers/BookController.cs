using LibraryManagementAPI.Interface;
using LibraryManagementAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBook _repo;

        public BookController(IBook repo)
        {
            _repo = repo;
        }

        [HttpPost("CreateBook")]
        public IActionResult Create(BookModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState
                    .Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();

                return BadRequest(new
                {
                    success = false,
                    message = firstError
                });


            }


            var msg = _repo.CreateBook(model);
            return Ok(new { Message = msg });
        }


        [HttpPut("UpdateBook")]
        public IActionResult Update(BookModel model)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var msg = _repo.UpdateBook(model);
            return Ok(new { Message = msg });
        }


        [HttpDelete("DeleteBook/{id}")]
        public IActionResult DeleteBook(int id)
        {
            var msg = _repo.DeleteBook(id);

            if (msg.StartsWith("200"))
            {
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = msg
                });
            }

            if (msg.StartsWith("404"))
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = msg
                });
            }

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = msg
            });
        }


        [HttpGet("GetAllBook")]
        public IActionResult Get()
        {
            return Ok(_repo.GetAllBook());
        }

        [HttpGet("GetBookById/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetBookById(id);

            if (data == null)
                return NotFound(new { Message = "Book not found" });

            return Ok(data);
        }

        [HttpGet("GetAvailableBooks")]
        public IActionResult GetAvailableBooks()
        {
            var books = _repo.GetAvailableBooks();

            return Ok(books.Select(b => new
            {
                b.BookUid,
                b.Title
            }));
        }

    }
}
