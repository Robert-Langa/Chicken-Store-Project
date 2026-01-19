using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Midterm.Data;
using Midterm.Models;

// This was automatically populated using Scaffolding together with it's views
namespace Midterm.Controllers
{
    public class ChickenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChickenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Chicken
        public async Task<IActionResult> Index()
        {
            return View(await _context.Chickens.ToListAsync());
        }

        // GET: Chicken/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chicken = await _context.Chickens
                .FirstOrDefaultAsync(m => m.ChickenId == id);
            if (chicken == null)
            {
                return NotFound();
            }

            return View(chicken);
        }

        // GET: Chicken/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Chicken/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChickenId,Price,Breed,Quantity")] Chicken chicken)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chicken);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chicken);
        }

        // GET: Chicken/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chicken = await _context.Chickens.FindAsync(id);
            if (chicken == null)
            {
                return NotFound();
            }
            return View(chicken);
        }

        // POST: Chicken/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChickenId,Price,Breed,Quantity")] Chicken chicken)
        {
            if (id != chicken.ChickenId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chicken);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChickenExists(chicken.ChickenId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(chicken);
        }

        // GET: Chicken/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chicken = await _context.Chickens
                .FirstOrDefaultAsync(m => m.ChickenId == id);
            if (chicken == null)
            {
                return NotFound();
            }

            return View(chicken);
        }

        // POST: Chicken/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chicken = await _context.Chickens.FindAsync(id);
            if (chicken != null)
            {
                _context.Chickens.Remove(chicken);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChickenExists(int id)
        {
            return _context.Chickens.Any(e => e.ChickenId == id);
        }
    }
}
