using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class SuppliersController : ODataController
    {
        private readonly NorthwindContext _context;

        public SuppliersController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<Supplier>> Get()
        {
            return Ok(_context.Suppliers);
        }

        [EnableQuery]
        public ActionResult<Supplier> Get([FromRoute] int key)
        {
            var item = _context.Suppliers.SingleOrDefault(d => d.SupplierID == key);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
