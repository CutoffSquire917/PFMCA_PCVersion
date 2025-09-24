using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Interfaces
{
    public interface IAccount
    {
        IEnumerable<Account> GetAllAccounts();
        IEnumerable<Account> GetAllAccountsByPagination(int skip, int take);
        Account GetAccountByCardNumber(string cardNumber);
        Account GetAccount(Guid id);
        Account GetAccountWithTransactions(Guid id);
        Account GetAccountWithUser(Guid id);

        void AddAccount(Account account);
        void UpdateAccount(Account account);
        void DeleteAccount(Account account);
    }
}
