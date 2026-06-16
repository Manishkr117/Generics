using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            bool result = calculator.AreEqual<int>(5, 9); // true
            Console.WriteLine(result); // Output: True


             result = calculator.AreEqual<string>("MK", "Cat"); // true
            Console.WriteLine(result); // Output: True


            Comparision<string> comparision = new Comparision<string>();
            result = comparision.AreEqual("MK", "Cat"); // true
            Console.WriteLine(result); // Output: True


            Comparision<int> compare = new Comparision<int>();
            result = compare.AreEqual(5, 9); // true
            Console.WriteLine(result); // Output: True
            Console.ReadLine();
        }
    }
}
