using GestionRepasResidence.Data;
using GestionRepasResidence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionRepasResidence.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            ViewData["TotalMeals"] = _context.Meals.Count();
            ViewData["TotalMenus"] = _context.Menus.Count();
            ViewData["TotalStudents"] = _context.Students.Count();
            ViewData["TotalReservations"] = _context.Reservations.Count();
            ViewData["ConfirmedReservations"] = _context.Reservations.Count(r => r.PresenceConfirmed);
            ViewData["NotConfirmedReservations"] = _context.Reservations.Count(r => !r.PresenceConfirmed);

            return View();
        }

        [HttpGet]
        public IActionResult AssignRole()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string email, string roleName)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(roleName))
            {
                ViewBag.Message = "Email and role are required.";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ViewBag.Message = "User not found.";
                return View();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Contains(roleName))
            {
                ViewBag.Message = $"User already has role '{roleName}'.";
                return View();
            }

            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                {
                    ViewBag.Message = "Failed to remove existing roles.";
                    return View();
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, roleName);

            if (addResult.Succeeded)
            {
                ViewBag.Message = $"Role '{roleName}' assigned successfully to {email}.";
            }
            else
            {
                ViewBag.Message = "Failed to assign role.";
            }

            return View();
        }
    }
}