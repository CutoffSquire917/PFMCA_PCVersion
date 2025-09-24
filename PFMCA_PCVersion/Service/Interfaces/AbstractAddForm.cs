using ConsoleApplication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFMCA_PCVersion.Service.Interfaces
{
    public class AbstractAddForm
    {
        public StringBuilder StringBuilder { get; set; } = new StringBuilder();

        public string? AskInput(string label)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            StringBuilder.AppendLine(label + input);
            return input == string.Empty ? null : input.ToString();
        }

        public int? AskInputInt(string label)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            StringBuilder.AppendLine(label + input);
            return !int.TryParse(input, out int resInput) ? null : resInput;
        }

        public decimal? AskInputDecimal(string label)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            StringBuilder.AppendLine(label + input);
            return !decimal.TryParse(input, out decimal resInput) ? null : resInput;
        }

        public bool Confirm(string title)
        {
            if (MyConsole.ListMenuToConsole(new List<string> {
                MyConsole.Commands.Confirm.ToString() },
                title,
                StringBuilder.ToString()) == MyConsole.Commands.Confirm.ToString())
            {
                StringBuilder.Clear();
                return true;
            }
            else
            {
                StringBuilder.Clear();
                return false;
            }
        }

    }
}
