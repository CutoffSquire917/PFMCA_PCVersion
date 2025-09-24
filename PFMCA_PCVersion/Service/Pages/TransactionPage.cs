using ConsoleApplication;
using PersonalFinanceManagementConsoleApplication.Models;
using PersonalFinanceManagementConsoleApplication.Repositories;
using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Servis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PFMCA_PCVersion.Service.Pages
{
    public class TransactionPage : IPage
    {
        public string PageName { get; set; } = "Transactions";

        public int takeForRange { get; set; } = 8;

        public Transaction CurrentTransaction { get; set; }

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            int countOfRanges = 0;
            var _transactionRepository = new TransactionRepository();
            var CurrentTransactions = _transactionRepository.GetAllTransactionsByPagination((takeForRange * countOfRanges), takeForRange);
            string? keyFromTransactions;

            while (true)
            {
                var CurrentTransactionsString = CurrentTransactions.Select(e => $"Transaction {e.CreatedAt.ToString("dd MMMM, hh:mm tt")} ({e.Id})").ToList();
                CurrentTransactionsString.Add(MyConsole.Commands.Create.ToString());
                keyFromTransactions = MyConsole.ListMenuToConsole(
                    CurrentTransactionsString,
                    PageName,
                    isBook: true
                );


                if (keyFromTransactions == MyConsole.Commands.Next.ToString())
                {
                    if (_transactionRepository.GetAllTransactionsByPagination((takeForRange * (countOfRanges + 1)), takeForRange) is var tempCurrentTransactions
                        && tempCurrentTransactions.Any())
                    {
                        countOfRanges++;
                        CurrentTransactions = tempCurrentTransactions;
                    }
                }
                else if (keyFromTransactions == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        CurrentTransactions = _transactionRepository.GetAllTransactionsByPagination((takeForRange * (countOfRanges + 1)), takeForRange);
                    }
                }
                else if (keyFromTransactions == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(null);
                    return;
                }
                else if (keyFromTransactions == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddTransactionPage)));
                    return;
                }
                else
                {
                    var idFromKey = Regex.Match(keyFromTransactions, @"\((\d+)\)");
                    if (idFromKey.Success && int.TryParse(idFromKey.Groups[1].Value, out int value)) CurrentTransaction = _transactionRepository.GetTransactionWithAccountsAndCategory(value);
                    else break;


                    var keyFromUser = MyConsole.ListMenuToConsole(
                        new List<string>(),
                        $"Transaction {CurrentTransaction.CreatedAt} ({CurrentTransaction.Id})",
                        $"Sum: {CurrentTransaction.Sum}\nCreated at: {CurrentTransaction.CreatedAt}\nCard number: {(CurrentTransaction.Account == null ? "None" : CurrentTransaction.Account.CardNumber)}\nCategory: {(CurrentTransaction.Category == null ? "None" : CurrentTransaction.Category.Name)}\n"
                    );

                }

            }


        }

    }
}
