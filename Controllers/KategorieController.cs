using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Authorize]
    public class KategorieController : Controller
    {
        private readonly ApplicationDbContext _db;

        public KategorieController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Kategorie
        public async Task<IActionResult> Index()
        {
            var kategorie = await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync();
            return View(kategorie);
        }

        // GET: /Kategorie/Dodaj
        public IActionResult Dodaj()
        {
            return View();
        }

        // POST: /Kategorie/Dodaj
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(Kategoria kategoria)
        {
            if (!ModelState.IsValid) return View(kategoria);

            _db.Kategorie.Add(kategoria);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Kategorie/Edytuj/5
        public async Task<IActionResult> Edytuj(int id)
        {
            var kategoria = await _db.Kategorie.FindAsync(id);
            if (kategoria == null) return NotFound();
            return View(kategoria);
        }

        // POST: /Kategorie/Edytuj/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(int id, Kategoria dane)
        {
            var kategoria = await _db.Kategorie.FindAsync(id);
            if (kategoria == null) return NotFound();

            if (!ModelState.IsValid) return View(dane);

            kategoria.Nazwa = dane.Nazwa;
            kategoria.Opis = dane.Opis;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Kategorie/Usun/5
        public async Task<IActionResult> Usun(int id)
        {
            var kategoria = await _db.Kategorie.FindAsync(id);
            if (kategoria == null) return NotFound();
            return View(kategoria);
        }

        // POST: /Kategorie/Usun/5
        [HttpPost, ActionName("Usun")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UsunPotwierdz(int id)
        {
            var kategoria = await _db.Kategorie.FindAsync(id);
            if (kategoria == null) return NotFound();

            var maZadania = await _db.Zadania.AnyAsync(z => z.KategoriaId == id);
            if (maZadania)
            {
                ModelState.AddModelError("", "Nie można usunąć kategorii, ponieważ są do niej przypisane zadania.");
                return View(kategoria);
            }

            _db.Kategorie.Remove(kategoria);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
