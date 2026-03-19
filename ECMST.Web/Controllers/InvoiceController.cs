using ECMST.Database;
using ECMST.Domain;
using Microsoft.AspNetCore.Mvc;

namespace ECMST.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly ILogger<InvoiceController> _logger;

        public InvoiceController(ILogger<InvoiceController> logger, ECMSTDbContext dbContext)
        {
            _logger = logger;
            var invoice = dbContext.Invoices.FirstOrDefault();
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<Invoice> Get()
        {
            return new List<Invoice>();

        }
    }
}
