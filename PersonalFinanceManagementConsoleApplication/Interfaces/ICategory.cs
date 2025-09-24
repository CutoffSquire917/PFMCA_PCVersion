using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Interfaces
{
    public interface ICategory
    {
        IEnumerable<Category> GetAllCategories();
        IEnumerable<Category> GetAllCategoriesByPagination(int skip, int take);
        Category GetCategoryByName(string name);
        Category GetCategory(int id);

        void AddCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(Category category);
    }
}
