namespace ECMST.Domain
{
    public class InvoiceLine
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        public int InvoiceItemId { get; set; }
        public InvoiceItem InvoiceItem { get; set; }
        public decimal? UnitPrice { get; set; }

        // FOR EF
        private InvoiceLine() { }

        public InvoiceLine(Invoice invoice, InvoiceItem invoiceItem) : this(invoice, invoiceItem, null) { }
        public InvoiceLine(Invoice invoice, InvoiceItem invoiceItem, decimal? unitPrice)
        {
            Invoice = invoice;
            InvoiceItem = invoiceItem;
            UnitPrice = unitPrice;
        }

        public decimal? GetQuantity()
        {
            int days = (Invoice.PeriodEnd - Invoice.PeriodStart).Days + 1;
            return InvoiceItem.CalculationType switch
            {
                CalculationType.Fixed => days,
                CalculationType.EnergyConsumption => Invoice.EnergyConsumptionInKwh,
                CalculationType.EnergyInjection => Invoice.EnergyInjectionInKwh,
                CalculationType.Peak => Invoice.PeakInKw,
                CalculationType.Discount => null,
                _ => throw new InvalidOperationException("Unsupported calculation type")
            };
        }

        public decimal GetPriceExclVat()
        {
            if (!UnitPrice.HasValue)
            {
                return 0;
            }

            decimal unitPrice = UnitPrice.Value;
            int days = (Invoice.PeriodEnd - Invoice.PeriodStart).Days + 1;

            return InvoiceItem.CalculationType switch
            {
                CalculationType.Fixed => unitPrice / 365 * days,
                CalculationType.EnergyConsumption => unitPrice * Invoice.EnergyConsumptionInKwh,
                CalculationType.EnergyInjection => unitPrice * Invoice.EnergyInjectionInKwh,
                CalculationType.Peak => unitPrice * Invoice.PeakInKw * days,
                CalculationType.Discount => unitPrice,
                _ => throw new InvalidOperationException("Unsupported calculation type")
            };
        }
        public decimal GetPriceInclVat()
        {
            return GetPriceExclVat() * (1 + InvoiceItem.VATRate.Rate / 100M);
        }
    }
}
