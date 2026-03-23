using ECMST.Domain;
using Microsoft.EntityFrameworkCore;

namespace ECMST.Database
{
    public class ECMSTDbContext : DbContext
    {
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLine> InvoiceLines { get; set; }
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
                optionsBuilder.UseSeeding((context, _) =>
                {
                    if (!context.Set<VATRate>().Any())
                    {
                        VATRate vat0 = new(0);
                        VATRate vat6 = new(6);

                        context.Set<VATRate>().AddRange([
                            vat0,
                            vat6
                        ]);

                        context.SaveChanges();
                    }

                    if (!context.Set<InvoiceItem>().Any())
                    {
                        VATRate vat0 = context.Set<VATRate>().Single(x => x.Rate == 0);
                        VATRate vat6 = context.Set<VATRate>().Single(x => x.Rate == 6);

                        InvoiceItem injectie = new("Comfy vergoeding voor geïnjecteerde energie", vat0, CalculationType.EnergyInjection);
                        InvoiceItem comfy = new("Comfy", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem vasteVergoedingComfy = new("Vaste vergoeding Comfy", vat6, CalculationType.Fixed);
                        InvoiceItem kostenGroeneStroom = new("Kosten groene stroom", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem kostenWKK = new("Kosten WKK", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem korting = new("Luminus Korting", vat6, CalculationType.Discount);

                        InvoiceItem openbareDienstverplichtingPiekuren = new("E215 Openbare dienstverplichting piekuren", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem tariefDatabeheer = new("E280 Tarief databeheer", vat6, CalculationType.Fixed);
                        InvoiceItem capaciteitsterm = new("E290 Capaciteitsterm", vat6, CalculationType.Peak);
                        InvoiceItem verbruik = new("E291 Verbruik (kWh tarief)", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem toeslagen = new("E801 toeslagen", vat6, CalculationType.EnergyConsumption);

                        InvoiceItem bijdrageEnergie = new("Bijdrage op de energie", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem bijzondereAccijns = new("Bijzondere accijns", vat6, CalculationType.EnergyConsumption);
                        InvoiceItem bijdrageEnergiefonds = new("Bijdrage Energiefonds", vat0, CalculationType.Fixed);

                        context.Set<InvoiceItem>().AddRange([
                            injectie,
                            comfy,
                            vasteVergoedingComfy,
                            kostenGroeneStroom,
                            kostenWKK,
                            korting,
                            openbareDienstverplichtingPiekuren,
                            tariefDatabeheer,
                            capaciteitsterm,
                            verbruik,
                            toeslagen,
                            bijdrageEnergie,
                            bijzondereAccijns,
                            bijdrageEnergiefonds
                        ]);

                        context.SaveChanges();
                    }
                });
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<InvoiceLine>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired();
                entity.HasOne(e => e.VATRate)
                    .WithMany()
                    .HasForeignKey(e => e.VATRateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<VATRate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rate).IsRequired();
            });
        }
    }
}
