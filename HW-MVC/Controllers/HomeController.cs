using HW_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace HW_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _jsonPath;

        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        public HomeController(IWebHostEnvironment env)
        {
            _jsonPath = Path.Combine(env.ContentRootPath, "Data", "cariler.json");
            Directory.CreateDirectory(Path.GetDirectoryName(_jsonPath)!);
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/CariForm  or  /Home/CariForm?id=...
        public IActionResult CariForm(string? id)
        {
            if (string.IsNullOrEmpty(id))
                return View(new CariFormViewModel());

            var list = ReadAll();
            var existing = list.FirstOrDefault(c => c.Id == id);
            if (existing == null)
                return NotFound();

            return View(existing);
        }

        [HttpPost]
        public IActionResult CariForm(CariFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var list = ReadAll();

            if (string.IsNullOrEmpty(model.Id))
            {
                model.Id = Guid.NewGuid().ToString();
                list.Add(model);
            }
            else
            {
                var idx = list.FindIndex(c => c.Id == model.Id);
                if (idx >= 0)
                    list[idx] = model;
                else
                    list.Add(model);
            }

            WriteAll(list);
            return RedirectToAction(nameof(CariListesi));
        }

        // GET: /Home/CariListesi
        public IActionResult CariListesi()
        {
            return View(ReadAll());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private List<CariFormViewModel> ReadAll()
        {
            if (!System.IO.File.Exists(_jsonPath))
                return new List<CariFormViewModel>();

            var json = System.IO.File.ReadAllText(_jsonPath);
            return JsonSerializer.Deserialize<List<CariFormViewModel>>(json, _jsonOptions)
                   ?? new List<CariFormViewModel>();
        }

        private void WriteAll(List<CariFormViewModel> list)
        {
            var json = JsonSerializer.Serialize(list, _jsonOptions);
            System.IO.File.WriteAllText(_jsonPath, json);
        }
    }
}
