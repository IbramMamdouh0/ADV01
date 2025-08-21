using ConsoleApp_ADV01.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ADV01
{
    public class program
    {
        static void Main()
        {
            var r = new range<int>(10, 20);
            Console.WriteLine(r.isinrange(15));
            Console.WriteLine(r.isinrange(25));
            Console.WriteLine("Length: " + r.length());

            var list = new fixedlist<string>(2);
            list.add("hello");
            list.add("world");
            Console.WriteLine(list.get(1));

            var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            var evens = problem.geteven(numbers);
            Console.WriteLine(string.Join(", ", evens));

            string text = "swiss";
            Console.WriteLine(problem.firstunique(text));
        }
    }

}
