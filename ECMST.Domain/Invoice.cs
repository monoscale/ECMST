namespace ECMST.Domain
{
    public class Invoice(string invoiceNumber, DateTime invoiceDate, DateTime periodStart, DateTime periodEnd, decimal energyConsumptionInKwh, decimal peakInKw, decimal energyInjectionInKwh = 0)
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = invoiceNumber;
        public DateTime InvoiceDate { get; set; } = invoiceDate;
        public DateTime PeriodStart { get; set; } = periodStart;
        public DateTime PeriodEnd { get; set; } = periodEnd;
        public decimal EnergyConsumptionInKwh { get; set; } = energyConsumptionInKwh;
        public decimal EnergyInjectionInKwh { get; set; } = energyInjectionInKwh;
        public decimal PeakInKw { get; set; } = peakInKw;
        public List<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();

        public decimal PriceExclVat => InvoiceLines.Sum(x => x.PriceExclVat);
        public decimal PriceInclVat => InvoiceLines.Sum(x => x.PriceInclVat);
    }
}
