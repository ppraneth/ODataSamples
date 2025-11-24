using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class CustomersController : ODataController
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<Customer>> Get()
        {
            return Ok(_context.Customers);
        }

        [EnableQuery]
        public ActionResult<Customer> Get([FromRoute] string key)
        {
            var item = _context.Customers.SingleOrDefault(d => d.CustomerID == key);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
