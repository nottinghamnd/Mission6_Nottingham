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
            return View();
        }
        [HttpPost]
        public IActionResult MovieEntry(NewMovie response)
        {
            if (!ModelState.IsValid)
            {
                return View(response);
            }

            _context.Movies.Add(response);//add record to the database
            _context.SaveChanges();

            return View("Confirmation", response);
        }
    }
}
