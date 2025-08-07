using DapperDemoModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoInterface.Product
{
    public interface Iproduct
    {
        Task<Products> addProduct(byte[] imagedata ,string imagename,Products products);
        Task<Products> updateProduct(byte[] imagedata, string imagename, Products products,int id);
        Task<string> getProduct();
        Task<string> getProductbyid(int id);
        Task<bool> deleteProduct(int id);
    }
}
