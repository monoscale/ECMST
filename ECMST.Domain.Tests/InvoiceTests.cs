namespace ECMST.Domain.Tests
{
    public class Tests
    {

        static readonly VATRate vat0 = new(rate: 0);
        static readonly VATRate vat6 = new(rate: 6);

        static readonly InvoiceItem injectie = new("Comfy vergoeding voor geïnjecteerde energie", vat0, CalculationType.EnergyInjection);
        static readonly InvoiceItem comfy = new("Comfy", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem vasteVergoedingComfy = new("Vaste vergoeding Comfy", vat6, CalculationType.Fixed);
        static readonly InvoiceItem kostenGroeneStroom = new("Kosten groene stroom", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem kostenWKK = new("Kosten WKK", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem korting = new("Luminus Korting", vat6, CalculationType.Discount);

        static readonly InvoiceItem openbareDienstverplichtingPiekuren = new("E215 Openbare dienstverplichting piekuren", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem tariefDatabeheer = new("E280 Tarief databeheer", vat6, CalculationType.Fixed);
        static readonly InvoiceItem capaciteitsterm = new("E290 Capaciteitsterm", vat6, CalculationType.Peak);
        static readonly InvoiceItem verbruik = new("E291 Verbruik (kWh tarief)", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem toeslagen = new("E801 toeslagen", vat6, CalculationType.EnergyConsumption);

        static readonly InvoiceItem bijdrageEnergie = new("Bijdrage op de energie", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem bijzondereAccijns = new("Bijzondere accijns", vat6, CalculationType.EnergyConsumption);
        static readonly InvoiceItem bijdrageEnergiefonds = new("Bijdrage op de energie", vat0, CalculationType.Fixed);

        Invoice baseInvoice;

        [SetUp]
        public void Setup()
        {
            baseInvoice = new Invoice("7074422122", new DateTime(2026, 3, 16), new DateTime(2026, 02, 01), new DateTime(2026, 02, 28), 229.62M, 2.592M);
        }

        [Test]
        public void TestPriceExclAndInclForInvoice()
        {

            InvoiceLineItem item1 = new(new InvoiceLine() { Invoice = baseInvoice }, comfy, 0.1695660M);
            InvoiceLineItem item2 = new(new InvoiceLine() { Invoice = baseInvoice }, vasteVergoedingComfy, 61.32M);
            InvoiceLineItem item3 = new(new InvoiceLine() { Invoice = baseInvoice }, capaciteitsterm, 0.1485340M);

            baseInvoice.InvoiceLines.Add(item1.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item2.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item3.InvoiceLine);

            Assert.Multiple(() =>
            {
                Assert.That(baseInvoice.PriceExclVat, Is.EqualTo(54.42M).Within(0.01M));
                Assert.That(baseInvoice.PriceInclVat, Is.EqualTo(57.69M).Within(0.01M));
            });
        }

        [Test]
        public void TestPriceExclAndInclForInjection()
        {
            baseInvoice.EnergyInjectionInKwh = 0.31M;
            InvoiceLineItem item1 = new(new InvoiceLine() { Invoice = baseInvoice }, injectie, -0.0322581M);

            baseInvoice.InvoiceLines.Add(item1.InvoiceLine);
            Assert.Multiple(() =>
            {
                Assert.That(baseInvoice.PriceExclVat, Is.EqualTo(-0.01).Within(0.0001M));
                Assert.That(baseInvoice.PriceInclVat, Is.EqualTo(-0.01).Within(0.0001M));
            });
        }

        [Test]
        public void TestPriceExclAndInclFullInvoice()
        {
            baseInvoice.PeriodStart = new DateTime(2026, 01, 01);
            baseInvoice.PeriodEnd = new DateTime(2026, 01, 31);
            baseInvoice.PeakInKw = 2.623M;
            baseInvoice.EnergyConsumptionInKwh = 431.35M;
            baseInvoice.EnergyInjectionInKwh = 0.31M;

            InvoiceLineItem item1 = new(new InvoiceLine() { Invoice = baseInvoice }, injectie, -0.0322581M);
            InvoiceLineItem item2 = new(new InvoiceLine() { Invoice = baseInvoice }, comfy, 0.1695660M);
            InvoiceLineItem item3 = new(new InvoiceLine() { Invoice = baseInvoice }, vasteVergoedingComfy, 61.32M);
            InvoiceLineItem item4 = new(new InvoiceLine() { Invoice = baseInvoice }, kostenGroeneStroom, 0.0110302M);
            InvoiceLineItem item5 = new(new InvoiceLine() { Invoice = baseInvoice }, kostenWKK, 0.0036414M);
            InvoiceLineItem item6 = new(new InvoiceLine() { Invoice = baseInvoice }, openbareDienstverplichtingPiekuren, 0.0249219M);
            InvoiceLineItem item7 = new(new InvoiceLine() { Invoice = baseInvoice }, tariefDatabeheer, 17.8967742M);
            InvoiceLineItem item8 = new(new InvoiceLine() { Invoice = baseInvoice }, capaciteitsterm, 0.1484388M);
            InvoiceLineItem item9 = new(new InvoiceLine() { Invoice = baseInvoice }, verbruik, 0.0259419M);
            InvoiceLineItem item10 = new(new InvoiceLine() { Invoice = baseInvoice }, toeslagen, 0.0014374M);
            InvoiceLineItem item11 = new(new InvoiceLine() { Invoice = baseInvoice }, bijdrageEnergie, 0.0019261M);
            InvoiceLineItem item12 = new(new InvoiceLine() { Invoice = baseInvoice }, bijzondereAccijns, 0.0474800M);
            InvoiceLineItem item13 = new(new InvoiceLine() { Invoice = baseInvoice }, korting, -7.31M);

            baseInvoice.InvoiceLines.Add(item1.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item2.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item3.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item4.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item5.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item6.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item7.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item8.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item9.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item10.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item11.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item12.InvoiceLine);
            baseInvoice.InvoiceLines.Add(item13.InvoiceLine);

            Assert.Multiple(() =>
            {
                Assert.That(baseInvoice.PriceExclVat, Is.EqualTo(134.82M).Within(0.01M));
                Assert.That(baseInvoice.PriceInclVat, Is.EqualTo(142.91M).Within(0.01M));
            });

        }

        [Test]
        public void TestPriceExclAndInclForInvoiceItemBasedOnEnergyConsumption()
        {
            InvoiceLineItem invoiceLineItem = new(new InvoiceLine() { Invoice = baseInvoice }, comfy, 0.1695660M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.InvoiceLine.PriceExclVat, Is.EqualTo(38.94M).Within(0.01M));
                Assert.That(invoiceLineItem.InvoiceLine.PriceInclVat, Is.EqualTo(41.28M).Within(0.01M));
            });

        }

        [Test]
        public void TestPriceExclAndInclForInvoiceItemFixed()
        {
            InvoiceLineItem invoiceLineItem = new(new InvoiceLine() { Invoice = baseInvoice }, vasteVergoedingComfy, 61.32M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.InvoiceLine.PriceExclVat, Is.EqualTo(4.7M).Within(0.01M));
                Assert.That(invoiceLineItem.InvoiceLine.PriceInclVat, Is.EqualTo(4.98M).Within(0.01M));
            });

        }


        [Test]
        public void TestPriceExclAndInclForInvoiceItemBasedOnPeak()
        {
            InvoiceLineItem invoiceLineItem = new(new InvoiceLine() { Invoice = baseInvoice }, capaciteitsterm, 0.1485340M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.InvoiceLine.PriceExclVat, Is.EqualTo(10.78M).Within(0.01M));
                Assert.That(invoiceLineItem.InvoiceLine.PriceInclVat, Is.EqualTo(11.43M).Within(0.01M));
            });

        }
    }
}