using ConsoleApplication;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Primitives;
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
    public class AddAccountPage : AbstractAddForm, IPage
    {
        public string PageName { get; set; } = "Add Account";

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            var pageTitle = "Adding account";

            MyConsole.PrintConsoleWithColor($"\n\t{pageTitle}\n", ConsoleColor.Yellow);


            int countOfRanges = 0;
            var _userRepository = new UserRepository();
            var CurrentUsers = _userRepository.GetAllUsersByPagination((10 * countOfRanges), 10).Where(e => e.AccountId == null);
            string? keyFromUsers;
            User CurrentUser;
            while (true)
            {
                var CurrentUsersString = CurrentUsers.Select(e => e.Email).ToList();
                CurrentUsersString.Add(MyConsole.Commands.Create.ToString());
                if (CurrentUsers.Count() == 0)
                {
                    keyFromUsers = MyConsole.ListMenuToConsole(
                    CurrentUsersString,
                    "All users already have an account!"
                    );
                }
                else
                {
                    keyFromUsers = MyConsole.ListMenuToConsole(
                    CurrentUsersString,
                    pageTitle,
                    isBook: true
                    );
                }


                if (keyFromUsers == MyConsole.Commands.Next.ToString())
                {
                    if (_userRepository.GetAllUsersByPagination((10 * (countOfRanges + 1)), 10) is var tempCurrentUser
                        && tempCurrentUser.Any())
                    {
                        countOfRanges++;
                        CurrentUsers = tempCurrentUser;
                    }
                }
                else if (keyFromUsers == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        CurrentUsers = _userRepository.GetAllUsersByPagination((10 * (countOfRanges + 1)), 10);
                    }
                }
                else if (keyFromUsers == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
                    return;
                }
                else if (keyFromUsers == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddUserPage)));
                    return;
                }
                else
                {
                    CurrentUser = _userRepository.GetUserByEmail(keyFromUsers);
                    break;
                }
            }
            StringBuilder.Append($"User: {CurrentUser.Email}\n");

            var cardType = MyConsole.ListMenuToConsole(new List<string> { "VISA", "MasterCard" }, pageTitle, StringBuilder.ToString());
            if (cardType == MyConsole.Commands.Exit.ToString())
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
                return;
            }
            StringBuilder.Append($"\nCard type: {cardType}\n");

            var cardNumberBuilder = new StringBuilder();
            if (cardType == "VISA") { cardNumberBuilder.Append("4"); }
            else if (cardType == "MasterCard") { cardNumberBuilder.Append("5"); }
            if (keyFromUsers == MyConsole.Commands.Exit.ToString())
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
                return;
            }
            for (int i = 0; i < 15; i++)
            {
                cardNumberBuilder.Append(Random.Shared.Next(0, 10).ToString());
            } 

            if (Confirm(pageTitle))
            {
                var _accountRepository = new AccountRepository();
                var account = new Account
                {
                    CardNumber = cardNumberBuilder.ToString(),
                    CreatedAt = DateTime.Now,
                    Balance = 0m,
                };
                _accountRepository.AddAccount(account);
                CurrentUser.AccountId = account.Id;
                _userRepository.UpdateUser(CurrentUser);
            }
            PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
            return;
        }

        public bool ErrorEnding(object? obj)
        {
            if (obj == null)
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(AccountPage)));
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
