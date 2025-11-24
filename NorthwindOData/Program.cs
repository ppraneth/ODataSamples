using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using NorthwindOData.Data;
using NorthwindOData.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseInMemoryDatabase("Northwind"));

var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Product>("Products");
modelBuilder.EntitySet<Category>("Categories");
modelBuilder.EntitySet<Supplier>("Suppliers");
modelBuilder.EntitySet<Customer>("Customers");
modelBuilder.EntitySet<Order>("Orders");
modelBuilder.EntitySet<OrderDetail>("OrderDetails");

builder.Services.AddControllers().AddOData(
    options => options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(null).AddRouteComponents(
        "odata",
        modelBuilder.GetEdmModel()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
    SeedData(context);
}

app.Run();

void SeedData(NorthwindContext context)
{
    if (context.Products.Any())
    {
        return;
    }

    var category1 = new Category { CategoryID = 1, CategoryName = "Beverages", Description = "Soft drinks, coffees, teas, beers, and ales" };
    var category2 = new Category { CategoryID = 2, CategoryName = "Condiments", Description = "Sweet and savory sauces, relishes, spreads, and seasonings" };

    context.Categories.AddRange(category1, category2);

    var supplier1 = new Supplier { SupplierID = 1, CompanyName = "Exotic Liquids", City = "London", Country = "UK" };
    var supplier2 = new Supplier { SupplierID = 2, CompanyName = "New Orleans Cajun Delights", City = "New Orleans", Country = "USA" };

    context.Suppliers.AddRange(supplier1, supplier2);

    context.Products.AddRange(
        new Product { ProductID = 1, ProductName = "Chai", CategoryID = 1, SupplierID = 1, UnitPrice = 18.00m, UnitsInStock = 39, Discontinued = false },
        new Product { ProductID = 2, ProductName = "Chang", CategoryID = 1, SupplierID = 1, UnitPrice = 19.00m, UnitsInStock = 17, Discontinued = false },
        new Product { ProductID = 3, ProductName = "Aniseed Syrup", CategoryID = 2, SupplierID = 1, UnitPrice = 10.00m, UnitsInStock = 13, Discontinued = false },
        new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", CategoryID = 2, SupplierID = 2, UnitPrice = 22.00m, UnitsInStock = 53, Discontinued = false }
    );

    var customer1 = new Customer { CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste", ContactName = "Maria Anders", City = "Berlin", Country = "Germany" };
    var customer2 = new Customer { CustomerID = "ANATR", CompanyName = "Ana Trujillo Emparedados y helados", ContactName = "Ana Trujillo", City = "México D.F.", Country = "Mexico" };

    context.Customers.AddRange(customer1, customer2);

    var order1 = new Order { OrderID = 10248, CustomerID = "ALFKI", OrderDate = DateTime.Now.AddDays(-10), ShipCountry = "Germany" };
    var order2 = new Order { OrderID = 10249, CustomerID = "ANATR", OrderDate = DateTime.Now.AddDays(-5), ShipCountry = "Mexico" };

    context.Orders.AddRange(order1, order2);

    context.OrderDetails.AddRange(
        new OrderDetail { OrderID = 10248, ProductID = 1, UnitPrice = 18.00m, Quantity = 10, Discount = 0 },
        new OrderDetail { OrderID = 10248, ProductID = 3, UnitPrice = 10.00m, Quantity = 5, Discount = 0 },
        new OrderDetail { OrderID = 10249, ProductID = 4, UnitPrice = 22.00m, Quantity = 9, Discount = 0 }
    );

    context.SaveChanges();
}
