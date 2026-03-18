using System;
using static System.Console;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Validation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine("Please enter your name");
            string name = ReadLine();
            while (true)
            {
                if (String.IsNullOrWhiteSpace(name)) // String is a class that contains methods but can only use it when you have "string" above like string name =... 
                {
                    WriteLine("The field for username is cannot be empty");
                    name = ReadLine();
                    continue;
                }
                
                if (name.Length < 2)
                {
                    WriteLine("name should be more than two characters long ");
                    name = ReadLine();
                    continue;
                }
            
                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                   WriteLine("name should be only alphabets no numbers");
                    name = ReadLine();
                    continue;

                }
                break;
            }
            WriteLine("Good morning "+ name);
            
        }
    }
}
