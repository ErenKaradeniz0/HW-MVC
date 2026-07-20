using System.ComponentModel.DataAnnotations;

namespace HW_MVC.ViewModels;

public class StokViewModel
{
    public int Id { get; set; }

    [Display(Name = "Stok Kodu")]
    [Required(ErrorMessage = "Stok kodu zorunludur.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Stok kodu 2-30 karakter arasında olmalıdır.")]
    public string StokKodu { get; set; } = string.Empty;

    [Display(Name = "Stok Adı")]
    [Required(ErrorMessage = "Stok adı zorunludur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Stok adı 2-150 karakter arasında olmalıdır.")]
    public string StokAdi { get; set; } = string.Empty;

    [Display(Name = "Birim")]
    [Required(ErrorMessage = "Birim seçimi zorunludur.")]
    [StringLength(20)]
    public string Birim { get; set; } = string.Empty;

    [Display(Name = "Barkod")]
    [StringLength(50, ErrorMessage = "Barkod en fazla 50 karakter olabilir.")]
    public string? Barkod { get; set; }

    [Display(Name = "Satış Fiyatı")]
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Satış fiyatı 0 veya daha büyük olmalıdır.")]
    public decimal? SatisFiyati { get; set; }

    [Display(Name = "Stok Miktarı")]
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Stok miktarı 0 veya daha büyük olmalıdır.")]
    public decimal? StokMiktari { get; set; }

    [Display(Name = "KDV Oranı (%)")]
    [Range(0, 100, ErrorMessage = "KDV oranı 0-100 arasında olmalıdır.")]
    public int? KdvOrani { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }
}
