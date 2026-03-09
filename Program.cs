using NCalc;
using NCalc.Domain;
using NCalc.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
                                    
namespace ConsoleApp1_26
{
    internal class Program
    {
        static void Main()
        {
            /*Console.Write("Введите кол-во корней: ");
                int Kolvokorney = 0; bool outKolvokorney = true;
                while (outKolvokorney)
                {
                    if (!int.TryParse(Console.ReadLine(), out Kolvokorney))
                        Console.Write("Ошибка! Введите кол-во корней еще раз ");
                    else if (Kolvokorney <= 0)
                        Console.Write("Кщл-во дней не может быть неположительным! Введите кол-во корней еще раз ");
                    else
                        outKolvokorney = false;
                }
                double[,] PromeshutkiIsolycii = new double[Kolvokorney, 2];
                bool d; int j; string [] gh;
                for (int i = 0; i < Kolvokorney; i++)
                {
                    d = false;
                    j = 0;
                    //if (double.TryParse(Console.ReadLine(), out ))
                    Console.Write($"Введите {i + 1}-й промежуток изоляции (через ;): ");
                    while (!d)
                    {
                        gh = Console.ReadLine().Split(new char[] { ';' });
                        PoputkaPreobrazovatvDouble(gh, i, j, out d);
                        if (!d)
                        Console.Write($"Введите {i + 1}-й промежуток изоляции еще раз (через ;): ");
                    }
                }
               bool[] PoputkaPreobrazovatvDouble (in string [] s, in int i1, int j1, out bool[] d1)
                {
                   for (int k = 0;k < 2;k++)
                   return [k]= double.TryParse(s[k], out PromeshutkiIsolycii[i1, j1]);
                }
                */
            /*void f () {
                try
                {
                    Console.WriteLine(new NCalc.Expression("(3 + 2)/0").Evaluate());
                }
                catch (NCalcParserException ex)
                {
                    Console.WriteLine("Error parsing the expression: {0}", ex.Message);
                }
                catch (NCalcEvaluationException ex)
                {
                    Console.WriteLine("Error evaluating the expression: {0}", ex.Message);
                }
                catch (NCalcException ex)
                {
                    Console.WriteLine("kf " + ex.Message);
                }
            }*/
            //f();
            //========================
            void d()
            {
                bool l;
                string s;
                do
                {
                    Console.Write("Введите функцию ");
                    s = Console.ReadLine();
                    while (s.Length == 0)
                    {
                        Console.Write("Введите функцию еще раз ");
                        s = Console.ReadLine();
                    }
                    l = s[0] != 'z';
                    if (l)
                    gh();
                    else
                        return;
                    void gh()
                    {
                        var g = new NCalc.Expression(s, ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                        if (g.HasErrors())
                        {
                            Console.WriteLine("Ошибка в функции!");
                            return;
                        }
                        var parameters = g.GetParameterNames(); //получение названия параметров в виде list
                                                                // Console.WriteLine(string.Join(", ", parameters)); //вывод аргументов
                        if (parameters.Count == 0)
                        {
                            Console.WriteLine("Введенная \"функция\" не содержит аргументов, поэтому не является функцией");
                            return;
                        }
                        if (parameters.Count != 1) // отработка на несколько аргументов
                        {
                            Console.WriteLine("Введена функция с несколькими аргументами, такую не вычисляем! ");
                            return;
                        }
                        Console.Write("Введите значение " + parameters[0] + " ");
                        g.Parameters[ parameters[0] ]= Console.ReadLine();
                        if (!(double.Equals(g.Evaluate(), double.NaN) || double.Equals(g.Evaluate(), double.NegativeInfinity) || double.Equals(g.Evaluate(), double.PositiveInfinity)))
                        {
                            Console.WriteLine("Условие выполняется!");
                            Console.WriteLine("значение \"функции\" : " + g.Evaluate());
                            Console.WriteLine("тип значения \"функции\" : " + g.Evaluate().GetType());
                        }
                        else
                            Console.WriteLine("Ограничения!");
                    }
                }
                while (true);
            }
            //d();
            void чтоб_не_мешало ()
            {
                Console.Write("Введите точность (в формате 0,##... ) ");
                double Epsilon = 0; bool outEpsilon = true;
                while (outEpsilon)
                {
                    if (!double.TryParse(Console.ReadLine(), out Epsilon))
                        Console.Write("Ошибка! Введите точность еще раз ");
                    else if (Epsilon > 0.1)
                        Console.Write("Ошибка! Неверный формат точности. Введите точность еще раз ");
                    else
                        outEpsilon = false;
                }
                Console.WriteLine($"Функция, точность: {Epsilon}"); //в коммент
            }
            void dihotomiy ()
            {
                Console.Write("Введите функцию ");
                NCalc.Expression expression = new NCalc.Expression(""); bool outexpression = true;
                while (outexpression)
                {
                    Parameters();
                }
               // Console.WriteLine("aeyrwbb: " + string.Join(", ", expression));
                void Parameters ()
                {
                    expression = new NCalc.Expression(Console.ReadLine(), ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                    if (expression.HasErrors())
                    {
                        Console.Write("Ошибка в функции! Введите функцию еще раз ");
                        return;
                    }
                    var parameters = expression.GetParameterNames(); //получение названия параметров в виде list
                                                            // Console.WriteLine(string.Join(", ", parameters)); //вывод аргументов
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
                    if ((expression.Evaluate() is bool))
                    {
                        Console.Write("Тип функции is bool. Введите функцию еще раз ");
                        return;
                    }
                    outexpression = false;
                }
                //Console.WriteLine("Значение функции " + expression.Evaluate());
                /*Console.Write("Введите точность (в формате 0,##... ) ");
                double Epsilon = 0; bool outEpsilon = true;
                while (outEpsilon)
                {
                    if (!double.TryParse(Console.ReadLine(), out Epsilon))
                        Console.Write("Ошибка! Введите точность еще раз ");
                    else if (Epsilon > 0.1)
                        Console.Write("Ошибка! Неверный формат точности. Введите точность еще раз ");
                    else
                        outEpsilon = false;
                }*/
                void NahoshdenieOtrezkovIzolyciy ()
                { 
                
                }
                void NahoshdenieKorney()
                {/*
                    double x = 0;
                    double xsr, x1 = x + 1, del;
                    do
                    {

                        xsr = (x + x1) / 2.0;
                        //Console.WriteLine("Начало цикла " + xsr);
                        if (y(xsr) * y(x) < 0) //от нижней границы до среднего
                        {
                            del = Math.Abs(xsr - x);
                            x1 = xsr;
                            //Console.WriteLine($"От низа до среднего, значение y(xsr): {y(xsr)}");
                        }
                        else //от середины до верхней границы
                        {
                            del = Math.Abs(x1 - xsr);
                            x = xsr;
                            //Console.WriteLine($"От среднего до верха, значение y(xsr): {y(xsr)}");
                        }
                        //Console.WriteLine("Конец цикла");

                    }*/
                }
            }
            dihotomiy();
           
            Console.WriteLine("Конец программы ");
            Console.ReadKey();
            //2 * x + 4 * x ** 2 +5
            //2lnx+2x-3
            //2*ln(x)+2*x-3
            /* список вопросов:
            есть ли в NCalc отработка деления на 0 и тп?
            Как достать из работы библиотеки исключение делить на 0 нельзя
            Можно ли сравнить результат вычисления функции с "не число"?
            Какие ограничения по ОДЗ? (до куда проверять значения функций)
            Как лучше рассказать пользователю о способах ввода? (перед вводом функции в консоли или другим способом)


             */
        }
    }
}
