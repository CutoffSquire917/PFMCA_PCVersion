using PersonalFinanceManagementConsoleApplication.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Data
{
    public class DbInit
    {
        public void Init(ApplicationContext context)
        {
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Food", Description = "Питание и продукты" },
                    new Category { Name = "Utilities", Description = "Коммунальные услуги" },
                    new Category { Name = "Salary", Description = "Зарплата и доходы" },
                    new Category { Name = "Entertainment", Description = "Развлечения и досуг" },
                    new Category { Name = "Transport", Description = "Транспортные расходы" }
                );
                context.SaveChanges();
            }
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User {
                        FirstName = "Oleksii",
                        Surname = "Petrenko",
                        Age = 29,
                        Email = "oleksii@example.com",
                    },
                    new User
                    {
                        FirstName = "Kateryna",
                        Surname = "Ivanova",
                        Age = 34,
                        Email = "kateryna@example.com",
                    },
                    new User
                    {
                        FirstName = "Mykola",
                        Surname = "Shevchenko",
                        Age = 41,
                        Email = "mykola@example.com",
                    }
                );
                context.SaveChanges();
            } 
            if (!context.Accounts.Any())
            {
                context.Accounts.AddRange(
                    new Account
                    {
                        Id = Guid.NewGuid(),
                        CardNumber = "4532987612345678",
                        Balance = 1000m,
                        CreatedAt = DateTime.UtcNow.AddDays(-30),
                        User = context.Users.FirstOrDefault(e => e.Email == "oleksii@example.com")
                    },
                    new Account
                    {
                        Id = Guid.NewGuid(),
                        CardNumber = "5469102387654321",
                        Balance = 2500m,
                        CreatedAt = DateTime.UtcNow.AddDays(-60),
                        User = context.Users.FirstOrDefault(e => e.Email == "kateryna@example.com")
                    },
                    new Account
                    {
                        Id = Guid.NewGuid(),
                        CardNumber = "371449635398431",
                        Balance = 500m,
                        CreatedAt = DateTime.UtcNow.AddDays(-10),
                        User = context.Users.FirstOrDefault(e => e.Email == "mykola@example.com")
                    }
                );
                context.SaveChanges();
            }
            if (!context.Transactions.Any())
            {
                context.Transactions.AddRange(
                    new Transaction
                    {
                        Sum = 500m,
                        CreatedAt = DateTime.UtcNow.AddDays(-12),
                        Account = context.Accounts.Include(e => e.User).FirstOrDefault(e => e.User.Email == "oleksii@example.com"),
                        Category = context.Categories.FirstOrDefault(e => e.Name == "Salary")
                    },
                    new Transaction
                    {
                        Sum = 200m,
                        CreatedAt = DateTime.UtcNow.AddDays(-18),
                        Account = context.Accounts.Include(e => e.User).FirstOrDefault(e => e.User.Email == "oleksii@example.com"),
                        Category = context.Categories.FirstOrDefault(e => e.Name == "Utilities")
                    },
                    new Transaction
                    {
                        Sum = 345m,
                        CreatedAt = DateTime.UtcNow.AddDays(-6),
                        Account = context.Accounts.Include(e => e.User).FirstOrDefault(e => e.User.Email == "kateryna@example.com"),
                        Category = context.Categories.FirstOrDefault(e => e.Name == "Food")
                    },
                    new Transaction
                    {
                        Sum = 153m,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        Account = context.Accounts.Include(e => e.User).FirstOrDefault(e => e.User.Email == "kateryna@example.com"),
                        Category = context.Categories.FirstOrDefault(e => e.Name == "Entertainment")
                    },
                    new Transaction
                    {
                        Sum = 20m,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        Account = context.Accounts.Include(e => e.User).FirstOrDefault(e => e.User.Email == "mykola@example.com"),
                        Category = context.Categories.FirstOrDefault(e => e.Name == "Transport")
                    }
                );
                context.SaveChanges();
            }

        }
    }
}
