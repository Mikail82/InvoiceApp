using Microsoft.EntityFrameworkCore;
using InvoiceApp.Models;

namespace InvoiceApp.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Invoice> Invoices { get; set; } = null!;

        // yeni urun tablosunu db'ye ekledim yoksa patlar bulamaz
        public DbSet<InvoiceItem> InvoiceItems { get; set; } = null!;
    }
}
