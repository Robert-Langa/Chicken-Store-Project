using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Midterm.Data;
using Midterm.Models;

namespace Midterm.Controllers
{
    public class ContactController : Controller
    {   // GET: Contact that will take the properties/ form fields and send them to the view so as 
        // it can be seen
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        // POST: Contant will be sent to the console, usually it is used to send to the server
        [HttpPost]
        public IActionResult Index(string name, string email, string message)
        {
            Console.WriteLine($"[CONTACT] Name: {name}, Email: {email}, Message: {message}");
            ViewBag.Confirmation = "Thank you for your message!, Please come again";
            return View();
        }
    }
}