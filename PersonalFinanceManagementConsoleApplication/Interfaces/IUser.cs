using PersonalFinanceManagementConsoleApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Interfaces
{
    public interface IUser
    {
        IEnumerable<User> GetAllUsers();
        IEnumerable<User> GetAllUsersByPagination(int skip, int take);
        User GetUserByEmail(string email);

        User GetUser(int id);
        User GetUserWithAccount(int id);

        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(User user);
    }
}
