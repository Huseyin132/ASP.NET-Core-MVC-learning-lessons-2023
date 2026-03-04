using System;
using System.Text;
using System.Threading.Tasks;

namespace Abc.Northwind.Entities.Concrete
{
    public class CartLine
    {
        public Product product { get; set; }
        public int Quantity { get; set; }

    }
}
