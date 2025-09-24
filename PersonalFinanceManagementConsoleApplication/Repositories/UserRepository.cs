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
    public class UserRepository : IUser
    {
        public IEnumerable<User> GetAllUsers()
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Users.ToList();
            }
        }
        public IEnumerable<User> GetAllUsersByPagination(int skip, int take)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Users.Skip(skip).Take(take).ToList();
            }
        }
        public User GetUserByEmail(string email)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Users.FirstOrDefault(e => e.Email == email);
            }
        }

        public User GetUser(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Users.FirstOrDefault(e => e.Id == id);
            }
        }
        public User GetUserWithAccount(int id)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                return context.Users.Include(e => e.Account).FirstOrDefault(e => e.Id == id);
            }
        }

        public void AddUser(User user)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        }
        public void UpdateUser(User user)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Users.Update(user);
                context.SaveChanges();
            }
        }
        public void DeleteUser(User user)
        {
            using (ApplicationContext context = new ApplicationContextFactory().CreateDbContext())
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }
    }
}
