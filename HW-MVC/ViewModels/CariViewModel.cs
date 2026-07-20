using System.ComponentModel.DataAnnotations;

namespace HW_MVC.ViewModels;

public class CariViewModel
{
    public int Id { get; set; }

    [Display(Name = "Cari Kodu")]
    [Required(ErrorMessage = "Cari kodu zorunludur.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Cari kodu 2-20 karakter arasında olmalıdır.")]
    public string CariKodu { get; set; } = string.Empty;

    [Display(Name = "Ad / Ünvan")]
    [Required(ErrorMessage = "Ad / ünvan zorunludur.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Ad / ünvan 2-120 karakter arasında olmalıdır.")]
    public string Unvan { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    public string? Telefon { get; set; }

    [Display(Name = "E-posta")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    public string? Eposta { get; set; }

    [Display(Name = "Vergi / T.C. Kimlik No")]
    [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Vergi / T.C. kimlik numarası 10 veya 11 rakam olmalıdır.")]
    public string? VergiNumarasi { get; set; }

    [Display(Name = "Şehir")]
    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
    public string? Sehir { get; set; }

    [Display(Name = "İlçe")]
    [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir.")]
    public string? Ilce { get; set; }

    [Display(Name = "Adres")]
    [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
    public string? Adres { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }
}
