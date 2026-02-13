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
    public class BedrohungController : Controller
    {
        private readonly WeltRettungDbContext _context;

        public BedrohungController(WeltRettungDbContext context)
        {
            _context = context;
        }

        // GET: Bedrohung
        public async Task<IActionResult> Index()
        {
            var weltRettungDbContext = _context.Bedrohungs.Include(b => b.Aggressor).Include(b => b.Held);
            return View(await weltRettungDbContext.ToListAsync());
        }

        // GET: Bedrohung/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohungs
                .Include(b => b.Aggressor)
                .Include(b => b.Held)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bedrohung == null)
            {
                return NotFound();
            }

            return View(bedrohung);
        }

        // GET: Bedrohung/Create
        public IActionResult Create()
        {
            ViewData["AggressorId"] = new SelectList(_context.Aggressors, "Id", "Id");
            ViewData["HeldId"] = new SelectList(_context.Helds, "Id", "Id");
            return View();
        }

        // POST: Bedrohung/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Bedrohungsname,BedrohungReal,Bedrohungsgrad,AggressorId,HeldId")] Bedrohung bedrohung)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bedrohung);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["AggressorId"] = new SelectList(_context.Aggressors, "Id", "Id", bedrohung.AggressorId);
            ViewData["HeldId"] = new SelectList(_context.Helds, "Id", "Id", bedrohung.HeldId);
            return View(bedrohung);
        }

        // GET: Bedrohung/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohungs.FindAsync(id);
            if (bedrohung == null)
            {
                return NotFound();
            }
            ViewData["AggressorId"] = new SelectList(_context.Aggressors, "Id", "Id", bedrohung.AggressorId);
            ViewData["HeldId"] = new SelectList(_context.Helds, "Id", "Id", bedrohung.HeldId);
            return View(bedrohung);
        }

        // POST: Bedrohung/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Bedrohungsname,BedrohungReal,Bedrohungsgrad,AggressorId,HeldId")] Bedrohung bedrohung)
        {
            if (id != bedrohung.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bedrohung);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BedrohungExists(bedrohung.Id))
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
            ViewData["AggressorId"] = new SelectList(_context.Aggressors, "Id", "Id", bedrohung.AggressorId);
            ViewData["HeldId"] = new SelectList(_context.Helds, "Id", "Id", bedrohung.HeldId);
            return View(bedrohung);
        }

        // GET: Bedrohung/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohungs
                .Include(b => b.Aggressor)
                .Include(b => b.Held)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bedrohung == null)
            {
                return NotFound();
            }
            var tempHeld = await _context.FindAsync(typeof(Held), bedrohung.HeldId);
            if (tempHeld != null)
            {
                return View(bedrohung);
            }

            return View(bedrohung);
        }

        // POST: Bedrohung/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bedrohung = await _context.Bedrohungs.FindAsync(id);
            if (bedrohung != null)
            {
                _context.Bedrohungs.Remove(bedrohung);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BedrohungExists(int id)
        {
            return _context.Bedrohungs.Any(e => e.Id == id);
        }
    }
}
