using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class OrderDetailsController : ODataController
    {
        private readonly NorthwindContext _context;

        public OrderDetailsController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<OrderDetail>> Get()
        {
            return Ok(_context.OrderDetails);
        }

        [EnableQuery]
        public ActionResult<OrderDetail> Get([FromRoute] int keyOrder, [FromRoute] int keyProduct)
        {
            var item = _context.OrderDetails.SingleOrDefault(d => d.OrderID == keyOrder && d.ProductID == keyProduct);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
