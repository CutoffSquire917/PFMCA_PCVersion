using System.Data;
using System.Text;

namespace ConsoleApplication
{
    public class MyConsole
    {
        static MyConsole()
        {
            Console.OutputEncoding = Encoding.UTF8;
        }

        public enum Commands {
            Exit,
            Next,
            Previous,
            Create,
            Update,
            Remove,
            Confirm
        }

        public static string? ListMenuToConsole(List<string> menuListItems, string? title = null, string? subtext = null, bool isBook = false)
        {
            Console.CursorVisible = false;
            int Index = 0;
            var menuItems = new List<string>(menuListItems);
            if (isBook)
            {
                menuItems.Add(Commands.Next.ToString());
                menuItems.Add(Commands.Previous.ToString());
            }
            menuItems.Add(Commands.Exit.ToString());
            var ItemsCount = menuItems.Count;
            
            while (true)
            {
                Console.Clear();
                if (title is not null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n\t{0}\n", title);
                    Console.ResetColor();
                }

                if (subtext is not null)
                    Console.WriteLine(subtext);

                for (int i = 0; i < ItemsCount; i++)
                {
                    if (menuItems[i] == Commands.Exit.ToString() && i == Index)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("\u2022 {0} ", menuItems[i]);
                        Console.ResetColor();
                        continue;
                    }
                    else if (i == Index)
                    {
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.WriteLine(" \u2022  {0} ", menuItems[i]);
                        Console.ResetColor();
                        continue;
                    }   

                    Console.WriteLine("\u2022 {0} ", menuItems[i]);
                } 

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("(use \u2B05 \u2B07\u2B06\u2B95 )");
                Console.ResetColor();

                var key = Console.ReadKey();
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (Index <= 0)
                            Index = ItemsCount - 1;
                        else
                            Index--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (Index >= ItemsCount - 1)
                            Index = 0;
                        else
                            Index++;
                        break;
                    case ConsoleKey.Enter:
                        Console.Clear();
                        Console.CursorVisible = true;
                        return menuItems[Index];
                }

            }
            
        }

        public static void PrintConsoleWithColor(string message, ConsoleColor consoleColor)
        {
            Console.ForegroundColor = consoleColor;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
