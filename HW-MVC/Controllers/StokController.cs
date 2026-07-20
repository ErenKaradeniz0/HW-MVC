using HW_MVC.Data;
using HW_MVC.Models;
using HW_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HW_MVC.Controllers;

public class StokController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var stoklar = await context.Stoklar
            .AsNoTracking()
            .OrderBy(stok => stok.StokKodu)
            .Select(stok => new StokViewModel
            {
                Id = stok.Id,
                StokKodu = stok.StokKodu,
                StokAdi = stok.StokAdi,
                Birim = stok.Birim,
                SatisFiyati = stok.SatisFiyati,
                StokMiktari = stok.StokMiktari
            })
            .ToListAsync();

        return View(stoklar);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new StokViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StokViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var stok = new Stok
        {
            StokKodu = model.StokKodu,
            StokAdi = model.StokAdi,
            Birim = model.Birim,
            Barkod = model.Barkod,
            SatisFiyati = model.SatisFiyati,
            StokMiktari = model.StokMiktari,
            KdvOrani = model.KdvOrani,
            Aciklama = model.Aciklama
        };

        context.Stoklar.Add(stok);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await context.Stoklar
            .AsNoTracking()
            .Where(stok => stok.Id == id)
            .Select(stok => new StokViewModel
            {
                Id = stok.Id,
                StokKodu = stok.StokKodu,
                StokAdi = stok.StokAdi,
                Birim = stok.Birim,
                Barkod = stok.Barkod,
                SatisFiyati = stok.SatisFiyati,
                StokMiktari = stok.StokMiktari,
                KdvOrani = stok.KdvOrani,
                Aciklama = stok.Aciklama
            })
            .FirstOrDefaultAsync();

        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StokViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var stok = await context.Stoklar.FindAsync(id);
        if (stok is null)
        {
            return NotFound();
        }

        stok.StokKodu = model.StokKodu;
        stok.StokAdi = model.StokAdi;
        stok.Birim = model.Birim;
        stok.Barkod = model.Barkod;
        stok.SatisFiyati = model.SatisFiyati;
        stok.StokMiktari = model.StokMiktari;
        stok.KdvOrani = model.KdvOrani;
        stok.Aciklama = model.Aciklama;

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
