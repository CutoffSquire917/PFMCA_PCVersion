using PersonalFinanceManagementConsoleApplication.Repositories;
using PersonalFinanceManagementConsoleApplication.Models;
using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Servis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ConsoleApplication;

namespace PFMCA_PCVersion.Service.Pages
{
    public class AddUserPage : AbstractAddForm, IPage
    {
        public string PageName { get; set; } = "Add User";

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            var pageTitle = "Adding user";

            MyConsole.PrintConsoleWithColor($"\n\t{pageTitle}\n", ConsoleColor.Yellow);
            
            var firstName = AskInput("Enter first name: ");
            if (ErrorEnding(firstName)) return;

            var surname = AskInput("\nEnter surname: ");
            if (ErrorEnding(surname)) return;

            var age = AskInputInt("\nEnter age: ");
            if (ErrorEnding(age)) return;

            var email = AskInput("\nEnter email: ");
            if (ErrorEnding(email)) return;

            if (Confirm(pageTitle))
            {
                var _userRepository = new UserRepository();
                _userRepository.AddUser(new User {
                    FirstName = firstName,
                    Surname = surname,
                    Age = (int)age,
                    Email = email
                });
            }
            PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(UserPage)));
            return;
        }

        public bool ErrorEnding(object? obj)
        {
            if (obj == null)
            {
                PageFinished?.Invoke(Program.PFMCAService.Pages.FirstOrDefault(e => e.GetType() == typeof(UserPage)));
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
