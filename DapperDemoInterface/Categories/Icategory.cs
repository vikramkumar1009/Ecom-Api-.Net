using DapperDemoModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoInterface.Categories
{
    public interface Icategory
    {
        Task<Category> addCategory(Category category);
        Task<Category> updateCategory(Category category,int id);
        Task<string> getallCategory();
        Task<string> getCategorybyid(int id);
        Task<bool> deleteCategory(int id);

    }
}
