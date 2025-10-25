using Azure.Core.Pipeline;
using BookStore.Data;
using BookStore.Models;
using BookStore.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext dbContext;

        public BookController(AppDbContext appDbContext)
        {
            this.dbContext = appDbContext;
        }

        public async Task<IActionResult> Index()
        {
            List<Book> books = await dbContext.Books.ToListAsync();
            return View(books);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddBook model)
        {
            if (ModelState.IsValid)
            {
                Book movieEntity = new Book()
                {
                    Title = model.Title,
                    Author = model.Author,
                    RealeaseDate = model.RealeaseDate,
                    ISBN = model.ISBN,
                    Pages = model.Pages
                };
                //Dodanie obiektu do kolekcji DbSet - nic nie zostało jeszcze zapisane w bazie danych
                await dbContext.Books.AddAsync(movieEntity);

                //Zapis do bazy danych
                await dbContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            Book book = await dbContext.Books.FindAsync(id);

            if (book == null)
            {
                ViewBag.BookId = id;
                return View(null);
            }

            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Book model)
        {
            Book book = await dbContext.Books.FindAsync(model.Id);

            if (book is not null)
            {
                book.Title = model.Title;
                book.Author = model.Author;
                book.RealeaseDate = model.RealeaseDate;
                book.ISBN= model.ISBN;
                book.Pages= model.Pages;

                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
