using Microsoft.AspNetCore.Mvc;
using Lab3.Models;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        private static List<Rsvp> _registrations = new List<Rsvp>
        {
            new Rsvp { FullName = "Bianca Ibarra", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
            new Rsvp { FullName = "David Jose", NeedsAccommodation = false, WorkshopTitle = "EF Core Intro" },
            new Rsvp { FullName = "Emma Johans", NeedsAccommodation = true, WorkshopTitle = "Razor Essentials" }
        };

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
            _registrations.Add(model);
            ViewData["Message"] = "Thanks for registering, " + model.FullName;
            return View(model);
        }

        public IActionResult Registrations()
        {
            return View(_registrations);
        }
    }
}
