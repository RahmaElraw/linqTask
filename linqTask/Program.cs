using linqTask.Data;
using linqTask.Models;
using Microsoft.EntityFrameworkCore;

namespace linqTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext db=new ApplicationDbContext();

            #region 1- List all customers' first and last names along with their email addresses.
            //var customers = db.Customers.Select(c => new
            //{
            //    c.FirstName,
            //    c.LastName,
            //    c.Email
            //});
            //foreach (var customer in customers)
            //{
            //    Console.WriteLine($"Customer first Name is {customer.FirstName}, Last Name is {customer.LastName}, and Email is {customer.Email}");
            //}
            #endregion

            #region 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            //var orders = db.Orders.Where(o => o.StaffId == 3);
            //foreach (var order in orders)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Date: {order.OrderDate}");
            //}
            #endregion

            #region 3- Get all products that belong to a category named "Mountain Bikes". 
            //var products = db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"Product Name is {product.ProductName}");
            //}
            #endregion

            #region 4- Count the total number of orders per store. 
            //var numOfOrders = db.Orders.GroupBy(s => s.StoreId).Select(o => new
            //{
            //    storeId = o.Key,
            //    count = o.Count()
            //});
            //foreach (var item in numOfOrders)
            //{
            //    Console.WriteLine($"Store {item.storeId} has {item.count} orders");
            //}
            #endregion

            #region 5- List all orders that have not been shipped yet (shipped_date is null).
            //var nullOrders = db.Orders.Where(o => o.ShippedDate == null);
            //Console.WriteLine($"Not Shopped orders are :");
            //foreach (var item in nullOrders)
            //{
            //    Console.WriteLine($"{item.OrderId}");
            //}
            #endregion

            #region 6- Display each customer’s full name and the number of orders they have placed.
            //var customers = db.Customers.Select(c => new
            //{
            //    fullname=c.FirstName+" "+c.LastName,
            //    numOfOrders=c.Orders.Count()
            //});
            //foreach (var customer in customers)
            //{
            //    Console.WriteLine($"Customer Full Name is {customer.fullname}, and Number of orders is {customer.numOfOrders}");
            //}
            #endregion

            #region 7- List all products that have never been ordered (not found in order_items).
            //var products = db.Products.Where(p => !p.OrderItems.Any());
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName}");
            //}
            #endregion

            #region 8- Display products that have a quantity of less than 5 in any store stock.
            //var products = db.Stocks.Where(p => p.Quantity < 5).Select(p => p.Product);
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName}");
            //}
            #endregion

            #region 9- Retrieve the first product from the products table.
            //var product = db.Products.FirstOrDefault();
            //Console.WriteLine($"{product.ProductName}");
            #endregion

            #region 10- Retrieve all products from the products table with a certain model year.
            //var produts = db.Products.Where(p => p.ModelYear == 2019);
            //foreach (var produt in produts)
            //{
            //    Console.WriteLine($"{produt.ProductName}");
            //}
            #endregion

            #region 11- Display each product with the number of times it was ordered.
            //var products = db.Products.Select(p => new
            //{
            //    p.ProductName,
            //    count=p.OrderItems.Count()
            //});
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"Product Name {product.ProductName}, and Count = {product.count}");
            //}
            #endregion

            #region 12- Count the number of products in a specific category.
            //var category = "Road Bikes";
            //var numOfProuct = db.Products.Count(p => p.Category.CategoryName == category);
            //Console.WriteLine($"Category Name {category}, and Count of Products {numOfProuct}");
            #endregion

            #region 13- Calculate the average list price of products. 
            //var averageOfPrices = db.Products.Average(p => p.ListPrice);
            //Console.WriteLine($"Average Price {averageOfPrices}");
            #endregion

            #region 14- Retrieve a specific product from the products table by ID.
            //var product = db.Products.FirstOrDefault(p => p.ProductId == 1);
            //Console.WriteLine($"{product.ProductName}");
            #endregion

            #region 15- List all products that were ordered with a quantity greater than 3 in any order.
            //var products = db.OrderItems.Where(p => p.Quantity > 3).Select(p => p.Product);
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName}");
            //}
            #endregion

            #region 16- Display each staff member’s name and how many orders they processed. 
            //var staffMembers = db.Staffs.Include(o => o.Orders).Select(o => new
            //{
            //    fullNmae=o.FirstName+" "+o.LastName,
            //    count=o.Orders.Count()
            //});
            //foreach (var item in staffMembers)
            //{
            //    Console.WriteLine($"Name {item.fullNmae}, and Order Count {item.count}");
            //}
            #endregion

            #region 17- List active staff members only (active = true) along with their phone numbers. 
            //var members=db.Staffs.Where(s => s.Active==1).Select(s => new
            //{
            //      fullName = s.FirstName + " " + s.LastName,
            //      s.Phone
            //});
            //foreach (var member in members)
            //{
            //    Console.WriteLine($"Name {member.fullName}, and Phone {member.Phone}");
            //}
            #endregion

            #region 18- List all products with their brand name and category name.
            //var products = db.Products.Include(b => b.Brand).Include(c => c.Category).Select(c => new
            //{
            //    c.ProductName,
            //    Brand= c.Brand.BrandName,
            //    Category=c.Category.CategoryName
            //});
            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.ProductName} with {p.Brand} Brand in {p.Category} Category");
            //}
            #endregion

            #region 19- Retrieve orders that are completed. 
            //var orders=db.Orders.Where(o=>o.ShippedDate!=null);
            //foreach (var order in orders)
            //{
            //    Console.WriteLine($"{order.OrderId} completed");
            //}
            #endregion

            #region 20- List each product with the total quantity sold (sum of quantity from order_items). 
            var products = db.Products.Include(oi => oi.OrderItems).Select(oi => new
            {
                oi.ProductName,
                sum = oi.OrderItems.Sum(oi => oi.Quantity)
            });
            foreach (var product in products)
            {
                Console.WriteLine($"Name {product.ProductName}, total quantity sold {product.sum} ");
            }

            #endregion

        }
    }
}
