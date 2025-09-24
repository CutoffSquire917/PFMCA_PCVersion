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
    public class UserPage : IPage
    {
        public string PageName { get; set; } = "Users";

        public int takeForRange { get; set; } = 8;

        public User CurrentUser { get; set; }

        public event PFMCA_Service.PageFinishedHandler? PageFinished;

        public void RunPage()
        {
            Console.Title = PageName;
            int countOfRanges = 0;
            var _userRepository = new UserRepository();
            var currentUsers = _userRepository.GetAllUsersByPagination((takeForRange * countOfRanges), takeForRange);
            string? keyFromUsers;

            while (true)
            {
                var currentUsersString = currentUsers.Select(e => e.Email).ToList();
                currentUsersString.Add(MyConsole.Commands.Create.ToString());
                keyFromUsers = MyConsole.ListMenuToConsole(
                    currentUsersString,
                    PageName,
                    isBook: true
                );


                if (keyFromUsers == MyConsole.Commands.Next.ToString())
                {
                    if (_userRepository.GetAllUsersByPagination((takeForRange * (countOfRanges + 1)), takeForRange) is var tempcurrentUsers
                        && tempcurrentUsers.Any())
                    {
                        countOfRanges++;
                        currentUsers = tempcurrentUsers;
                    }
                }
                else if (keyFromUsers == MyConsole.Commands.Previous.ToString())
                {
                    if (countOfRanges != 0)
                    {
                        countOfRanges--;
                        currentUsers = _userRepository.GetAllUsersByPagination((takeForRange * (countOfRanges + 1)), takeForRange);
                    }
                }
                else if (keyFromUsers == MyConsole.Commands.Exit.ToString())
                {
                    PageFinished?.Invoke(null);
                    return;
                }
                else if (keyFromUsers == MyConsole.Commands.Create.ToString())
                {
                    PageFinished?.Invoke(Program.PFMCAService.HidePages.FirstOrDefault(e => e.GetType() == typeof(AddUserPage)));
                    return;
                }
                else
                {
                    while(true)
                    {
                        CurrentUser = _userRepository.GetUserByEmail(keyFromUsers);

                        var keyFromUser = MyConsole.ListMenuToConsole(
                            new List<string> { MyConsole.Commands.Remove.ToString(), MyConsole.Commands.Update.ToString() },
                            $"{CurrentUser.FirstName} {CurrentUser.Surname}",
                            $"Email: {CurrentUser.Email}\nAge: {CurrentUser.Age}\nAccount: {(CurrentUser.Account == null ? "None" : CurrentUser.AccountId)}\n"
                            );
                        if (keyFromUser == MyConsole.Commands.Remove.ToString())
                        {
                            if (_userRepository.GetUserWithAccount(CurrentUser.Id).Account != null)
                            {
                                MyConsole.ListMenuToConsole(
                                     new List<string>(),
                                     $"You need close an account {CurrentUser.FirstName} {CurrentUser.Surname} at first!"
                                );
                            }
                            else
                            {
                                if (MyConsole.ListMenuToConsole(
                                     new List<string> { MyConsole.Commands.Confirm.ToString() },
                                     $"{CurrentUser.FirstName} {CurrentUser.Surname}"
                                ) == MyConsole.Commands.Confirm.ToString())
                                {
                                    _userRepository.DeleteUser(CurrentUser);
                                    break;
                                }
                            }
                        }
                        else if (keyFromUser == MyConsole.Commands.Update.ToString())
                        {
                            while (true)
                            {
                                var keyFromUserUpdate = MyConsole.ListMenuToConsole(
                                                            new List<string> { CurrentUser.FirstName, CurrentUser.Surname, $"Age ({CurrentUser.Age})" },
                                                            $"Select to change"
                                                            );
                                if (keyFromUserUpdate == CurrentUser.FirstName)
                                {
                                    MyConsole.PrintConsoleWithColor("\n\tChanging first name\n", ConsoleColor.Yellow);
                                    Console.Write("Enter new first name: ");
                                    var newName = Console.ReadLine();
                                    if (newName != string.Empty)
                                    {
                                        if (MyConsole.ListMenuToConsole(
                                            new List<string> { MyConsole.Commands.Confirm.ToString() },
                                            "Changing first name",
                                            $"Enter new first name: {newName}\n"
                                            ) == MyConsole.Commands.Confirm.ToString())
                                        {
                                            CurrentUser.FirstName = newName;
                                            _userRepository.UpdateUser(CurrentUser);
                                            break;
                                        }
                                    }
                                }
                                else if (keyFromUserUpdate == CurrentUser.Surname)
                                {
                                    MyConsole.PrintConsoleWithColor("\n\tChanging surname\n", ConsoleColor.Yellow);
                                    Console.Write("Enter new surname: ");
                                    var newSurname = Console.ReadLine();
                                    if (newSurname != string.Empty)
                                    {
                                        if (MyConsole.ListMenuToConsole(
                                            new List<string> { MyConsole.Commands.Confirm.ToString() },
                                            "Changing surname",
                                            $"Enter new surname: {newSurname}\n"
                                            ) == MyConsole.Commands.Confirm.ToString())
                                        {
                                            CurrentUser.Surname = newSurname;
                                            _userRepository.UpdateUser(CurrentUser);
                                            break;
                                        }
                                    }
                                }
                                else if (keyFromUserUpdate.Contains(CurrentUser.Age.ToString()))
                                {
                                    MyConsole.PrintConsoleWithColor("\n\tChanging age\n", ConsoleColor.Yellow);
                                    Console.Write("Enter new age: ");
                                    var newAge = Console.ReadLine();
                                    if (int.TryParse(newAge, out int newAgeInt))
                                    {
                                        if (MyConsole.ListMenuToConsole(
                                            new List<string> { MyConsole.Commands.Confirm.ToString() },
                                            "Changing age",
                                            $"Enter new age: {newAge}\n"
                                            ) == MyConsole.Commands.Confirm.ToString())
                                        {
                                            CurrentUser.Age = newAgeInt;
                                            _userRepository.UpdateUser(CurrentUser);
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
