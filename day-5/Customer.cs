using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day_5
{
    class Customer
    {
        public int CustomerID { get; set; }

        public string CustomerName { get; set; }

        public string MobileNo { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public void printCustomer()
        {
            Console.WriteLine("{0,-5} {1,-15} {2,-15} {3,-25} {4,-10}",
     CustomerID,
     CustomerName,
     MobileNo,
     Email,
     City);
        }
    }
}
