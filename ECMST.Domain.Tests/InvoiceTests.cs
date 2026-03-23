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

            InvoiceLine item1 = new(baseInvoice, comfy, 0.1695660M);
            InvoiceLine item2 = new(baseInvoice, vasteVergoedingComfy, 61.32M);
            InvoiceLine item3 = new(baseInvoice, capaciteitsterm, 0.1485340M);

            baseInvoice.InvoiceLines.Add(item1);
            baseInvoice.InvoiceLines.Add(item2);
            baseInvoice.InvoiceLines.Add(item3);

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
            InvoiceLine item1 = new InvoiceLine(baseInvoice, injectie, -0.0322581M);

            baseInvoice.InvoiceLines.Add(item1);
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

            InvoiceLine item1 = new(baseInvoice, injectie, -0.0322581M);
            InvoiceLine item2 = new(baseInvoice, comfy, 0.1695660M);
            InvoiceLine item3 = new(baseInvoice, vasteVergoedingComfy, 61.32M);
            InvoiceLine item4 = new(baseInvoice, kostenGroeneStroom, 0.0110302M);
            InvoiceLine item5 = new(baseInvoice, kostenWKK, 0.0036414M);
            InvoiceLine item6 = new(baseInvoice, openbareDienstverplichtingPiekuren, 0.0249219M);
            InvoiceLine item7 = new(baseInvoice, tariefDatabeheer, 17.8967742M);
            InvoiceLine item8 = new(baseInvoice, capaciteitsterm, 0.1484388M);
            InvoiceLine item9 = new(baseInvoice, verbruik, 0.0259419M);
            InvoiceLine item10 = new(baseInvoice, toeslagen, 0.0014374M);
            InvoiceLine item11 = new(baseInvoice, bijdrageEnergie, 0.0019261M);
            InvoiceLine item12 = new(baseInvoice, bijzondereAccijns, 0.0474800M);
            InvoiceLine item13 = new(baseInvoice, korting, -7.31M);

            baseInvoice.InvoiceLines.Add(item1);
            baseInvoice.InvoiceLines.Add(item2);
            baseInvoice.InvoiceLines.Add(item3);
            baseInvoice.InvoiceLines.Add(item4);
            baseInvoice.InvoiceLines.Add(item5);
            baseInvoice.InvoiceLines.Add(item6);
            baseInvoice.InvoiceLines.Add(item7);
            baseInvoice.InvoiceLines.Add(item8);
            baseInvoice.InvoiceLines.Add(item9);
            baseInvoice.InvoiceLines.Add(item10);
            baseInvoice.InvoiceLines.Add(item11);
            baseInvoice.InvoiceLines.Add(item12);
            baseInvoice.InvoiceLines.Add(item13);

            Assert.Multiple(() =>
            {
                Assert.That(baseInvoice.PriceExclVat, Is.EqualTo(134.82M).Within(0.01M));
                Assert.That(baseInvoice.PriceInclVat, Is.EqualTo(142.91M).Within(0.01M));
            });

        }

        [Test]
        public void TestPriceExclAndInclForInvoiceItemBasedOnEnergyConsumption()
        {
            InvoiceLine invoiceLineItem = new(baseInvoice, comfy, 0.1695660M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.GetPriceExclVat(), Is.EqualTo(38.94M).Within(0.01M));
                Assert.That(invoiceLineItem.GetPriceInclVat(), Is.EqualTo(41.28M).Within(0.01M));
            });

        }

        [Test]
        public void TestPriceExclAndInclForInvoiceItemFixed()
        {
            InvoiceLine invoiceLineItem = new InvoiceLine(baseInvoice, vasteVergoedingComfy, 61.32M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.GetPriceExclVat(), Is.EqualTo(4.7M).Within(0.01M));
                Assert.That(invoiceLineItem.GetPriceInclVat(), Is.EqualTo(4.98M).Within(0.01M));
            });

        }


        [Test]
        public void TestPriceExclAndInclForInvoiceItemBasedOnPeak()
        {
            InvoiceLine invoiceLineItem = new InvoiceLine(baseInvoice, capaciteitsterm, 0.1485340M);
            Assert.Multiple(() =>
            {
                Assert.That(invoiceLineItem.GetPriceExclVat(), Is.EqualTo(10.78M).Within(0.01M));
                Assert.That(invoiceLineItem.GetPriceInclVat(), Is.EqualTo(11.43M).Within(0.01M));
            });

        }
    }
}