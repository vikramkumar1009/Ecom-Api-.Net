using DapperDemoModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoInterface.CartInterface
{
    public interface ICart
    {
        Task<CartItem> addCart(CartItem cartItem);
        Task<CartItem> UpdateCart(CartItem cartItem,int id);
        Task<string> getCart(int? userId);
        Task<string> getallCart();
        Task<bool> deleteCart(int cartId,int? userId);


    }
}
