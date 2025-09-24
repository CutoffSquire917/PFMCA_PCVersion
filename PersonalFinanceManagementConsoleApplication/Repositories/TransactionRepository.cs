using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceManagementConsoleApplication.Data;
using PersonalFinanceManagementConsoleApplication.Interfaces;
using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Repositories
{
    public class TransactionRepository : ITransaction
    {
        public IEnumerable<Transaction> GetAllTransactions()
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.ToList();
            }
        }
        public IEnumerable<Transaction> GetAllTransactionsByPagination(int skip, int take)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.Skip(skip).Take(take).ToList();
            }
        }
        public Transaction GetTransaction(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.FirstOrDefault(e => e.Id == id);
            }
        }
        public Transaction GetTransactionWithCategory(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.Include(e => e.Category).FirstOrDefault(e => e.Id == id);
            }
        }
        public Transaction GetTransactionWithAccounts(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.Include(e => e.Account).FirstOrDefault(e => e.Id == id);
            }
        }
        public Transaction GetTransactionWithAccountsAndCategory(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Transactions.Include(e => e.Account).Include(e => e.Category).FirstOrDefault(e => e.Id == id);
            }
        }

        public void AddTransaction(Transaction transaction, Account accountTo)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                var parameters = new[]
                {
                    new SqlParameter("@FromAccountId", transaction.Account.Id),
                    new SqlParameter("@ToAccountId", accountTo.Id),
                    new SqlParameter("@Amount", transaction.Sum)
                };
                try
                {
                    var res = context.Database.ExecuteSqlRaw(
                    "EXEC TransferMoney @FromAccountId, @ToAccountId, @Amount",
                    parameters
                    );
                    context.Attach(transaction.Account);
                    context.Attach(transaction.Category);
                    context.Transactions.Add(transaction);
                    context.SaveChanges();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                
            }
        }

        public void DeleteTransaction(Transaction transaction)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Transactions.Remove(transaction);
                context.SaveChanges();
            }
        }
    }
}
