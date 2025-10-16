using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagementSystemMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LibraryManagementSystemMVC.Controllers
{
    public class HomeController : Controller
    {   
        public IActionResult Index()
        {
            ViewBag.Username = User.Identity.Name;
            //return RedirectToAction("Index", "Books");
            return View();
        }
    
    }
}
