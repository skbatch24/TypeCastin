using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeCastin
{
    /*
     * Type Casting:
     * It is a process of converting from one data type to another data type.
     * 
     * When we will go for typecasting?
     * Whenever we want to assign one data type value to another
     * data type varibale we go for typecasting.
     * 
     * In C# .net will support type casting in 3 ways.
     * 1)Implicit type casting
     * 2)Explicit type casting.
     * 3)Boxing and Unboxing.
     * 
     * Implicit type casting:
     * By default C#.net will support some of the type conversion which are called as
     * Implicit type casting.
     * To implement implict type casting programmer doesnot require
     * to implement any special syntax except assignment operator.
     * 
     * 
     * 
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 10;
            long j = i;
            Console.WriteLine(j);
            char c = 'a';
            int m = c;
            Console.WriteLine(c);
            Console.WriteLine(m);


        }
    }
}
