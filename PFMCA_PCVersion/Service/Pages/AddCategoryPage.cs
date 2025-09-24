using PersonalFinanceManagementConsoleApplication.Repositories;
using PersonalFinanceManagementConsoleApplication.Models;
using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Servis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ConsoleApplication;

namespace PFMCA_PCVersion.Service.Pages
{
    public class AddCategoryPage : AbstractAddForm, IPage
    {
        public string PageName { get; set; } = "Add Category";

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            var pageTitle = "Adding category";

            MyConsole.PrintConsoleWithColor($"\n\t{pageTitle}\n", ConsoleColor.Yellow);

            var name = AskInput("Enter name: ");
            if (ErrorEnding(name)) return;

            var description = AskInput("\nEnter description: ");
            if (ErrorEnding(description)) return;

            if (Confirm(pageTitle))
            {
                var categoryRepository = new CategoryRepository();
                categoryRepository.AddCategory(new Category
                {
                    Name = name,
                    Description = description,
                });
            }
            PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(CategoryPage)));
            return;
        }
    
        public bool ErrorEnding(object? obj)
        {
            if (obj == null)
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(CategoryPage)));
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
