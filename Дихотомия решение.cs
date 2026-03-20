using NCalc;
using NCalc.Domain;
using NCalc.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1_26
{
    internal class Program
    {
        static void Main()
        {
            DihotomiyReshenie dihotomiyReshenie = new DihotomiyReshenie(); dihotomiyReshenie.Reshenie();
        }
    }
    internal class DihotomiyReshenie
    {
        public void Reshenie()
        {
            int granica = 0;
            NCalc.Expression expression = null;
            List<string> parameters = new List<string>();
            List<double> korni = new List<double>();
            int Epsilon = 0;
            double fd;
            byte h = 0;
            void vvodf()
            {
                Console.WriteLine("При вводе тригонометрических и логарифмических аргумент записывать в скобках ()" +
                    "\nДля возведения в степень использовать **" +
                    "\nДля модуля использовать конструкцию abs()" +
                    "\nВ качестве переменных можно использовать только английские буквы");
                Console.Write("Введите функцию. 0 = ");
                bool outexpression = true;
                while (outexpression)
                {
                    Parameters();
                }
                void Parameters()
                {
                    expression = new NCalc.Expression(Console.ReadLine().Replace(",", "."), ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                    if (expression.HasErrors())
                    {
                        Console.Write("Ошибка в функции! Введите функцию еще раз ");
                        return;
                    }
                    parameters = expression.GetParameterNames();
                    if (parameters.Count == 0)
                    {
                        Console.Write("Введенная \"функция\" не содержит аргументов, поэтому не является функцией. Введите функцию еще раз ");
                        return;
                    }
                    if (parameters.Count != 1) // отработка на несколько аргументов
                    {
                        Console.Write("Введена функция с несколькими аргументами, такую не вычисляем! Введите функцию еще раз ");
                        return;
                    }
                    expression.Parameters[parameters[0]] = 1;
                    if (expression.Evaluate() is bool)
                    {
                        Console.Write("Ошибка в функции! Введите функцию еще раз1 ");
                        return;
                    }
                    outexpression = false;
                }
                Console.WriteLine("Полученный ответ будет получен на 1 цифру больше, чем заданная точность.\nДля получения оканчательного ответа необходимо будету самостоятельно округлить число до необходимой точности");
                Console.Write("Введите точность (кол-во знаков после зпт) ");
                bool outEpsilon = true;
                while (outEpsilon)
                {
                    if (!int.TryParse(Console.ReadLine(), out Epsilon))
                        Console.Write("Ошибка! Введите точность еще раз ");
                    else if (Epsilon > 14)
                        Console.Write("Ошибка! Макс кол-во цифр, которое можно вычислить, после зпт 14. Введите точность еще раз ");
                    else
                        outEpsilon = false;
                }
                fd = Math.Pow(10, -(Epsilon));
            }
            void dihotomiy(int i)
            {
                NahoshdenieOtrezkovIzolyciy(i + 1, -(i * (-1) - 100));
                NahoshdenieOtrezkovIzolyciy(i * (-1) - 100 + 1, -i + 1);
                void NahoshdenieOtrezkovIzolyciy(int x1, int fgh)
                {
                    while (x1 < fgh)
                    {
                        int x = x1 - 1;
                        y1(x, out bool yui, out double j);
                        y1(x1, out bool yui1, out double j1);
                        if (j == 0 || j1 == 0) //целые корни 
                        {
                            if (j == 0)
                            {
                                korni.Add(x);
                            }
                            else
                            {
                                korni.Add(x1);
                            }
                        }
                        else if (yui == false && yui1 == true) //значение функции при х-1 не сущ и при х сущ (ln(x) при х-1=0 и х=1)
                        {
                            y2(x, x1);
                        }
                        else if (yui1 == false && yui == true) //тоже самое, но если ошраничение после области определения
                        {
                            y21(x, x1);
                        }
                        else if (yui1 && yui)
                        {
                            if (Math.Sign(j1) * Math.Sign(j) < 0)
                            {
                                NahoshdenieKorney(x, x1);
                                h++;
                            }
                        }
                        x1++;
                    }
                }
                void NahoshdenieKorney(double x, double x1)
                {
                    double xsr, del;
                    do
                    {
                        xsr = (x + x1) / 2.0;
                        if (Math.Sign(y(xsr)) * Math.Sign(y(x)) < 0)  //от нижней границы до среднего
                        {
                            del = Math.Abs(xsr - x);
                            x1 = xsr;
                        }
                        else //от середины до верхней границы
                        {
                            del = Math.Abs(x1 - xsr);
                            x = xsr;
                        }
                    }
                    while ((Math.Pow(10, -Epsilon) * 2) < del);
                    korni.Add(Math.Round(xsr, Epsilon + 1));
                }
                double y(double x)
                {
                    expression.Parameters[parameters[0]] = x;
                    return (double)expression.Evaluate();
                }
                void y1(double x, out bool yui, out double j)
                {
                    j = y(x);
                    if (!(double.Equals(expression.Evaluate(), double.NaN) ||
                            double.Equals(expression.Evaluate(), double.NegativeInfinity) ||
                            double.Equals(expression.Evaluate(), double.PositiveInfinity)))
                        yui = true;
                    else
                        yui = false;
                }
                void y2(double x, double x1)
                {
                    bool yui;
                    do
                    {
                        x += fd;
                        y1(x, out yui, out double j);
                    }
                    while (x < x1 && !yui);
                    if (yui)
                    {
                        NahoshdenieKorney(x, x1);
                        h++;
                    }
                }
                void y21(double x, double x1)
                {
                    bool yui;

                    do
                    {
                        x1 -= fd;
                        y1(x1, out yui, out double j);
                    }
                    while (x < x1 && !yui);
                    if (yui)
                    {
                        NahoshdenieKorney(x, x1);
                        h++;
                    }
                }
            }
            vvodf();
            void vuvod ()
            {
                for (int i = 0; i < korni.Count; i++)
                {
                    if (korni[i] % 1 == 0)
                        Console.WriteLine($"{i + 1}-й корень целочисленный: " + korni[i]);
                    else
                        Console.WriteLine($"{i + 1}-й корень с точностью {Epsilon} знаков после зпт: " + korni[i]);
                }
                Console.Write($"Были найдены все корни на промежутке ({granica} ; {-granica}). Для дальнейшего расширения отрезка поиска корней нажмите Y\\N для завершения программы\n");
            }
            bool toih = true;
            do
            {
                ConsoleKey sd;
                granica -= 100;
                dihotomiy(granica);
                vuvod();
                do
                {
                    sd = Console.ReadKey(true).Key;
                }
                while (sd != ConsoleKey.Y && sd != ConsoleKey.N);
                if (sd == ConsoleKey.Y)
                    toih = true;
                else if (sd == ConsoleKey.N)
                    toih = false;
            }
            while (toih);
        }
    }
}
