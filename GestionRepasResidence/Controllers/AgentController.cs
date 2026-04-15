using GestionRepasResidence.Data;
using GestionRepasResidence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRepasResidence.Controllers
{
    [Authorize(Roles = "Agent")]
    public class AgentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AgentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["TotalReservations"] = _context.Reservations.Count();
            ViewData["ConfirmedReservations"] = _context.Reservations.Count(r => r.PresenceConfirmed);
            ViewData["NotConfirmedReservations"] = _context.Reservations.Count(r => !r.PresenceConfirmed);
            ViewData["TotalMenus"] = _context.Menus.Count();

            return View();
        }

        public async Task<IActionResult> Reservations()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Student)
                .Include(r => r.Menu)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Menus()
        {
            var menus = await _context.Menus
                .Include(m => m.Meal)
                .Include(m => m.Reservations)
                .ToListAsync();

            return View(menus);
        }

        // GET: Agent/ConfirmPresence/5
        public async Task<IActionResult> ConfirmPresence(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Student)
                .Include(r => r.Menu)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Agent/ConfirmPresence/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPresence(int id, bool presenceConfirmed)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation == null)
            {
                return NotFound();
            }

            reservation.PresenceConfirmed = presenceConfirmed;

            _context.Update(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Reservations));
        }
    }
}