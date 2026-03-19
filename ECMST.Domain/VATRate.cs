namespace ECMST.Domain
{
    public class VATRate
    {
        public int Id { get; set; }
        /// <summary>
        /// Number between 0 and 100 representing the percentage of VAT to apply. For example, a value of 20 means a 20% VAT rate.
        /// </summary>
        public int Rate { get; set; }

        // Parameterless constructor for EF Core
        private VATRate() { }

        public VATRate(int rate)
        {
            Rate = rate;
        }
    }
}
