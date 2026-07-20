namespace HW_MVC.Models;

public class Cari
{
    public int Id { get; set; }

    public string CariKodu { get; set; } = string.Empty;

    public string Unvan { get; set; } = string.Empty;

    public string? Telefon { get; set; }

    public string? Eposta { get; set; }

    public string? VergiNumarasi { get; set; }

    public string? Sehir { get; set; }

    public string? Ilce { get; set; }

    public string? Adres { get; set; }

    public string? Aciklama { get; set; }
}
