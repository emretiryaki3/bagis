using System.ComponentModel.DataAnnotations;

namespace BagisYurdu.Models;

/// <summary>
/// Gönüllü kayıt formu - Öğrenci yurdu sosyal sorumluluk projesi
/// </summary>
public class GonulluViewModel
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad Soyad gereklidir")]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon gereklidir")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    [StringLength(20)]
    public string Telefon { get; set; } = string.Empty;

    [Display(Name = "Katılmak istediğiniz alan")]
    public GonulluAlani GonulluAlani { get; set; }

    [Display(Name = "Haftalık ayırabileceğiniz saat (yaklaşık)")]
    [Range(1, 40, ErrorMessage = "1-40 saat arası giriniz")]
    public int HaftalikSaat { get; set; } = 4;

    [Display(Name = "Mesajınız / Öneriniz")]
    [StringLength(500)]
    public string? Mesaj { get; set; }

    [Display(Name = "KVKK ve gönüllülük koşullarını kabul ediyorum")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için kabul etmelisiniz")]
    public bool KvkkKabul { get; set; }
}

public enum GonulluAlani
{
    [Display(Name = "Eğitim / Ders desteği")]
    Egitim,
    [Display(Name = "Etkinlik organizasyonu")]
    Etkinlik,
    [Display(Name = "Maddi yardım koordinasyonu")]
    Koordinasyon,
    [Display(Name = "Teknik / IT desteği")]
    Teknik,
    [Display(Name = "Diğer")]
    Diger
}
