
using API_Paises2.Infraestructure;
using API_Paises2.Models;
using API_Paises2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_Paises2.Controllers;

public class CountryController : Controller
    {
        private readonly DbAppContext _context;
        private readonly CountryApiService _apiService;

        public CountryController(DbAppContext context, CountryApiService apiService)
        {
            _context = context;
            _apiService = apiService;
        }

        // GET: /Country/
        public async Task<IActionResult> Index()
        {
            var countries = await _context.Countries.ToListAsync();
            return View(countries);
        }

        // GET: /Country/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var country = await _context.Countries.FirstOrDefaultAsync(m => m.Id == id);
            if (country == null) return NotFound();

            return View(country);
        }

        // GET: /Country/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Country/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Capital,Population,Flag")] Country country)
        {
            if (ModelState.IsValid)
            {
                _context.Add(country);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        // GET: /Country/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var country = await _context.Countries.FindAsync(id);
            if (country == null) return NotFound();

            return View(country);
        }

        // POST: /Country/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Capital,Population,Flag")] Country country)
        {
            if (id != country.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(country);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Countries.Any(e => e.Id == country.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        // GET: /Country/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var country = await _context.Countries.FirstOrDefaultAsync(m => m.Id == id);
            if (country == null) return NotFound();

            return View(country);
        }

        // POST: /Country/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country != null)
            {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Country/FetchFromApi
        public IActionResult FetchFromApi()
        {
            return View();
        }

        // POST: /Country/FetchFromApi
        [HttpPost]
        public async Task<IActionResult> FetchFromApi(string countryNames)
        {
            if (string.IsNullOrWhiteSpace(countryNames))
            {
                ViewBag.Error = "Por favor ingresa al menos un país.";
                return View();
            }

            var names = countryNames.Split(',').Select(c => c.Trim()).ToArray();
            var apiCountries = await _apiService.GetCountriesAsync(names);

            foreach (var c in apiCountries)
            {
                if (!_context.Countries.Any(x => x.Name == c.Name))
                {
                    _context.Countries.Add(c);
                }
            }

            await _context.SaveChangesAsync();

            ViewBag.Message = "Países agregados correctamente desde la API.";
            return RedirectToAction(nameof(Index));
        }
    }