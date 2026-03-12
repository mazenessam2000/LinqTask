using LinqTask.Data;
using Microsoft.EntityFrameworkCore;

var context = new ApplicationDbContext();

// 1-List all customers' first and last names along with their email addresses.
context.Customers.Select(c => new { c.FirstName, c.LastName, c.Email });

// 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
context.Orders.Where(o => o.StaffId == 3)
    .Include(o => o.Staff);

// 3- Get all products that belong to a category named "Mountain Bikes". 
context.Products.Include(c => c.Category)
    .Where(c => c.Category.CategoryName == "Mountain Bikes");

// 4-Count the total number of orders per store. 
context.Orders.Include(s => s.Store)
    .GroupBy(o => o.Store)
    .Select(g => new
    {
        g.Key.StoreName,
        TotalOrders = g.Count()
    });

// 5- List all orders that have not been shipped yet (shipped_date is null). 
context.Orders.Where(o => o.ShippedDate == null);

// 6- Display each customer’s full name and the number of orders they have placed.
context.Customers.Select(c => new 
{
    Full_Name = c.FirstName + " " + c.LastName,
    NumberOfOrders = c.Orders.Count()
});

// 7- List all products that have never been ordered (not found in order_items). 
context.Products.Where(c =>
    !context.OrderItems.Any(o => o.ProductId == c.ProductId)
);

//8 - Display products that have a quantity of less than 5 in any store stock. 
context.Products.Where(p =>
context.Stocks.Any(s => 
s.ProductId == p.ProductId && s.Quantity < 5));

//9- Retrieve the first product from the products table. 
context.Products.FirstOrDefault();

//10- Retrieve all products from the products table with a certain model year. 
context.Products.Where(p => p.ModelYear > 2016);

//11- Display each product with the number of times it was ordered. 
context.Products
    .Select(p => new
    {
        Product = p,
        OrderCount = p.OrderItems.Count()
    });

//12- Count the number of products in a specific category. 

//context.Products.Include(p => p.Category)
//    .GroupBy(g => g.Category.CategoryName)
//    .Where(c => c.Key == "Children Bicycles")
//    .Select(r => new
//    {
//        category = r.Key,
//        count = r.Count()
//    });
context.Products.Count(p => p.Category.CategoryName == "Children Bicycles");

//13- Calculate the average list price of products. 
context.Products.Average(p => p.ListPrice);

//14- Retrieve a specific product from the products table by ID. 
context.Products.Find(1);

//15- List all products that were ordered with a quantity greater than 3 in any order. 
context.Products.Where(p => p.OrderItems.Any(oi => oi.Quantity > 3));

//16- Display each staff member’s name and how many orders they processed. 
context.Staffs
    .Select(s => new
    {
        StaffName = $"{s.FirstName} {s.LastName}",
        OrdersCount = s.Orders.Count()
    });

//17- List active staff members only (active = true) along with their phone numbers. 
context.Staffs
    .Where(s => s.Active == 1)
    .Select(s => new
    {
        name = $"{s.FirstName} {s.LastName}",
        s.Phone
    });

//18- List all products with their brand name and category name. 
context.Products
    .Select(p => new
    {
        p.ProductName,
        Brand = p.Brand.BrandName,
        Category = p.Category.CategoryName
    });

//19- Retrieve orders that are completed. 
context.Orders
    .Where(o => o.OrderStatus == 1);

//20- List each product with the total quantity sold (sum of quantity from order_items).
context.Products
    .Select(p => new
    {
        p.ProductName,
        TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
    });