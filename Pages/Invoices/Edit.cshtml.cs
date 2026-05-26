using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Pages.Invoices
{
    public enum PageMode { Details, Edit, Delete }

    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public InvoiceDto InvoiceDto { get; set; } = new();

        public Invoice? Invoice { get; set; }

        [BindProperty]
        public PageMode Mode { get; set; }

        public bool IsReadOnly => Mode != PageMode.Edit;
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id, string actionType)
        {
            Mode = actionType?.ToLower() switch
            {
                "details" => PageMode.Details,
                "delete" => PageMode.Delete,
                _ => PageMode.Edit
            };

            // faturayi kalemleriyle beraber cekiyoruz
            Invoice = await _context.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id);
            if (Invoice == null) return RedirectToPage("/Invoices/Index");

            InvoiceDto = new InvoiceDto
            {
                Number = Invoice.Number,
                Status = Invoice.Status,
                IssueDate = Invoice.IssueDate,
                DueDate = Invoice.DueDate,
                ClientName = Invoice.ClientName,
                Email = Invoice.Email,
                Phone = Invoice.Phone,
                Address = Invoice.Address,

                // db'deki itemleri dto listesine ceviriyoruz
                Items = Invoice.Items.Select(x => new InvoiceItemDto
                {
                    Service = x.Service,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                }).ToList()
            };

            return Page();
        }

        public async Task<IActionResult> OnPostEditAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                Mode = PageMode.Edit;
                Invoice = await _context.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id);
                return Page();
            }

            var invoiceToUpdate = await _context.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id);
            if (invoiceToUpdate == null) return RedirectToPage("/Invoices/Index");

            invoiceToUpdate.Number = InvoiceDto.Number;
            invoiceToUpdate.Status = InvoiceDto.Status;
            invoiceToUpdate.IssueDate = InvoiceDto.IssueDate;
            invoiceToUpdate.DueDate = InvoiceDto.DueDate;
            invoiceToUpdate.ClientName = InvoiceDto.ClientName;
            invoiceToUpdate.Email = InvoiceDto.Email;
            invoiceToUpdate.Phone = InvoiceDto.Phone;
            invoiceToUpdate.Address = InvoiceDto.Address;

            _context.InvoiceItems.RemoveRange(invoiceToUpdate.Items);

            invoiceToUpdate.Items = InvoiceDto.Items.Select(item => new InvoiceItem
            {
                Service = item.Service,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList();

            await _context.SaveChangesAsync();

            SuccessMessage = "Invoice successfully updated.";
            Mode = PageMode.Edit;
            Invoice = invoiceToUpdate;

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var invoiceToDelete = await _context.Invoices.FindAsync(id);
            if (invoiceToDelete != null)
            {
                _context.Invoices.Remove(invoiceToDelete);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("/Invoices/Index");
        }
    }
}