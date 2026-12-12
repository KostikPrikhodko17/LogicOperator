using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Main(string[] argg)
        {
            Console.WriteLine("Оперции сравненея: > < >= <= != == || &&");

            int value = 10;
            Console.WriteLine("Введите число: ");
            int value2 = Convert.ToInt32(Console.ReadLine());
            bool result = value >= value2;
            Console.WriteLine($"{value} >= {value2}? \t{result}\n");

            string str = "I love";
            string str2 = "my Mather";
            bool result2 = str == str2;
            Console.WriteLine($"{str} == {str2}? \t{result2}\n");

            byte num = 17;
            byte num2 = 3;
            bool result3 = num == num2
                           || num <= num2 && num >= num2
                           || num != num2 && num > num2 && num2 < num;
            Console.WriteLine($"{num} == {num2}? || {num} <= {num2} && {num} >= {num2}? || {num} != {num2} && {num} > {num2} && {num2} < {num}?{result3}\t\n");
        }
    }
}