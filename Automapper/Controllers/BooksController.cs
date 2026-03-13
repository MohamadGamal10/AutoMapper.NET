using Automapper.DTOs;
using Automapper.Models;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Automapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IMapper _mapper;

        public BooksController(IMapper mapper)
        {
            _mapper = mapper;
        }
        List<Book> books = new List<Book>()
        {
            new Book(){BookId=1,Title="Book 1",Summary="Summary 1",Author="Author 1",Price=0},
            new Book(){BookId=2,Title="Book 2",Summary="Summary 2",Author="Author 2",Price=20},
            new Book(){BookId=3,Title="Book 3",Summary="Summary 3",Author="Author 3",Price=30},
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            //var result = books.Select(b => new BookDto()
            //{
            //    Id = b.Id,
            //    Title = b.Title,
            //    Summary = b.Summary,
            //    Author = b.Author,
            //    Price = b.Price
            //});
            var result = _mapper.Map<List<BookDto>>(books);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult Details(int id)
        {
            var result = _mapper.Map<BookDto>(books.SingleOrDefault(x => x.BookId == id));
            return Ok(result);
        }
        [HttpPost]
        public IActionResult Create(BookDto dto)
        {
            var result = _mapper.Map<Book>(dto);
            return Ok(result);
        }
    }
}
