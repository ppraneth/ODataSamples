using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class OrdersController : ODataController
    {
        private readonly NorthwindContext _context;

        public OrdersController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<Order>> Get()
        {
            return Ok(_context.Orders);
        }

        [EnableQuery]
        public ActionResult<Order> Get([FromRoute] int key)
        {
            var item = _context.Orders.SingleOrDefault(d => d.OrderID == key);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
