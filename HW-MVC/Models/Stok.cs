namespace HW_MVC.Models;

public class Stok
{
    public int Id { get; set; }

    public string StokKodu { get; set; } = string.Empty;

    public string StokAdi { get; set; } = string.Empty;

    public string Birim { get; set; } = string.Empty;

    public string? Barkod { get; set; }

    public decimal? SatisFiyati { get; set; }

    public decimal? StokMiktari { get; set; }

    public int? KdvOrani { get; set; }

    public string? Aciklama { get; set; }
}
