namespace ECMST.Domain
{
    public class InvoiceLine
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        public int InvoiceLineItemId { get; set; }
        public InvoiceLineItem InvoiceLineItem { get; set; }
        
        public decimal PriceExclVat => InvoiceLineItem.GetPriceExclVat();
        public decimal PriceInclVat => PriceExclVat * (1 + InvoiceLineItem.InvoiceItem.VATRate.Rate / 100M);
    }
}
