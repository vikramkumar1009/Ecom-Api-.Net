using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoModel.Model
{
    public class Products
    {


        public string productName { get; set; }
        public string productDescription { get; set; }
        public decimal productPrice { get; set; }
        public int productQuantity { get; set; }
        public string productImage { get; set; }
        public int categoryId { get; set; }
    }
}
