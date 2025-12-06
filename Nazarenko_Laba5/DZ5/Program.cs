using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // zad 1
            //1) Ничего
            //2) void ShowWelcomeMessage()
            //3) Метод вызывает ошибку компиляции
            //4) void PrintNumber(int number)
            //5) PrintMessage('Hello, World!'),

            //zad2
            //void GreetUser(string name)
            //{
            //    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            //}

            //zad3
            //int AddNumbers(int a, int b)
            //{
            //    return a + b;
            //}

            //zad4
            //bool IsEven(int number)
            //{
            //    return number % 2 == 0;
            //}

            //zad5
            //int[] numbers = { 1, 5, 3, 9, 2 };
            //Console.Write(FindMax(numbers));

            //int FindMax(int[] numbers)
            //{
            //    int max = numbers[0];
            //    foreach (int number in numbers)
            //    {
            //        if (number > max) max = number;
            //    }
            //    return max;
            //}

            //zad6
            //double ConvertCelsiusToFahrenheit(double celsius)
            //{
            //    return celsius * 9 / 5 + 32;
            //}

            //zad7
            //int CountVowels(string text)
            //{
            //    int count = 0;
            //    string sogl = "aeiouAEIOU";

            //    for (int i = 0; i < text.Length; i++)
            //    {
            //        if (sogl.Contains(text[i]))
            //        {
            //            count++;
            //        }
            //    }

            //    return count;
            //}

            //zad8
            //string GeneratePassword(int length)
            //{
            //    Random random = new Random();
            //    string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            //    char[] password = new char[length];

            //    for (int i = 0; i < length; i++)
            //    {
            //        password[i] = chars[random.Next(chars.Length)];
            //    }

            //    return new string(password);
            //}

            //zad9
            //bool IsPalindrome(string text)
            //{
            //    for (int i = 0; i < text.Length / 2; i++)
            //        if (text[i] == text[text.Length - 1 - i])
            //            return true;
            //    return false;
            //}

            //zad10
            //string ReverseArray(string text)
            //{
            //    return new string(text.Reverse().ToArray());
            //}

            //zad11
            //double Plus(double x, double y) => x + y;
            //double Minus(double x, double y) => x - y;
            //double Delenie(double x, double y) => x / y;
            //double Umnozenie(double x, double y) => x * y;
            //void Calculate()
            //{


            //    Console.Write("Сложение(1)\nВычитание(2)\nДеление(3)\nУмножение(4)\nВыбери действие:");
            //    int a = Convert.ToInt32(Console.ReadLine());
            //    Console.Write("Введите первое число: ");
            //    double x = Convert.ToDouble(Console.ReadLine());
            //    Console.Write("Введите второе число: ");
            //    double y = Convert.ToDouble(Console.ReadLine());

            //    switch (a)
            //    {
            //        case 1:
            //            Console.WriteLine($"Результат: {Plus(x, y)}");
            //            break;
            //        case 2:
            //            Console.WriteLine($"Результат: {Minus(x, y)}");
            //            break;
            //        case 3:
            //            Console.WriteLine($"Результат: {Delenie(x, y)}");
            //            break;
            //        case 4:
            //            Console.WriteLine($"Результат: {Umnozenie(x, y)}");
            //            break;
            //        default:
            //            Console.WriteLine("Неверный выбор операции");
            //            break;
            //    }
            //}

            PrintPrimesUpTo(20);
            //zad12
            bool IsPrime(int n)
            {
                for (int i = 2; i < n; i++)
                {
                    if (n % i == 0)
                        return false;
                }
                return true;
            }

            void PrintPrimesUpTo(int n)
            {
                for (int i = 2; i <= n; i++)
                {
                    if (IsPrime(i))
                        Console.Write(i + " ");
                }
            }
        }

    }
}
