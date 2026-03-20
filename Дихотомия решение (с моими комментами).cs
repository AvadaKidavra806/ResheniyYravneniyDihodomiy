using NCalc;
using NCalc.Domain;
using NCalc.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
                                    
namespace ConsoleApp1_26
{
    internal class Program
    {
        static void Main()
        {
           // while (true)
                qwerty();
            void qwerty()
            {
                //Дихотомия.Дихотомия фыа = new Дихотомия.Дихотомия(); фыа.Решение();
                int granica = 0; //= -100;
                NCalc.Expression expression = null;
                List<string> parameters = new List<string>();
                List<double> korni = new List<double>();
                int Epsilon = 0;
                double fd;
                byte h = 0;
                void vvodf()
                {
                    Console.Write("Введите функцию. y = ");
                    bool outexpression = true;
                    while (outexpression)
                    {
                        Parameters();
                    }
                    void Parameters()
                    {
                        expression = new NCalc.Expression(Console.ReadLine(), ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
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
                        if ((expression.Evaluate() is bool)) //еще както надо прописать ограничения на ввод данных с зпт вместо тчк
                        {
                            Console.Write("Тип функции is bool. Введите функцию еще раз ");
                            return;
                        }
                        outexpression = false;
                    }
                    Console.Write("Введите точность (кол-во знаков после зпт) "); //переписать все ограничения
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
                    NahoshdenieOtrezkovIzolyciy(i+1, -(i*(-1)-100));
                    NahoshdenieOtrezkovIzolyciy(i * (-1) - 100 + 1, -i + 1);
                    void NahoshdenieOtrezkovIzolyciy(int x1, int fgh)
                    {
                        //Console.WriteLine($"Внутрри нахотиз. От {x1} до {fgh}");
                        while (x1 < fgh)
                        {
                            int x = x1 - 1;
                            y1(x, out bool yui, out double j);
                            y1(x1, out bool yui1, out double j1);
                            //Console.WriteLine($"Внутри внутри x: {x}\ty(x) {y(x)}");
                            //Console.WriteLine($"Внутри внутри x1: {x1}\ty(x) {y(x1)}");
                            if (j == 0 || j1 == 0) //целые корни  //не работает из-за парного взятия х по оси || мб и работает после добавления х1++
                            {
                                if (j == 0)
                                {
                                    //if (!korni.Exists(g => g == x))
                                        korni.Add(x);
                                }
                                else
                                {
                                    //if (!korni.Exists(g => g == x1))
                                        korni.Add(x1);
                                }
                                //x1++;
                            }
                            else if (yui == false && yui1 == true) //значение функции при х-1 не сущ и при х сущ (ln(x) при х-1=0 и х=1)
                            {
                                //Console.WriteLine("На отрезке от несущ фх до сущ фх");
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
                                /*Console.WriteLine($"Значение функции при х = {i}: "+expression.Evaluate());*/
                                //i++;
                            }
                            //else
                            x1++;
                        }
                    }
                    void NahoshdenieKorney(double x, double x1)
                    {
                        // double x = 0;
                        double xsr, /*x1 = x + 1, */ del;
                        //Console.WriteLine($"x нижний: {x} \t y(x): {y(x)}\nx1 верхний: {x1} \t y(x1): {y(x1)}");
                        do
                        {
                            xsr = (x + x1) / 2.0;
                            //Console.WriteLine("Начало цикла " + xsr);
                            if (Math.Sign(y(xsr)) * Math.Sign(y(x)) < 0)  //от нижней границы до среднего
                            {
                                del = Math.Abs(xsr - x);
                                x1 = xsr;
                                //Console.WriteLine($"От низа до среднего, значение y(xsr): {y(xsr)}\t xsr: "+xsr);
                            }
                            else //от середины до верхней границы
                            {
                                del = Math.Abs(x1 - xsr);
                                x = xsr;
                                //Console.WriteLine($"От среднего до верха, значение y(xsr): {y(xsr)}\t xsr: " + xsr);
                            }
                            //Console.WriteLine("Конец цикла. del = " + del);
                            //Console.WriteLine("Конец цикла");

                        }
                        while ((Math.Pow(10, -Epsilon) * 2) < del);
                        //Console.WriteLine("del: " + del);
                       // if (!korni.Exists(g => g == xsr))
                            korni.Add(Math.Round(xsr, Epsilon + 1));
                        //Console.WriteLine($"{h1+1}-й корень с точностью {Epsilon} знаков после зпт: " +);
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
                       // Console.WriteLine($"Знач функции при х ({x}): " + j + " " + d);
                    }
                    void y2(double x, double x1)
                    {
                        //Console.WriteLine("В нужном месте2. " + x);
                        bool yui;
                        do
                        {
                            x += fd;
                            y1(x, out yui, out double j);
                            //Console.WriteLine("Круг комплит " + x);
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
                        //Console.WriteLine("В нужном месте21. " + x);
                        bool yui;
                        
                        do
                        {
                            x1 -= fd;
                            y1(x1, out yui, out double j);
                            //Console.WriteLine("Круг комплит " + x);
                        }
                        while (x < x1 && !yui);
                        if (yui)
                        {
                            NahoshdenieKorney(x, x1);
                            h++;
                        }
                    }
                }
                //dihotomiy(granica);

                vvodf();
                do
                {
                    granica -= 100;
                    dihotomiy(granica);
                    //Console.Write("Все ли корни были найдены? Для дальнейшего поиска корней нажмите y ");
                    for (int i = 0; i < korni.Count; i++)
                    {
                        if (korni[i] % 1 == 0)
                            Console.WriteLine($"{i + 1}-й корень целочисленный: " + korni[i]);
                        else
                            Console.WriteLine($"{i + 1}-й корень с точностью {Epsilon} знаков после зпт: " + korni[i]);
                    }
                    Console.Write($"Были найдены все корни на промежутке ({granica} ; {-granica}). Для дальнейшего расширения отрезка поиска корней нажмите y\n");
                }
                while (Console.ReadKey(true).Key == ConsoleKey.Y);

                Console.Write("Для завершения программы нажмите Enter ");
                Console.ReadLine();
                //===========================================================i
                //
                //фикс с отрезком от 0 до 1 и тп *
                //убрать целые корни *
                //убрать лишние вычисления при дополнении отрезка *
                //прописать для завершения программы ... в выборе y *
                //с эпсилон разобраться до конца
                //можно отсечь целые корни в условии нахождение отрезков изоляции корней прописать, что при y(i) или y(i1) равны 0, то корень i b and i1 соответсвенно *
                //разделить y1()
                //несколькл равных корней * 
                //на концах промежутков (-200;-100) (-100;0) может быть ситуация, что -100 функция не определена, а на промежутке (-100;-101) лежит корень
                //несколько целочисленных корней не всегда выводит, часто один корень съедает
                //
                //==================================================================
                //x**4 + 2 * x **3 - x -1
                //5 * x - 6 * ln (x) - 7
                // sin(x)+2*x**2-5
                //2 * x + 4 * x ** 2 +5
                //2*ln(x)+2*x-3
                //0,45497
                //2,49915 
                ///-----------
                //-4,9988 sqrt
                //4,9913
                //---------------
                // -4,899 ln
                //4,899
                /* список вопросов:
                есть ли в NCalc отработка деления на 0 и тп?
                Как достать из работы библиотеки исключение делить на 0 нельзя
                Можно ли сравнить результат вычисления функции с "не число"?
                Какие ограничения по ОДЗ? (до куда проверять значения функций)
                Как лучше рассказать пользователю о способах ввода? (перед вводом функции в консоли или другим способом)
                что лучше: хранить аргумент и заново вычислять функцию или хранить значения и функции и аргумента?

                 */
            }
        }
    }
}
