using Microsoft.EntityFrameworkCore;
using ECMST.Domain;

namespace ECMST.Database
{
    public class ECMSTDbContext : DbContext
    {
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLine> InvoiceLines { get; set; }
        public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<VATRate> VATRates { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (!Directory.Exists("Database"))
                {
                    Directory.CreateDirectory("Database");
                }
                optionsBuilder.UseSqlite("Data Source=Database\\ECMST.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Invoice configuration
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.InvoiceNumber).IsRequired();
                entity.HasMany(e => e.InvoiceLines)
                    .WithOne(e => e.Invoice)
                    .HasForeignKey(e => e.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Ignore calculated properties
                entity.Ignore(e => e.PriceExclVat);
                entity.Ignore(e => e.PriceInclVat);
            });

            // InvoiceLine configuration
            modelBuilder.Entity<InvoiceLine>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.InvoiceLineItem)
                    .WithOne(e => e.InvoiceLine)
                    .HasForeignKey<InvoiceLineItem>(e => e.InvoiceLineId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Ignore calculated properties
                entity.Ignore(e => e.PriceExclVat);
                entity.Ignore(e => e.PriceInclVat);
            });

            // InvoiceLineItem configuration
            modelBuilder.Entity<InvoiceLineItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.InvoiceItem)
                    .WithMany()
                    .HasForeignKey(e => e.InvoiceItemId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // InvoiceItem configuration
            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired();
                entity.HasOne(e => e.VATRate)
                    .WithMany()
                    .HasForeignKey(e => e.VATRateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // VATRate configuration
            modelBuilder.Entity<VATRate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rate).IsRequired();
            });
        }
    }
}
