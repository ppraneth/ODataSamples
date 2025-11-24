using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using NorthwindOData.Data;
using NorthwindOData.Models;

namespace NorthwindOData.Controllers
{
    public class CategoriesController : ODataController
    {
        private readonly NorthwindContext _context;

        public CategoriesController(NorthwindContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public ActionResult<IQueryable<Category>> Get()
        {
            return Ok(_context.Categories);
        }

        [EnableQuery]
        public ActionResult<Category> Get([FromRoute] int key)
        {
            var item = _context.Categories.SingleOrDefault(d => d.CategoryID == key);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
