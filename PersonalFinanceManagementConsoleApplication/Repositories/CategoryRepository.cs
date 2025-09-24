using PersonalFinanceManagementConsoleApplication.Data;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceManagementConsoleApplication.Interfaces;
using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace PersonalFinanceManagementConsoleApplication.Repositories;

public class CategoryRepository : ICategory
{

    public IEnumerable<Category> GetAllCategories()
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            return context.Categories.ToList();
        }
    }
    public IEnumerable<Category> GetAllCategoriesByPagination(int skip, int take)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            return context.Categories.Skip(skip).Take(take).ToList();
        }
    }
    public Category GetCategoryByName(string name)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            return context.Categories.FirstOrDefault(e => e.Name.Contains(name));
        }
    }
    public Category GetCategory(int id)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            return context.Categories.FirstOrDefault(e => e.Id == id);
        }
    }


    public void AddCategory(Category category)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            context.Categories.Add(category);
            context.SaveChanges();
        }
    }
    public void UpdateCategory(Category category)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            context.Categories.Update(category);
            context.SaveChanges();
        }
    }
    public void DeleteCategory(Category category)
    {
        using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
        {
            context.Categories.Remove(category);
            context.SaveChanges();
        }
    }

}