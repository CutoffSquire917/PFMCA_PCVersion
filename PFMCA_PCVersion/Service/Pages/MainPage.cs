using PFMCA_PCVersion.Service.Interfaces;
using ConsoleApplication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PFMCA_PCVersion.Servis.PFMCA_Service;

namespace PFMCA_PCVersion.Service.Pages
{
    public class MainPage : IPage
    {
        public event PageFinishedHandler? PageFinished;

        public string PageName { get; set; } = "Main";

        public List<IPage>? Pages { get; set; }
        
        public void SetPages(List<IPage>? pages) => Pages = pages;
        public void RunPage()
        {
            Console.Title = PageName;
            if (Pages == null) return;

            var keyFromPages = MyConsole.ListMenuToConsole(Pages.Select(e => e.PageName).ToList(), "╔════════════════╗\n\t║   Book Store   ║\n\t╚════════════════╝");
            
            if (keyFromPages == MyConsole.Commands.Exit.ToString())
            {
                PageFinished?.Invoke(new ExitEndingPage());
            }
            else
            {
                MyConsole.PrintConsoleWithColor("\n\tLoading...", ConsoleColor.DarkCyan);
                
                PageFinished?.Invoke(Pages.FirstOrDefault(e => e.PageName == keyFromPages));
            }
        }
    }
}
