using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Models
{
    // once kalemler icin kucuk bir DTO yapiyoruz (faturanin satirlari)
    public class InvoiceItemDto
    {
        [Required(ErrorMessage = "Servis adi lazim")]
        public string? Service { get; set; } = "";

        [Range(0.1, 999999, ErrorMessage = "Fiyat hatali")]
        public decimal UnitPrice { get; set; }

        [Range(1, 999, ErrorMessage = "Miktar girmelisin")]
        public int Quantity { get; set; }
    }

    public class InvoiceDto
    {
        [Required]
        public string? Number { get; set; } = "";
        [Required]
        public string? Status { get; set; } = "";
        public DateOnly? IssueDate { get; set; }
        public DateOnly? DueDate { get; set; }

        [Required(ErrorMessage = "Musteri adi bos kalamaz")]
        public string? ClientName { get; set; } = "";
        [Required, EmailAddress]
        public string? Email { get; set; } = "";
        [Phone]
        public string Phone { get; set; } = "";
        public string? Address { get; set; } = "";

        // artik tek urun degil, urunler listesi yollayacagiz
        public List<InvoiceItemDto> Items { get; set; } = new();
    }
}