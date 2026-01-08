using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using F1_Teams.System.Data;
using F1_Teams.System.Models;

namespace F1_Teams.System.Controllers
{
    public class Formula1Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Formula1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Formula1
        public async Task<IActionResult> Index()
        {
            return View(await _context.Formula1.ToListAsync());
        }

        // GET: Formula1/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var formula1 = await _context.Formula1
                .FirstOrDefaultAsync(m => m.Team == id);
            if (formula1 == null)
            {
                return NotFound();
            }

            return View(formula1);
        }

        // GET: Formula1/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Formula1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Team,Player1,Player2,Number,Engine")] Formula1 formula1)
        {
            if (ModelState.IsValid)
            {
                _context.Add(formula1);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(formula1);
        }

        // GET: Formula1/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var formula1 = await _context.Formula1.FindAsync(id);
            if (formula1 == null)
            {
                return NotFound();
            }
            return View(formula1);
        }

        // POST: Formula1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Team,Player1,Player2,Number,Engine")] Formula1 formula1)
        {
            if (id != formula1.Team)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(formula1);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Formula1Exists(formula1.Team))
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
            return View(formula1);
        }

        // GET: Formula1/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var formula1 = await _context.Formula1
                .FirstOrDefaultAsync(m => m.Team == id);
            if (formula1 == null)
            {
                return NotFound();
            }

            return View(formula1);
        }

        // POST: Formula1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var formula1 = await _context.Formula1.FindAsync(id);
            if (formula1 != null)
            {
                _context.Formula1.Remove(formula1);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Formula1Exists(string id)
        {
            return _context.Formula1.Any(e => e.Team == id);
        }
    }
}
