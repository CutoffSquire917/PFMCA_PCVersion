using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Interfaces
{
    public interface ITransaction
    {
        IEnumerable<Transaction> GetAllTransactions();
        IEnumerable<Transaction> GetAllTransactionsByPagination(int skip, int take);
        Transaction GetTransaction(int id);
        Transaction GetTransactionWithCategory(int id);
        Transaction GetTransactionWithAccounts(int id);
        Transaction GetTransactionWithAccountsAndCategory(int id);

        void AddTransaction(Transaction transaction, Account accountTo);
        void DeleteTransaction(Transaction transaction);
    }
}
