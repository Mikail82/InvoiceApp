namespace InvoiceApp.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; } // bu urunun hangi faturaya ait oldugunu tutcaz

        public string? Service { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        // ef core baglantiyi anlasin diye asil faturaya objesini de verdim
        public Invoice? Invoice { get; set; }
    }
}