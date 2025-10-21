using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int x = int.Parse(Console.ReadLine());
            // int y = int.Parse(Console.ReadLine());
            // int result = x / y;
            // Console.WriteLine($"Результат {y}");
            // Console.WriteLine($"Конец программы");

            // try
            // {
            //     int x = int.Parse(Console.ReadLine());
            //     int y = int.Parse(Console.ReadLine());
            //     int result = x / y;
            //     Console.WriteLine($"Результат {y}");
            // }
            // catch (DivideByZeroException ex)
            // {
            //     Console.WriteLine($"Ошибка: {ex.Message}");
            // } catch (FormatException ex)
            // {
            //     Console.WriteLine($"Ошибка: {ex.Message}");
            // } catch (Exception ex)
            // {
            //     Console.WriteLine($"Ошибка: {ex.Message}");
            // }
            // finally
            // {
            //     Console.WriteLine("Продолжение...");
            // }
            // Console.WriteLine($"Конец программы");


            // try
            // {
            //     Console.Write("Введите первое число: ");
            //     double number1 = double.Parse(Console.ReadLine());
            //     Console.Write("Введите второе число: ");
            //     double number2 = double.Parse(Console.ReadLine());
            //     Console.Write("Введите операцию (+, -, *, /): ");
            //     string? operation = Console.ReadLine();
            //     double result = 0;
            //     switch (operation)
            //     {
            //         case "+": result = number1 + number2; break;
            //         case "-": result = number1 - number2; break;
            //         case "*": result = number1 * number2; break;
            //         case "/":
            //             if (number2 == 0)
            //                 throw new DivideByZeroException("Делить на ноль нельзя");
            //             result = number1 / number2; 
            //             break;
            //         default:
            //             Console.WriteLine("Неизваестная операция!");
            //             return;
            //     }
            // }
            // catch (FormatException ex)
            // {
            //     Console.WriteLine($"{ex.Message}");
            // }
            // catch (DivideByZeroException ex)
            // {
            //     Console.WriteLine($"{ex.Message}");
            // }
            // catch (Exception ex)
            // {
            //     Console.WriteLine($"{ex.Message}");
            // }
            // finally
            // {
            //     Console.WriteLine("Работа калькулятора завершена");
            // }


            // int number = 12;
            // Console.WriteLine(number.ToString());
            // Console.WriteLine(number.GetType());
            // bool boolean = true;
            // Console.WriteLine(boolean.ToString());
            // DateTime now = DateTime.Now;
            // Console.WriteLine(now.ToString());
            // object me = new();
            // Console.WriteLine(me.ToString());


            // int age = int.Parse("27");
            // DateTime birthday = DateTime.Parse("4 July 1980");
            // Console.WriteLine($"I was born {age} years ago");
            // Console.WriteLine($"My birthday is {birthday}.");
            // Console.WriteLine($"My birthday is {birthday:D}");


            // string input = Console.ReadLine();
            // if (int.TryParse(input, out int result))
            // {
            //     Console.WriteLine(result);
            // }
            // else
            // {
            //     Console.WriteLine("Некорреткный результат");
            // }


            // checked
            // {
            //     byte x = byte.MaxValue - 1;
            //     Console.WriteLine(x);
            //     x++;
            //     Console.WriteLine(x);
            //     x++;
            //     Console.WriteLine(x);
            //     x++;
            //     Console.WriteLine(x);
            // }


            // double Add(double a, double b)
            // {
            //     return a * b;
            // }
            // double a = 4.5;
            // double b = 5.7;
            // Console.WriteLine(Add(a, b));


            Console.WriteLine("Введите сумму: ");
            string? amount = Console.ReadLine();
            try
            {
                decimal amountValue = decimal.Parse(amount);
            }
            catch (FormatException) when (amount.Contains("$"))
            {
                Console.WriteLine("В суммах нельзя использовать знак доллара!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Сумма должна содержать только цифры!");
            }
        }
    }
}
    

