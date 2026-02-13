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
    public class HeldController : Controller
    {
        private readonly WeltRettungDbContext _context;

        public HeldController(WeltRettungDbContext context)
        {
            _context = context;
        }

        // GET: Held
        public async Task<IActionResult> Index()
        {
            
            return View(await _context.Helds.ToListAsync());
        }

        // GET: Held/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var held = await _context.Helds
                .FirstOrDefaultAsync(m => m.Id == id);
            if (held == null)
            {
                return NotFound();
            }

            return View(held);
        }

        // GET: Held/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Held/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Beruf,Vorname,Nachname,EMail,über18,HeldenStärke")] Held held)
        {
            if (ModelState.IsValid)
            {
                _context.Add(held);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(held);
        }

        // GET: Held/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var held = await _context.Helds.FindAsync(id);
            if (held == null)
            {
                return NotFound();
            }
            return View(held);
        }

        // POST: Held/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Beruf,Vorname,Nachname,EMail,über18,HeldenStärke")] Held held)
        {
            if (id != held.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(held);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HeldExists(held.Id))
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
            return View(held);
        }

        // GET: Held/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var held = await _context.Helds
                .FirstOrDefaultAsync(m => m.Id == id);
            var tempBedrohung = _context.Bedrohungs.ToList().Find(x => x.HeldId == held.Id);
            if (tempBedrohung != null)
            {
                return View("Error"); //Fehlerseite anzeigen
            }
            
            if (held == null)
            {
                return NotFound();
            }
            return View(held);
        }

        // POST: Held/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var held = await _context.Helds.FindAsync(id);
            if (held != null)
            {
                _context.Helds.Remove(held);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HeldExists(int id)
        {
            return _context.Helds.Any(e => e.Id == id);
        }

        
        public async Task<IActionResult> BedrohungEliminieren(int id)
        {
            var held = await _context.Helds.FindAsync(id);
            int tempBedrohungId = _context.Bedrohungs.ToList().Find(x => x.HeldId == id).Id;
            var bedrohung = await _context.Bedrohungs.FindAsync(tempBedrohungId);
            if (bedrohung!=null&held!=null)
            {
                if (held.HeldenStärke > bedrohung.Bedrohungsgrad) { _context.Bedrohungs.Remove(bedrohung);}
                else
                {
                    return View("Eliminiert_2");
                }
            }

            await _context.SaveChangesAsync();
            return View("Eliminiert");
        }
    }
}
