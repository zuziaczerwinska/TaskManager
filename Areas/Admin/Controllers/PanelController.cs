using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PanelController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<Uzytkownik> _userManager;

        public PanelController(ApplicationDbContext db, UserManager<Uzytkownik> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Admin/Panel
        public async Task<IActionResult> Index()
        {
            ViewBag.LiczbaUzytkownikow = await _db.Users.CountAsync();
            ViewBag.LiczbaZadan = await _db.Zadania.CountAsync();
            ViewBag.LiczbaKategorii = await _db.Kategorie.CountAsync();

            ViewBag.ZadaniaDoZrobienia =
                await _db.Zadania.CountAsync(z => z.Status == StatusZadania.DoZrobienia);
            ViewBag.ZadaniaWTrakcie =
                await _db.Zadania.CountAsync(z => z.Status == StatusZadania.WTrakcie);
            ViewBag.ZadaniaZakonczone =
                await _db.Zadania.CountAsync(z => z.Status == StatusZadania.Zakonczone);

            return View();
        }

        // GET: /Admin/Panel/Uzytkownicy
        public async Task<IActionResult> Uzytkownicy()
        {
            var lista = await _db.Users.OrderBy(u => u.Email).ToListAsync();
            return View(lista);
        }

        // POST: /Admin/Panel/Zablokuj
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Zablokuj(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.CzyZablokowany = true;
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Uzytkownicy));
        }

        // POST: /Admin/Panel/Odblokuj
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Odblokuj(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.CzyZablokowany = false;
            await _userManager.SetLockoutEndDateAsync(user, null);

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Uzytkownicy));
        }
    }
}
