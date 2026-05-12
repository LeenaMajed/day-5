using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day_5
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Customer> customer = new List<Customer>();
            List<Product> product = new List<Product>();

           
            customer.Add(new Customer
            {
                CustomerID = 1,
                CustomerName = "Ahmad " ,
                MobileNo = "0123456780 " ,
                Email = "ahmad@gmail.com" ,
                City="Amman"
            });
            customer.Add(new Customer
            {
                CustomerID = 2,
                CustomerName = "Saad",
                MobileNo = "0798765432",
                Email = "saad@gmail.com",
                City = "Irbid"
            });

            customer.Add(new Customer
            {
                CustomerID = 3,
                CustomerName = "Omar",
                MobileNo = "0785554443",
                Email = "omar@gmail.com",
                City = "Zarqa"
            });

            customer.Add(new Customer
            {
                CustomerID = 4,
                CustomerName = "Sara",
                MobileNo = "0771122334",
                Email = "sara@gmail.com",
                City = "Aqaba"
            });
            customer.Add(new Customer
            {
                CustomerID = 5,
                CustomerName = "Yousef",
                MobileNo = "0799988776",
                Email = "yousef@gmail.com",
                City = "Madaba"
            });

            product.Add(new Product
            {
                ProductID = 1,
                ProductName = "Phone",
                Price = 100.5m,
                Quantity = 1,
                Category = "Electronics"
            });

            product.Add(new Product
            {
                ProductID = 2,
                ProductName = "Laptop",
                Price = 550.75m,
                Quantity = 2,
                Category = "Electronics"
            });

            product.Add(new Product
            {
                ProductID = 3,
                ProductName = "Headphones",
                Price = 25.99m,
                Quantity = 3,
                Category = "Accessories"
            });

            product.Add(new Product
            {
                ProductID = 4,
                ProductName = "Keyboard",
                Price = 45.50m,
                Quantity = 4,
                Category = "Computer Parts"
            });

            product.Add(new Product
            {
                ProductID = 5,
                ProductName = "Smart Watch",
                Price = 120.00m,
                Quantity = 2,
                Category = "Wearables"
            });



            Console.WriteLine("Customers");
            Console.WriteLine($"{ "ID",-5} {"Name",-15} {"Mobile",-15} {"Email",-25} {"City",-10}");

            foreach (Customer c in customer)
            {
                c.printCustomer();
                Console.WriteLine();
            }


            Console.WriteLine("Products");
            Console.WriteLine($"{"ID",-5} {"Name",-15} {"Price",-15} {"Quantity",-25} {"Category",-10}  ");

          
            foreach (Product p in product)
            {
                p.printProduct();
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
    
}
