using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWebAPI.Data;
using TestWebAPI.Models;

namespace TestWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // private static List<Book> books = new List<Book>
        // {
        //     new Book { Id = 1, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = 1960 },
        //     new Book { Id = 2, Title = "1984", Author = "George Orwell", YearPublished = 1949 },
        //     new Book { Id = 3, Title = "Pride and Prejudice", Author = "Jane Austen", YearPublished = 1813 },
        //     new Book { Id = 4, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
        //     new Book { Id = 5, Title = "Moby-Dick", Author = "Herman Melville", YearPublished = 1851 },
        //     new Book { Id = 6, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = 1932 },
        //     new Book { Id = 7, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = 1951 },
        //     new Book { Id = 8, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = 1937 },
        //     new Book { Id = 9, Title = "Fahrenheit 451", Author = "Ray Bradbury", YearPublished = 1953 },
        //     new Book { Id = 10, Title = "Crime and Punishment", Author = "Fyodor Dostoevsky", YearPublished = 1866 }
        // };

        private readonly TestWebAPIContext _context;

        public BooksController(TestWebAPIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book newBook)
        {
            // newBook.Id = await _context.Books.MaxAsync(b => (int?)b.Id) ?? 0;
            if (newBook == null)
            {
                return BadRequest();
            }
            
            // normalize inputs for comparison
            var title = newBook.Title?.Trim() ?? string.Empty;
            var author = newBook.Author?.Trim() ?? string.Empty;
            var year = newBook.YearPublished;

            // check if a matching book already exists (case-insensitive)
            var exists = await _context.Books.AnyAsync(b =>
                b.Title.ToLower() == title.ToLower()
                && b.Author.ToLower() == author.ToLower()
                && b.YearPublished == year);

            if (exists)
            {
                return Conflict("A book with the same title, author and year already exists.");
            }

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
            {
                return NotFound();
            }
            
            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.YearPublished = updatedBook.YearPublished;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
