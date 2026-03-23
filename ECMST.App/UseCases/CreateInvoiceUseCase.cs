using ECMST.Database;
using ECMST.Domain;

namespace ECMST.App.UseCases
{
    public class CreateInvoiceUseCase
    {

        private readonly ECMSTDbContext _dbContext;

        public CreateInvoiceUseCase(ECMSTDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Invoice CreateInvoice(string invoiceNumber, DateTime invoiceDate, DateTime periodStart, DateTime periodEnd, decimal energyConsumptionInKwh, decimal peakInKw, decimal energyInjectionInKwh = 0)
        {
            Invoice invoice = new(invoiceNumber, invoiceDate, periodStart, periodEnd, energyConsumptionInKwh, peakInKw, energyInjectionInKwh);

            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Comfy vergoeding voor geïnjecteerde energie")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Comfy")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Vaste vergoeding Comfy")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Kosten groene stroom")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Kosten WKK")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Luminus Korting")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "E215 Openbare dienstverplichting piekuren")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "E280 Tarief databeheer")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "E290 Capaciteitsterm")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "E291 Verbruik (kWh tarief)")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "E801 toeslagen")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Bijdrage op de energie")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Bijzondere accijns")));
            invoice.InvoiceLines.Add(CreateNewInvoiceLine(invoice, _dbContext.InvoiceItems.Single(x => x.Description == "Bijdrage Energiefonds")));

            _dbContext.Invoices.Add(invoice);
            _dbContext.SaveChanges();
            return invoice;
        }

        private InvoiceLine CreateNewInvoiceLine(Invoice invoice, InvoiceItem invoiceItem)
        {
            InvoiceLine invoiceLine = new(invoice, invoiceItem);
            return invoiceLine;
        }
    }
}
