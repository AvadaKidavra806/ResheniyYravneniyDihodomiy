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
            /*Console.Write("Введите функцию ");
            string function = new Expression ("2 * 5 + 3");
            //Debug.Assert(17 == function.Evaluate());
           
            Console.WriteLine(function);
           // NCalc.*/
           //Expression expression = new Expression();
            /*var expression = new NCalc.Expression(Console.ReadLine());
            expression.Parameters["x"] = 2;
            expression.Parameters["y"] = 1;
            expression.Parameters["z"] = 3; 

            Console.WriteLine(expression.Evaluate());
            */
            //====================================
            Console.Write("Введите функцию: ");
            var expression = new NCalc.Expression(Console.ReadLine());
            Console.Write("Введите кол-во корней: ");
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
            // Console.WriteLine(expression.Evaluate());
            Console.WriteLine("Конец программы ");
            Console.ReadLine();
        }
    }
}
