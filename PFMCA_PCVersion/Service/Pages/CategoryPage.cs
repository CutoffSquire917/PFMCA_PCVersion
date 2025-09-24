using ConsoleApplication;
using PersonalFinanceManagementConsoleApplication.Models;
using PersonalFinanceManagementConsoleApplication.Repositories;
using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Servis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFMCA_PCVersion.Service.Pages
{
    public class CategoryPage : IPage
    {
        public string PageName { get; set; } = "Categories";

        public int takeForRange { get; set; } = 8;

        public Category CurrentCategory { get; set; }

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            int countOfRanges = 0;
            var _categoryRepository = new CategoryRepository();
            var CurrentCategories = _categoryRepository.GetAllCategoriesByPagination((takeForRange * countOfRanges), takeForRange);
            string? keyFromCategories;

            while (true)
            {
                var CurrentCategoriesString = CurrentCategories.Select(e => e.Name).ToList();
                CurrentCategoriesString.Add(MyConsole.Commands.Create.ToString());
                keyFromCategories = MyConsole.ListMenuToConsole(
                    CurrentCategoriesString,
                    PageName,
                    isBook: true
                );


                if (keyFromCategories == MyConsole.Commands.Next.ToString())
                {
                    if (_categoryRepository.GetAllCategoriesByPagination((takeForRange * (countOfRanges + 1)), takeForRange) is var tempCurrentCategories
                        && tempCurrentCategories.Any())
                    {
                        countOfRanges++;
                        CurrentCategories = tempCurrentCategories;
                    }
                }
                else if (keyFromCategories == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        CurrentCategories = _categoryRepository.GetAllCategoriesByPagination((takeForRange * (countOfRanges + 1)), takeForRange);
                    }
                }
                else if (keyFromCategories == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(null);
                    return;
                }
                else if (keyFromCategories == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddCategoryPage)));
                    return;
                }
                else
                {
                    while (true)
                    {
                        CurrentCategory = _categoryRepository.GetCategoryByName(keyFromCategories);

                        var keyFromUser = MyConsole.ListMenuToConsole(
                            new List<string> { MyConsole.Commands.Remove.ToString(), MyConsole.Commands.Update.ToString() },
                            CurrentCategory.Name,
                            $"Description: {CurrentCategory.Description}\n"
                            );
                        if (keyFromUser == MyConsole.Commands.Remove.ToString())
                        {
                            if (MyConsole.ListMenuToConsole(
                                     new List<string> { MyConsole.Commands.Confirm.ToString() },
                                     CurrentCategory.Name
                                ) == MyConsole.Commands.Confirm.ToString())
                            {
                                _categoryRepository.DeleteCategory(CurrentCategory);
                                break;
                            }
                        }
                        else if (keyFromUser == MyConsole.Commands.Update.ToString())
                        {
                            while (true)
                            {
                                var keyFromUserUpdate = MyConsole.ListMenuToConsole(
                                            new List<string> { CurrentCategory.Name, CurrentCategory.Description },
                                            $"Select to change"
                                );
                                if (keyFromUserUpdate == CurrentCategory.Name)
                                {
                                    var title = "Changing name";
                                    var request = "Enter new name: ";

                                    MyConsole.PrintConsoleWithColor($"\n\t{title}\n", ConsoleColor.Yellow);
                                    Console.Write(request);
                                    var newName = Console.ReadLine();
                                    if (newName != string.Empty)
                                    {
                                        if (MyConsole.ListMenuToConsole(
                                            new List<string> { MyConsole.Commands.Confirm.ToString() },
                                            title,
                                            $"{request} {newName}\n"
                                            ) == MyConsole.Commands.Confirm.ToString())
                                        {
                                            CurrentCategory.Name = newName;
                                            _categoryRepository.UpdateCategory(CurrentCategory);
                                            break;
                                        }
                                    }
                                }
                                else if (keyFromUserUpdate == CurrentCategory.Description)
                                {
                                    var title = "Changing description";
                                    var request = "Enter new description: ";

                                    MyConsole.PrintConsoleWithColor($"\n\t{title}\n", ConsoleColor.Yellow);
                                    Console.Write(request);
                                    var newDescription = Console.ReadLine();
                                    if (newDescription != string.Empty)
                                    {
                                        if (MyConsole.ListMenuToConsole(
                                            new List<string> { MyConsole.Commands.Confirm.ToString() },
                                            title,
                                            $"{request} {newDescription}\n"
                                            ) == MyConsole.Commands.Confirm.ToString())
                                        {
                                            CurrentCategory.Description = newDescription;
                                            _categoryRepository.UpdateCategory(CurrentCategory);
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }

                        }
                        else
                        {
                            break;
                        }
                    }

                }

            }


        }

    }
}
