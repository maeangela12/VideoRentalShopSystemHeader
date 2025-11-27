using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VideoRentalShopSystemHeader.Data;
using VideoRentalShopSystemHeader.Models.VideoRentalShopSystemHeader.Models;

namespace VideoRentalShopSystemHeader.Controllers
{
    public class RentalHeadersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalHeadersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RentalHeaders
        public async Task<IActionResult> Index()
        {
            return View(await _context.RentalHeaders.ToListAsync());
        }

        // GET: RentalHeaders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalHeaders = await _context.RentalHeaders
                .FirstOrDefaultAsync(m => m.RentalHeadersId == id);
            if (rentalHeaders == null)
            {
                return NotFound();
            }

            return View(rentalHeaders);
        }

        // GET: RentalHeaders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RentalHeaders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RentalHeadersId,CustomerId,RentalDate,ReturnDate,TotalAmount")] RentalHeaders rentalHeaders)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rentalHeaders);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rentalHeaders);
        }

        // GET: RentalHeaders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalHeaders = await _context.RentalHeaders.FindAsync(id);
            if (rentalHeaders == null)
            {
                return NotFound();
            }
            return View(rentalHeaders);
        }

        // POST: RentalHeaders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RentalHeadersId,CustomerId,RentalDate,ReturnDate,TotalAmount")] RentalHeaders rentalHeaders)
        {
            if (id != rentalHeaders.RentalHeadersId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rentalHeaders);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RentalHeadersExists(rentalHeaders.RentalHeadersId))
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
            return View(rentalHeaders);
        }

        // GET: RentalHeaders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rentalHeaders = await _context.RentalHeaders
                .FirstOrDefaultAsync(m => m.RentalHeadersId == id);
            if (rentalHeaders == null)
            {
                return NotFound();
            }

            return View(rentalHeaders);
        }

        // POST: RentalHeaders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rentalHeaders = await _context.RentalHeaders.FindAsync(id);
            if (rentalHeaders != null)
            {
                _context.RentalHeaders.Remove(rentalHeaders);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RentalHeadersExists(int id)
        {
            return _context.RentalHeaders.Any(e => e.RentalHeadersId == id);
        }
    }
}
