using ConsoleApplication;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Primitives;
using PersonalFinanceManagementConsoleApplication.Data;
using PersonalFinanceManagementConsoleApplication.Models;
using PersonalFinanceManagementConsoleApplication.Repositories;
using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Servis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFMCA_PCVersion.Service.Pages
{
    public class AddTransactionPage : AbstractAddForm, IPage
    {
        public string PageName { get; set; } = "Add Transaction";

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            var pageTitle = "Adding Transaction";
            

            MyConsole.PrintConsoleWithColor($"\n\t{pageTitle}\n", ConsoleColor.Yellow);

            var accountCardFrom = AskInput("Enter card number from: ");
            if (ErrorEnding(accountCardFrom)) return;

            var accountCardTo = AskInput("\nEnter card number to: ");
            if (ErrorEnding(accountCardTo)) return;

            var sum = AskInputDecimal("\nSum: ");
            if (ErrorEnding(accountCardTo)) return;

            int countOfRanges = 0;
            var _userRepository = new CategoryRepository();
            var categories = _userRepository.GetAllCategoriesByPagination((10 * countOfRanges), 10);
            string? keyFromCategory;
            Category category;
            while (true)
            {
                var categoriesString = categories.Select(e => e.Name).ToList();
                categoriesString.Add(MyConsole.Commands.Create.ToString());
                keyFromCategory = MyConsole.ListMenuToConsole(
                    categoriesString,
                    pageTitle,
                    StringBuilder.ToString(),
                    isBook: true
                );


                if (keyFromCategory == MyConsole.Commands.Next.ToString())
                {
                    if (_userRepository.GetAllCategoriesByPagination((10 * (countOfRanges + 1)), 10) is var tempCategories
                        && tempCategories.Any())
                    {
                        countOfRanges++;
                        categories = tempCategories;
                    }
                }
                else if (keyFromCategory == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        categories = _userRepository.GetAllCategoriesByPagination((10 * (countOfRanges + 1)), 10);
                    }
                }
                else if (keyFromCategory == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
                    return;
                }
                else if (keyFromCategory == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddUserPage)));
                    return;
                }
                else
                {
                    category = _userRepository.GetCategoryByName(keyFromCategory);
                    break;
                }
            }
            StringBuilder.Append($"\nCategory: {category.Name}\n");


            if (Confirm(pageTitle))
            {
                var _accountRepository = new AccountRepository();
                string errorString = "000";
                try
                {
                    errorString = "Incorrect or non-existent sender card";
                    Account accountFrom = _accountRepository.GetAccountByCardNumber(accountCardFrom);

                    errorString = "Incorrect or non-existent recipient card";
                    Account accountTo = _accountRepository.GetAccountByCardNumber(accountCardTo);

                    if (accountFrom == accountTo)
                    {
                        errorString = "The card cannot be the same";
                        throw new Exception("The card cannot be the same");
                    }

                    var _transactionRepository = new TransactionRepository();
                    errorString = "Unable to create transaction";
                    var transaction = new Transaction
                    {
                        Sum = (decimal)sum,
                        Account = accountFrom,
                        CreatedAt = DateTime.Now,
                        Category = category,
                    };

                    errorString = "Failed to process transaction";
                    _transactionRepository.AddTransaction(transaction, accountTo);
                }
                catch (Exception ex) {
                    MyConsole.ListMenuToConsole(new List<string>(), $"Error: {errorString}!");
                }
                
            }
            PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(TransactionPage)));
            return;
        }

        public bool ErrorEnding(object? obj)
        {
            if (obj == null)
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(TransactionPage)));
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
