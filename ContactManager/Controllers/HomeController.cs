/*Virginia Villalobos
    COP4813.0M1
    HomeController.cs
*/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ContactManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Controllers
{
    public class HomeController : Controller
    {
        private ContactDetails context { get; set; }
        public HomeController(ContactDetails ctx)
        {
            context = ctx;
        }


        public IActionResult Index()
        {
            var contacts = context.Contacts.Include(m => m.Category).OrderBy(
            m => m.FirstName).ToList();
            return View(contacts);
        }
    }
}
