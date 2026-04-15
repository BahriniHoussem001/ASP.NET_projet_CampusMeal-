using GestionRepasResidence.Data;
using GestionRepasResidence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRepasResidence.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<Student?> GetConnectedStudentAsync()
        {
            var userEmail = User.Identity?.Name;

            return await _context.Students
                .FirstOrDefaultAsync(s => s.Email == userEmail);
        }

        private bool ProfileIncomplete(Student? student)
        {
            if (student == null) return true;

            return student.Nom == "New"
                   || student.Prenom == "Student"
                   || student.Chambre == "Not assigned";
        }

        public async Task<IActionResult> Index()
        {
            var student = await GetConnectedStudentAsync();

            if (ProfileIncomplete(student))
            {
                return RedirectToAction(nameof(CompleteProfile));
            }

            ViewData["TotalMenus"] = await _context.Menus.CountAsync();
            ViewData["AvailableMenus"] = await _context.Menus.CountAsync(m => m.CapaciteMax > 0);
            ViewData["TotalReservations"] = await _context.Reservations.CountAsync(r => r.StudentId == student.StudentId);

            return View();
        }

        public async Task<IActionResult> Menus()
        {
            var student = await GetConnectedStudentAsync();

            if (ProfileIncomplete(student))
            {
                return RedirectToAction(nameof(CompleteProfile));
            }

            var menus = await _context.Menus
                .Include(m => m.Meal)
                .Include(m => m.Reservations)
                .ToListAsync();

            return View(menus);
        }

        public async Task<IActionResult> Reservations()
        {
            var student = await GetConnectedStudentAsync();

            if (ProfileIncomplete(student))
            {
                return RedirectToAction(nameof(CompleteProfile));
            }

            var reservations = await _context.Reservations
                .Include(r => r.Menu)
                    .ThenInclude(m => m.Meal)
                .Include(r => r.Student)
                .Where(r => r.StudentId == student.StudentId)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> CreateReservation()
        {
            var student = await GetConnectedStudentAsync();

            if (ProfileIncomplete(student))
            {
                return RedirectToAction(nameof(CompleteProfile));
            }

            ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu");
            ViewBag.StudentEmail = User.Identity?.Name;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation([Bind("MenuId")] Reservation reservation)
        {
            var student = await GetConnectedStudentAsync();
            var userEmail = User.Identity?.Name;

            if (ProfileIncomplete(student))
            {
                return RedirectToAction(nameof(CompleteProfile));
            }

            var menu = await _context.Menus
                .FirstOrDefaultAsync(m => m.MenuId == reservation.MenuId);

            ModelState.Remove("StudentId");
            ModelState.Remove("Status");
            ModelState.Remove("DateReservation");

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
                    .AnyAsync(r => r.StudentId == student.StudentId &&
                                   r.Menu.DateMenu.Date == menu.DateMenu.Date);

                if (studentAlreadyReservedForDay)
                {
                    ModelState.AddModelError("", "You already have a reservation for this day.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["MenuId"] = new SelectList(_context.Menus, "MenuId", "DateMenu", reservation.MenuId);
                ViewBag.StudentEmail = userEmail;
                return View(reservation);
            }

            reservation.StudentId = student.StudentId;
            reservation.Status = "Reserved";
            reservation.DateReservation = DateTime.Now;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["CreateSuccess"] = "Reservation created successfully.";
            return RedirectToAction(nameof(Reservations));
        }

        [HttpGet]
        public async Task<IActionResult> CompleteProfile()
        {
            var student = await GetConnectedStudentAsync();

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteProfile([Bind("StudentId,Nom,Prenom,Email,Chambre")] Student formStudent)
        {
            var student = await GetConnectedStudentAsync();

            if (student == null)
            {
                return NotFound();
            }

            ModelState.Remove("NumeroEtudiant");

            if (!ModelState.IsValid)
            {
                return View(formStudent);
            }

            student.Nom = formStudent.Nom;
            student.Prenom = formStudent.Prenom;
            student.Chambre = formStudent.Chambre;

            _context.Update(student);
            await _context.SaveChangesAsync();

            TempData["ProfileSuccess"] = "Profile completed successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}