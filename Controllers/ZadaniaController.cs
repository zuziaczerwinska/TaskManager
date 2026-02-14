using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    [Authorize]
    public class ZadaniaController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<Uzytkownik> _userManager;

        public ZadaniaController(ApplicationDbContext db, UserManager<Uzytkownik> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Zadania/Moje
        public async Task<IActionResult> Moje(StatusZadania? status, int? kategoriaId, string? sort)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var query = _db.Zadania
                .Include(z => z.Kategoria)
                .Where(z => z.UzytkownikId == uzytkownikId);

            if (status.HasValue)
                query = query.Where(z => z.Status == status.Value);

            if (kategoriaId.HasValue)
                query = query.Where(z => z.KategoriaId == kategoriaId.Value);

            query = sort switch
            {
                "utworzone_rosnaco" => query.OrderBy(z => z.DataUtworzenia),
                "termin_rosnaco" => query.OrderBy(z => z.TerminWykonania),
                "termin_malejaco" => query.OrderByDescending(z => z.TerminWykonania),
                _ => query.OrderByDescending(z => z.DataUtworzenia),
            };

            ViewBag.Kategorie = new SelectList(
                await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync(),
                "Id", "Nazwa", kategoriaId);

            ViewBag.Statusy = Enum.GetValues(typeof(StatusZadania))
                .Cast<StatusZadania>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = s.ToString(),
                    Selected = (status == s)
                })
                .ToList();

            ViewBag.Sort = sort;

            return View(await query.ToListAsync());
        }

        // GET: /Zadania/Dodaj
        public async Task<IActionResult> Dodaj()
{
    ViewBag.Kategorie = new SelectList(
        await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync(),
        "Id", "Nazwa");

    return View(new Zadanie());
}

        

        // POST: /Zadania/Dodaj  (status ustawiamy automatycznie)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(Zadanie zadanie)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            // pola techniczne
            zadanie.UzytkownikId = uzytkownikId;
            zadanie.DataUtworzenia = DateTime.UtcNow;

            // ✅ AUTOMATYCZNY STATUS STARTOWY
            zadanie.Status = StatusZadania.DoZrobienia;
            zadanie.CzyWykonane = false;
            zadanie.DataWykonania = null;

            // usuwamy walidację pól, których nie ma w formularzu
            ModelState.Remove(nameof(Zadanie.UzytkownikId));
            ModelState.Remove(nameof(Zadanie.DataUtworzenia));
            ModelState.Remove(nameof(Zadanie.Status));
            ModelState.Remove(nameof(Zadanie.CzyWykonane));
            ModelState.Remove(nameof(Zadanie.DataWykonania));
            ModelState.Remove(nameof(Zadanie.Uzytkownik));

            if (!ModelState.IsValid)
            {
                ViewBag.Kategorie = new SelectList(
                    await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync(),
                    "Id", "Nazwa", zadanie.KategoriaId);

                return View(zadanie);
            }

            _db.Zadania.Add(zadanie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Moje));
        }

        // GET: /Zadania/Szczegoly/5
        public async Task<IActionResult> Szczegoly(int id)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .Include(z => z.Kategoria)
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            return View(zadanie);
        }

        // GET: /Zadania/Edytuj/5
        public async Task<IActionResult> Edytuj(int id)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            ViewBag.Kategorie = new SelectList(
                await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync(),
                "Id", "Nazwa", zadanie.KategoriaId);

            ViewBag.Statusy = new SelectList(Enum.GetValues(typeof(StatusZadania)), zadanie.Status);

            return View(zadanie);
        }

        // POST: /Zadania/Edytuj/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edytuj(int id, Zadanie dane)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            // usuń walidację dla pól, których user nie wypełnia
            ModelState.Remove(nameof(Zadanie.UzytkownikId));
            ModelState.Remove(nameof(Zadanie.DataUtworzenia));
            ModelState.Remove(nameof(Zadanie.Uzytkownik));

            if (!ModelState.IsValid)
            {
                ViewBag.Kategorie = new SelectList(
                    await _db.Kategorie.OrderBy(k => k.Nazwa).ToListAsync(),
                    "Id", "Nazwa", dane.KategoriaId);

                ViewBag.Statusy = new SelectList(Enum.GetValues(typeof(StatusZadania)), dane.Status);
                return View(dane);
            }

            zadanie.Tytul = dane.Tytul;
            zadanie.Opis = dane.Opis;
            zadanie.Status = dane.Status;
            zadanie.TerminWykonania = dane.TerminWykonania;
            zadanie.KategoriaId = dane.KategoriaId;
            zadanie.CzyWykonane = dane.CzyWykonane;

            if (zadanie.CzyWykonane)
            {
                zadanie.Status = StatusZadania.Zakonczone;
                zadanie.DataWykonania ??= DateTime.UtcNow;
            }
            else
            {
                zadanie.DataWykonania = null;
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Moje));
        }

        // GET: /Zadania/Usun/5
        public async Task<IActionResult> Usun(int id)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .Include(z => z.Kategoria)
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            return View(zadanie);
        }

        // POST: /Zadania/Usun/5
        [HttpPost, ActionName("Usun")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UsunPotwierdz(int id)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            _db.Zadania.Remove(zadanie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Moje));
        }

        // ✅ ZMIANA STATUSU KAFELKAMI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZmienStatus(int id, StatusZadania status)
        {
            var uzytkownikId = _userManager.GetUserId(User)!;

            var zadanie = await _db.Zadania
                .FirstOrDefaultAsync(z => z.Id == id && z.UzytkownikId == uzytkownikId);

            if (zadanie == null) return NotFound();

            zadanie.Status = status;

            if (status == StatusZadania.Zakonczone)
            {
                zadanie.CzyWykonane = true;
                zadanie.DataWykonania ??= DateTime.UtcNow;
            }
            else
            {
                zadanie.CzyWykonane = false;
                zadanie.DataWykonania = null;
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Moje));
        }
    }
}
