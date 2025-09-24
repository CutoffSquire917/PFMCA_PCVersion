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
    public class AccountPage : IPage
    {
        public string PageName { get; set; } = "Accounts";

        public int takeForRange { get; set; } = 8;

        public Account CurrentAccount { get; set; }

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            int countOfRanges = 0;
            var _accountRepository = new AccountRepository();
            var CurrentAccounts = _accountRepository.GetAllAccountsByPagination((takeForRange * countOfRanges), takeForRange);
            string? keyFromAccounts;

            while (true)
            {
                var CurrentAccountsString = CurrentAccounts.Select(e => e.CardNumber).ToList();
                CurrentAccountsString.Add(MyConsole.Commands.Create.ToString());
                keyFromAccounts = MyConsole.ListMenuToConsole(
                    CurrentAccountsString,
                    PageName,
                    isBook: true
                );


                if (keyFromAccounts == MyConsole.Commands.Next.ToString())
                {
                    if (_accountRepository.GetAllAccountsByPagination((takeForRange * (countOfRanges + 1)), takeForRange) is var tempCurrentAccounts
                        && tempCurrentAccounts.Any())
                    {
                        countOfRanges++;
                        CurrentAccounts = tempCurrentAccounts;
                    }
                }
                else if (keyFromAccounts == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        CurrentAccounts = _accountRepository.GetAllAccountsByPagination((takeForRange * (countOfRanges + 1)), takeForRange);
                    }
                }
                else if (keyFromAccounts == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(null);
                    return;
                }
                else if (keyFromAccounts == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddAccountPage)));
                    return;
                }
                else
                {
                    while (true)
                    {
                        CurrentAccount = _accountRepository.GetAccountWithUser(_accountRepository.GetAccountByCardNumber(keyFromAccounts).Id);

                        var keyFromUser = MyConsole.ListMenuToConsole(
                            new List<string> { "Close" },
                            CurrentAccount.CardNumber,
                            $"Balance: {CurrentAccount.Balance}\nCreated at: {CurrentAccount.CreatedAt}\nUser's email: {CurrentAccount.User.Email}\n"
                            );
                        if (keyFromUser == "Close")
                        {
                            if (CurrentAccount.Balance != 0)
                            {
                                MyConsole.ListMenuToConsole(
                                     new List<string>(),
                                     $"There should be no funds on the balance!"
                                );
                            }
                            else
                            {
                                if (MyConsole.ListMenuToConsole(
                                     new List<string> { MyConsole.Commands.Confirm.ToString() },
                                     CurrentAccount.CardNumber
                                ) == MyConsole.Commands.Confirm.ToString())
                                {
                                    _accountRepository.DeleteAccount(CurrentAccount);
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
