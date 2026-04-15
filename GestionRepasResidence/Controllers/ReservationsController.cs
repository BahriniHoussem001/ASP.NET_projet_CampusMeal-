using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionRepasResidence.Data;
using GestionRepasResidence.Models;
using Microsoft.AspNetCore.Authorization;

namespace GestionRepasResidence.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index(string filter)
        {
            var reservationsBaseQuery = _context.Reservations
                .Include(r => r.Student)
                .Include(r => r.Menu)
                .AsQueryable();

            ViewData["TotalReservations"] = await reservationsBaseQuery.CountAsync();
            ViewData["ConfirmedReservations"] = await reservationsBaseQuery.CountAsync(r => r.PresenceConfirmed);
            ViewData["NotConfirmedReservations"] = await reservationsBaseQuery.CountAsync(r => !r.PresenceConfirmed);

            var reservationsQuery = _context.Reservations
                .Include(r => r.Student)
                .Include(r => r.Menu)
                .AsQueryable();

            if (filter == "confirmed")
            {
                reservationsQuery = reservationsQuery.Where(r => r.PresenceConfirmed);
            }
            else if (filter == "notconfirmed")
            {
                reservationsQuery = reservationsQuery.Where(r => !r.PresenceConfirmed);
            }

            ViewData["CurrentFilter"] = filter;

            return View(await reservationsQuery.ToListAsync());
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Menu)
                .Include(r => r.Student)
                .FirstOrDefaultAsync(m => m.ReservationId == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        public IActionResult Create()
        {
            ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu");
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReservationId,DateReservation,Status,StudentId,MenuId")] Reservation reservation)
        {
            var menu = await _context.Menus
                .FirstOrDefaultAsync(m => m.MenuId == reservation.MenuId);

            if (menu == null)
            {
                ModelState.AddModelError("", "Selected menu not found.");
            }
            else
            {
                int reservedCountForDay = await _context.Reservations
                    .Include(r => r.Menu)
                    .CountAsync(r => r.Menu.DateMenu.Date == menu.DateMenu.Date);

                if (reservedCountForDay >= menu.CapaciteMax)
                {
                    ModelState.AddModelError("", "This menu is full for this day.");
                }

                bool studentAlreadyReservedForDay = await _context.Reservations
                    .Include(r => r.Menu)
                    .AnyAsync(r => r.StudentId == reservation.StudentId &&
                                   r.Menu.DateMenu.Date == menu.DateMenu.Date);

                if (studentAlreadyReservedForDay)
                {
                    ModelState.AddModelError("", "This student already has a reservation for this day.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu", reservation.MenuId);
                ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", reservation.StudentId);
                return View(reservation);
            }

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu", reservation.MenuId);
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", reservation.StudentId);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReservationId,DateReservation,Status,StudentId,MenuId,PresenceConfirmed")] Reservation reservation)
        {
            if (id != reservation.ReservationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.ReservationId))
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
            ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu", reservation.MenuId);
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", reservation.StudentId);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Menu)
                .Include(r => r.Student)
                .FirstOrDefaultAsync(m => m.ReservationId == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Menu)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Menu == null)
            {
                TempData["DeleteError"] = "Associated menu not found.";
                return RedirectToAction(nameof(Index));
            }

            if (reservation.Menu.DateMenu.Date < DateTime.Now.Date)
            {
                TempData["DeleteError"] = "Cancellation is no longer allowed because the menu date has already passed.";
                return RedirectToAction(nameof(Index));
            }

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            TempData["DeleteSuccess"] = "Reservation cancelled successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.ReservationId == id);
        }
    }
}
