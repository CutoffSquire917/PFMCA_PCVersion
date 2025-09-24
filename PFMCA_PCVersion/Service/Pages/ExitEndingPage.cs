using PFMCA_PCVersion.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PFMCA_PCVersion.Servis.PFMCA_Service;

namespace PFMCA_PCVersion.Service.Pages
{
    public class ExitEndingPage : IPage
    {
        public event PageFinishedHandler? PageFinished;

        public string PageName { get; set; } = "Ending";

        public void RunPage()
        {
            Console.Title = PageName;
            var circle = new[] { "/", "\u2014", "\\", "|" };
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.DarkRed;
            for (int i = 0; i < 2; i++)
            {
                foreach (var c in circle)
                {
                    Console.Clear();
                    Console.WriteLine("\n\tEnding... " + c);
                    Thread.Sleep(500);
                }
            }
            Console.ResetColor();
            Console.Clear();
        }
    }
}
