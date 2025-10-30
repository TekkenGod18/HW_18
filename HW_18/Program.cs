using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Примеры из задания:");
            string example1 = "([]{})[]";
            string example2 = "([]]";

            Console.WriteLine($"Строка \"{example1}\": {(CheckBrackets(example1) ? "корректна" : "некорректна")}");
            Console.WriteLine($"Строка \"{example2}\": {(CheckBrackets(example2) ? "корректна" : "некорректна")}");
            Console.WriteLine("\nВведите строку для проверки скобок (или нажмите Enter для выхода):");
            string input = Console.ReadLine();

            while (!string.IsNullOrEmpty(input))
            {
                Console.WriteLine($"Результат: {(CheckBrackets(input) ? "корректна" : "некорректна")}");
                input = Console.ReadLine();
            }
            Console.ReadKey();
        }
        static bool CheckBrackets(string input)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in input)
            {
                if (c == '(')
                {
                    stack.Push(')');
                }
                else if (c == '[')
                {
                    stack.Push(']');
                }
                else if (c == '{')
                {
                    stack.Push('}');
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0 || stack.Pop() != c)
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }
    }
}
