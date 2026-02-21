using Microsoft.AspNetCore.Mvc;
using Mission6_Nottingham.Models;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Mission6_Nottingham.Controllers
{
    public class HomeController : Controller
    {
        private MovieEntryContext _context;

        public HomeController(MovieEntryContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Joel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MovieEntry()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();

            return View("MovieEntry", new Movie());
        }
        [HttpPost]
        public IActionResult MovieEntry(Movie response)
        {
            if (!ModelState.IsValid)
            {
                _context.Movies.Add(response);//add record to the database
                _context.SaveChanges();
                return View("Confirmation", response);
            }
            else
            {
                ViewBag.Majors = _context.Categories
                    .OrderBy(x => x.CategoryName)
                    .ToList();
                return View(response);
            }
        }

        public IActionResult ViewDatabase()
        {
            var movies = _context.Movies
                .OrderBy(x => x.Title) 
                .ToList();
            return View(movies);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recordToEdit = _context.Movies
                .Single(x => x.MovieId == id);

            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();

            return View("MovieEntry", recordToEdit);
        }

        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            _context.Update(updatedInfo);
            _context.SaveChanges();
            return RedirectToAction("ViewDatabase");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _context.Movies
                .Single(x => x.MovieId == id);

            return View(recordToDelete);
        }

        [HttpPost]
        public IActionResult Delete(Movie x)
        {
            _context.Movies.Remove(x);
            _context.SaveChanges();

            return RedirectToAction("ViewDatabase");
        }
    }
}