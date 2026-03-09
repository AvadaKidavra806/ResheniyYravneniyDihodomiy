using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using NCalc;

namespace ConsoleApp1_26
{
    internal class Program
    {
        static void Main()
        {
            /*NCalc.Expression*/ void VvodFunction ()
            {
                Console.Write("Введите функцию: ");
                string ga = Console.ReadLine();
                var expression = new NCalc.Expression(ga, ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                if (expression.HasErrors())
                {
                    Console.WriteLine("В функции ошибка!");
                    return;
                }
                var parameters = expression.GetParameterNames(); //получение названия параметров в виде list
                                                                 // Console.WriteLine(string.Join(", ", parameters)); //вывод аргументов
           
            Console.WriteLine(function);
           // NCalc.*/
           //Expression expression = new Expression();
            /*var expression = new NCalc.Expression(Console.ReadLine());
            expression.Parameters["x"] = 2;
            expression.Parameters["y"] = 1;
            expression.Parameters["z"] = 3; 

                if (parameters.Count == 0)
                {
                    Console.WriteLine("Введеная \"функция\" не содержит аргументов, пожтому не является функцией");
                    return;
                }
                if (parameters.Count != 1) // отработка на несколько аргументов
                {
                    Console.WriteLine("Введена функция с несколькими аргументами, такую не вычисляем! ");
                    return;
                }
                /*for (int i = 0; i < parameters.Count; i++) //запрос значения каждого аргумента
                {
                    Console.Write($"Введите аргумент {parameters[i]}: ");
                    expression.Parameters[parameters[i]] = Console.ReadLine();
                }*/
                //Console.WriteLine("Значение функции: " + expression.Evaluate()); //вывод значения функции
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
                Console.WriteLine($"Функция: {expression}, точность: {Epsilon}"); //в коммент
            }
            //VvodFunction();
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
           bool[] PoputkaPreobrazovatvDouble (in string [] s, in int i1, int j1, /*out bool[] d1*/)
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
            void d ()
            {
                
                while (true)
                {
                    gh();
                    void gh ()
                    {
                        Console.Write("Введите пример ");
                        var g = new NCalc.Expression(Console.ReadLine(), ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                        if (g.HasErrors())
                        {
                            Console.WriteLine("Ошибка в функции!");
                            return;
                        }
                        // if (NCalcException)
                        //Console.WriteLine("Ответ: " + g.Evaluate());
                       // double t;
                        //double.TryParse(g.Evaluate(), out t);
                       // if (!double.IsInfinity((double)g.Evaluate()) || double.IsNaN((double)g.Evaluate()))
                        if (!double.Equals(g.Evaluate(), double.NaN) || double.Equals (g.Evaluate(), double.NegativeInfinity) || double.Equals(g.Evaluate(), double.PositiveInfinity))
                        {
                            Console.WriteLine("Условие выполняется!");
                            Console.WriteLine("Функция : " + g.Evaluate());
                        }
                        else
                            Console.WriteLine("Ограничения!");
                    }
                }
            }
             d();
            

            Console.WriteLine("Конец программы ");
            Console.ReadLine();
        }
    }
}
