using PersonalFinanceManagementConsoleApplication.Data;
using PersonalFinanceManagementConsoleApplication.Interfaces;
using PersonalFinanceManagementConsoleApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Repositories
{
    public class AccountRepository : IAccount
    {
        public IEnumerable<Account> GetAllAccounts()
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.ToList();
            }
        }
        public IEnumerable<Account> GetAllAccountsByPagination(int skip, int take)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.Skip(skip).Take(take).ToList();
            }
        }

        public Account GetAccountByCardNumber(string cardNumber)
        {
            if (!cardNumber.All(char.IsDigit))
            {
                throw new ArgumentException("Invalid argument: cardNumber");
            }
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.FirstOrDefault(e => e.CardNumber == cardNumber);
            }
        }
        public Account GetAccount(Guid id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.FirstOrDefault(e => e.Id == id);
            }
        }
        public Account GetAccountWithTransactions(Guid id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.Include(e => e.Transactions).FirstOrDefault(e => e.Id == id);
            }
        }
        public Account GetAccountWithUser(Guid id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Accounts.Include(e => e.User).FirstOrDefault(e => e.Id == id);
            }
        }
        public void AddAccount(Account account)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Accounts.Add(account);
                context.SaveChanges();
            }
        }
        public void UpdateAccount(Account account)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Accounts.Update(account);
                context.SaveChanges();
            }
        }
        public void DeleteAccount(Account account)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Accounts.Remove(account);
                context.SaveChanges();
            }
        }

       
    }
}
