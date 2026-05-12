using System;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Lessons
{
    class Program
    {
        static void Main(string[] args)
        {
            string userInput;
            int currentBalance = 0;
            int maxDepth = 0;
            bool isValid = true;

            Console.WriteLine("Введите строку состоящую из скобок, где ( - вход на следующий уровень, ) - выход из уровня");
            userInput = Console.ReadLine();

            for (int i = 0; i < userInput.Length; i++)
            {
                char symbol = userInput[i];

                if (symbol == '(')
                {
                    currentBalance++;

                    if (currentBalance > maxDepth)
                    {
                        maxDepth = currentBalance;
                    }
                }

                else if (symbol == ')')
                {
                    currentBalance--;

                    if (currentBalance < 0)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            if (currentBalance != 0)
            {
                isValid = false;
                Console.WriteLine("Строка некорректна");
            }

            if (isValid)
            {
                Console.WriteLine("Строка корректна");
                Console.WriteLine($"Максимальная глубина {maxDepth}");
            }
        }
    }
}