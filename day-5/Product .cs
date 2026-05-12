using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day_5
{
    class Product
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string Category { get; set; }

        public void printProduct()
        {
            Console.WriteLine("{0,-5} {1,-15} {2,-15} {3,-25} {4,-10}",
                ProductID,
                ProductName,
                Price,
                Quantity,
                Category);
      
        }

    }
}
