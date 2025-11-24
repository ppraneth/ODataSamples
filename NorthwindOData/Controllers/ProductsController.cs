using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class ProductsController : ODataController
    {
        private readonly NorthwindContext _context;

        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<Product>> Get()
        {
            return Ok(_context.Products);
        }

        [EnableQuery]
        public ActionResult<Product> Get([FromRoute] int key)
        {
            var item = _context.Products.SingleOrDefault(d => d.ProductID == key);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
