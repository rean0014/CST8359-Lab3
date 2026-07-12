using Microsoft.AspNetCore.Mvc;
using Lab3.Models;
using Lab3.Data;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        private ApplicationDbContext _context;

        public WorkshopsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Confirm(Rsvp model)
        {
            ViewData["Message"] = "Thanks for registering, " + model.FullName;
            return View(model);
        }

        // Getting the registrations from the database rather than hardcoding them in the controller
        public IActionResult Registrations()
        {
            var registrations = _context.Rsvps.ToList();
            return View(registrations);
        }
    }
}
