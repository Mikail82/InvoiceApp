using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace InvoiceApp.Pages.Invoices
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InvoiceDto InvoiceDto { get; set; } = new();

        public void OnGet()
        {
            // form ilk acildiginda ekranda 1 tane bos satir olsun (bos durmasin)
            InvoiceDto.Items.Add(new InvoiceItemDto());
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            Invoice invoice = new()
            {
                Number = InvoiceDto.Number,
                Status = InvoiceDto.Status,
                IssueDate = InvoiceDto.IssueDate,
                DueDate = InvoiceDto.DueDate,
                ClientName = InvoiceDto.ClientName,
                Email = InvoiceDto.Email,
                Phone = InvoiceDto.Phone,
                Address = InvoiceDto.Address,

                // asil bomba burasi, dto'daki listeyi db'nin istedigi asil listeye ceviriyoruz (linq ile tek satirda hallettik)
                Items = InvoiceDto.Items.Select(item => new InvoiceItem
                {
                    Service = item.Service,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return RedirectToPage("/Invoices/Index");
        }
    }
}