using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTISE
{
    class Program
    {
        static void Main(string[] args)
        {
            int number = 121;
            int original = number, reverse = 0;

            while (number > 0)
            {
                int digit = number % 10;
                reverse = reverse * 10 + digit;
                number /= 10;
            }

            Console.WriteLine(original == reverse ? "Palindrome" : "Not Palindrome");
        }
    }
}
