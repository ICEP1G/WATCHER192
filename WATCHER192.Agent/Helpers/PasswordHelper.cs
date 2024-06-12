using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WATCHER192.Agent.Exceptions;

namespace WATCHER192.Agent.Helpers
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Add an asterisk '*' for each character entered by the user
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string EnterPassword(string message)
        {
            // Write the message passed by the calling service
            Console.WriteLine(message);

            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                // Backspace Should Not Work
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else
                {
                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        // Remove the last character from the "password" and the last asterisk from the console
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
            }
            // Stops Receving Keys Once Enter is Pressed
            while (key.Key != ConsoleKey.Enter);
            Console.Write("\n");

            return password;
        }

    }
}
