namespace ECMST.Domain
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int VATRateId { get; set; }
        public VATRate VATRate { get; set; }
        public CalculationType CalculationType { get; set; }

        // Parameterless constructor for EF Core
        private InvoiceItem() { }

        public InvoiceItem(string description, VATRate vatRate, CalculationType calculationType)
        {
            Description = description;
            VATRate = vatRate;
            CalculationType = calculationType;
        }
    }
}
