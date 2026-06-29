using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HW_MVC.Models
{
    public class CariFormViewModel
    {
        public string? Id { get; set; }

        [DisplayName("Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        public string NameSurname { get; set; } = "";

        [DisplayName("Telefon")]
        [Required(ErrorMessage = "Telefon zorunludur.")]
        public string Phone { get; set; } = "";

        [DisplayName("Şehir")]
        [Required(ErrorMessage = "Şehir zorunludur.")]
        public string City { get; set; } = "";

        [DisplayName("İlçe")]
        [Required(ErrorMessage = "İlçe zorunludur.")]
        public string District { get; set; } = "";

        [DisplayName("Adres")]
        [Required(ErrorMessage = "Adres zorunludur.")]
        public string Address { get; set; } = "";
    }
}
