namespace ECMST.Domain
{
    public class InvoiceLineItem
    {
        public int Id { get; set; }
        public int InvoiceLineId { get; set; }
        public InvoiceLine InvoiceLine { get; set; }
        public int InvoiceItemId { get; set; }
        public InvoiceItem InvoiceItem { get; set; }
        public decimal UnitPrice { get; set; }

        // Parameterless constructor for EF Core
        private InvoiceLineItem() { }

        public InvoiceLineItem(InvoiceLine invoiceLine, InvoiceItem invoiceItem, decimal unitPrice)
        {
            InvoiceLine = invoiceLine;
            InvoiceItem = invoiceItem;
            UnitPrice = unitPrice;
        }

        public decimal GetPriceExclVat()
        {
            int days = (InvoiceLine.Invoice.PeriodEnd - InvoiceLine.Invoice.PeriodStart).Days + 1;
            
            return InvoiceItem.CalculationType switch
            {
                CalculationType.Fixed => UnitPrice / 365 * days,
                CalculationType.EnergyConsumption => UnitPrice * InvoiceLine.Invoice.EnergyConsumptionInKwh,
                CalculationType.EnergyInjection => UnitPrice * InvoiceLine.Invoice.EnergyInjectionInKwh,
                CalculationType.Peak => UnitPrice * InvoiceLine.Invoice.PeakInKw * days,
                CalculationType.Discount => UnitPrice,
                _ => throw new InvalidOperationException("Unsupported calculation type")
            };
        }
    }
}
