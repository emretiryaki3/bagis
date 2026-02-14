using System.ComponentModel.DataAnnotations;

namespace BagisYurdu.Models;

/// <summary>
/// Bağış formu için view model - Öğrenci yurdu sosyal sorumluluk projesi
/// </summary>
public class BagisViewModel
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
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
    [StringLength(20)]
    public string? Telefon { get; set; }

    [Display(Name = "Bağış Türü")]
    [Required(ErrorMessage = "Bağış türü seçiniz")]
    public BagisTuru? BagisTuru { get; set; }

    [Display(Name = "Miktar (TL)")]
    [Range(1, 1000000, ErrorMessage = "En az 1 TL bağış yapabilirsiniz")]
    public decimal? Tutar { get; set; }

    [Display(Name = "Açıklama / Not")]
    [StringLength(500)]
    public string? Aciklama { get; set; }

    [Display(Name = "KVKK ve iletişim iznini kabul ediyorum")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için kabul etmelisiniz")]
    public bool KvkkKabul { get; set; }
}

public enum BagisTuru
{
    [Display(Name = "Nakit bağış")]
    Nakit,
    [Display(Name = "Kitap / Kırtasiye")]
    KitapKirtasiye,
    [Display(Name = "Gıda yardımı")]
    Gida,
    [Display(Name = "Giysi / Eşya")]
    GiysiEsya,
    [Display(Name = "Diğer")]
    Diger
}
