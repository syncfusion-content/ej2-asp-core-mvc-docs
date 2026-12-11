using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ListBoxController : Controller
    {
        public ActionResult virtualscroll()
        {
            var firstNames = new[] { "John", "Emma", "Michael", "Sophia", "Daniel", "Olivia", "James", "Ava", "William", "Isabella", "Benjamin", "Mia", "Lucas", "Charlotte", "Henry", "Amelia", "Alexander", "Harper", "Ethan", "Evelyn", "Noah", "Abigail", "Liam", "Ella", "Mason" };
            var lastNames = new[] { "Anderson", "Wilson", "Brown", "Davis", "Miller", "Moore", "Taylor", "Thomas", "Jackson", "White", "Harris", "Martin", "Thompson", "Garcia", "Martinez", "Robinson", "Clark", "Lewis", "Lee", "Walker", "Hall", "Allen", "Young", "King", "Scott" };

            ViewBag.data = Enumerable.Range(1, 150).Select(i => new Employee
            {
                Id = "emp" + i,
                Text = firstNames[(i - 1) % firstNames.Length] + " " + lastNames[((i - 1) / firstNames.Length) % lastNames.Length]
            }).ToList();
            return View();
        }
    }

    public class Employee
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }
}
