using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoModel.Model
{
    public class CartItem
    {
      
        public int ProductId { get; set; }
        public int? UserId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedOn { get; set; }
    }

}
