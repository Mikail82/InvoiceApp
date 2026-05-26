using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Pages.Invoices
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext context;
        public List<Invoice> invoiceList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 10;

        public int TotalPages { get; set; }

        public IndexModel(ApplicationDbContext context)
        {
            this.context = context;
        }

        public void OnGet()
        {
            // Güvenlik kontrolü: Eğer URL'den parametre gelmezse veya 0 gelirse varsayılan değerleri ata
            if (CurrentPage < 1) CurrentPage = 1;
            if (PageSize < 1) PageSize = 10;

            var query = context.Invoices.Include(i => i.Items).OrderByDescending(i => i.IssueDate);

            int count = query.Count();
            TotalPages = (int)Math.Ceiling(count / (double)PageSize);

            if (CurrentPage > TotalPages && TotalPages > 0)
            {
                CurrentPage = TotalPages;
            }

            invoiceList = query.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
        }
    }
}