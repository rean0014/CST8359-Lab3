using Lab3.Models;

namespace Lab3.Data
{
    public class DbInitializer
    {
        // Seeds the database with initial data if it is empty
        public static void Initialize(ApplicationDbContext context)
        {
            // Create the database if it does not exist - hover over the method to read the documentation
            context.Database.EnsureCreated();

            if (context.Rsvps.Any())
            {
                return;   // DB has already been seeded
            }

            var rsvps = new Rsvp[]
            {
                new Rsvp { FullName = "Bad Bunny", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
                new Rsvp { FullName = "Young Miko", NeedsAccommodation = false, WorkshopTitle = "EF Core Intro" },
                new Rsvp { FullName = "Eladio Carrion", NeedsAccommodation = true, WorkshopTitle = "Razor Essentials" }
            };

            foreach (Rsvp r in rsvps)
            {
                context.Rsvps.Add(r);
            }

            context.SaveChanges();
        }
    }
}