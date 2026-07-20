using HW_MVC.Data;
using HW_MVC.Models;
using HW_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HW_MVC.Controllers;

public class CariController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cariler = await context.Cariler
            .AsNoTracking()
            .OrderBy(cari => cari.CariKodu)
            .Select(cari => new CariViewModel
            {
                Id = cari.Id,
                CariKodu = cari.CariKodu,
                Unvan = cari.Unvan,
                Telefon = cari.Telefon,
                Eposta = cari.Eposta,
                Sehir = cari.Sehir,
                Ilce = cari.Ilce
            })
            .ToListAsync();

        return View(cariler);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CariViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CariViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cari = new Cari
        {
            CariKodu = model.CariKodu,
            Unvan = model.Unvan,
            Telefon = model.Telefon,
            Eposta = model.Eposta,
            VergiNumarasi = model.VergiNumarasi,
            Sehir = model.Sehir,
            Ilce = model.Ilce,
            Adres = model.Adres,
            Aciklama = model.Aciklama
        };

        context.Cariler.Add(cari);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await context.Cariler
            .AsNoTracking()
            .Where(cari => cari.Id == id)
            .Select(cari => new CariViewModel
            {
                Id = cari.Id,
                CariKodu = cari.CariKodu,
                Unvan = cari.Unvan,
                Telefon = cari.Telefon,
                Eposta = cari.Eposta,
                VergiNumarasi = cari.VergiNumarasi,
                Sehir = cari.Sehir,
                Ilce = cari.Ilce,
                Adres = cari.Adres,
                Aciklama = cari.Aciklama
            })
            .FirstOrDefaultAsync();

        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CariViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cari = await context.Cariler.FindAsync(id);
        if (cari is null)
        {
            return NotFound();
        }

        cari.CariKodu = model.CariKodu;
        cari.Unvan = model.Unvan;
        cari.Telefon = model.Telefon;
        cari.Eposta = model.Eposta;
        cari.VergiNumarasi = model.VergiNumarasi;
        cari.Sehir = model.Sehir;
        cari.Ilce = model.Ilce;
        cari.Adres = model.Adres;
        cari.Aciklama = model.Aciklama;

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
