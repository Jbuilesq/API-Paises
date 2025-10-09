using API_Paises2.Infraestructure;
using API_Paises2.Models;
using API_Paises2.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Paises2.Controllers
{
    public class CountryController : Controller
    {
        private readonly CountryApiService _apiService;
        private readonly DbAppContext _context;

        public CountryController(CountryApiService apiService, DbAppContext context)
        {
            _apiService = apiService;
            _context = context;
        }

        // GET: /Country
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Trae los países guardados en la BD
            var countries = await Task.FromResult(_context.Countries.ToList());
            return View(countries);
        }

        // POST: /Country
        [HttpPost]
        public async Task<IActionResult> Index(string countryNames)
        {
            if (string.IsNullOrWhiteSpace(countryNames))
            {
                ModelState.AddModelError("", "Debe ingresar al menos un país.");
                var existing = _context.Countries.ToList();
                return View(existing);
            }

            try
            {
                // Divide los nombres por coma
                var names = countryNames.Split(',').Select(n => n.Trim()).ToArray();

                // Llama a tu servicio para obtener los países desde la API externa
                var apiCountries = await _apiService.GetCountriesAsync(names);

                foreach (var country in apiCountries)
                {
                    // ✅ NUEVO: Copiar la bandera desde el objeto FlagInfo antes de guardar
                    // Esto asegura que el campo Flag (que sí se guarda en la BD)
                    // tenga la URL de la bandera (Medium, Large o Small)
                    if (country.FlagInfo != null)
                    {
                        country.Flag = country.FlagInfo.Medium ??
                                       country.FlagInfo.Large ??
                                       country.FlagInfo.Small;
                    }

                    // Evita duplicados
                    var exists = _context.Countries.Any(c => c.Name == country.Name);
                    if (!exists)
                    {
                        _context.Countries.Add(country);
                    }
                }

                await _context.SaveChangesAsync();

                var updatedList = _context.Countries.ToList();
                return View(updatedList);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Ocurrió un error al obtener los países: {ex.Message}";
                var current = _context.Countries.ToList();
                return View(current);
            }
        }

        // GET: /Country/Details/{name}
        public async Task<IActionResult> Details(string name)
        {
            if (string.IsNullOrEmpty(name))
                return RedirectToAction(nameof(Index));

            var country = await Task.FromResult(
                _context.Countries.FirstOrDefault(c => c.Name == name)
            );

            if (country == null)
                return NotFound();

            return View(country);
        }
        
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Console.WriteLine("Eliminando pais");
            var country = await _context.Countries.FindAsync(id);

            if (country != null)
            {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync(); // (DELETE)
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
