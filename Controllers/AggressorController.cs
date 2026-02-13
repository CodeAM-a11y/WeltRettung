using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WeltRettung.Models;

namespace WeltRettung.Controllers
{
    public class AggressorController : Controller
    {
        private readonly WeltRettungDbContext _context;

        public AggressorController(WeltRettungDbContext context)
        {
            _context = context;
        }

        // GET: Aggressor
        public async Task<IActionResult> Index()
        {
            return View(await _context.Aggressors.ToListAsync());
        }

        // GET: Aggressor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aggressor = await _context.Aggressors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aggressor == null)
            {
                return NotFound();
            }

            return View(aggressor);
        }

        // GET: Aggressor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Aggressor/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Vorname,Nachname,Spezialgebiet")] Aggressor aggressor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(aggressor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            return View(aggressor);
        }

        // GET: Aggressor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aggressor = await _context.Aggressors.FindAsync(id);
            if (aggressor == null)
            {
                return NotFound();
            }
            return View(aggressor);
        }

        // POST: Aggressor/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Vorname,Nachname,Spezialgebiet")] Aggressor aggressor)
        {
            if (id != aggressor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aggressor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AggressorExists(aggressor.Id))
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
            return View(aggressor);
        }

        // GET: Aggressor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aggressor = await _context.Aggressors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aggressor == null)
            {
                return NotFound();
            }

            return View(aggressor);
        }

        // POST: Aggressor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aggressor = await _context.Aggressors.FindAsync(id);
            if (aggressor != null)
            {
                _context.Aggressors.Remove(aggressor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AggressorExists(int id)
        {
            return _context.Aggressors.Any(e => e.Id == id);
        }
    }
}
