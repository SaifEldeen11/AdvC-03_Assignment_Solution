using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    internal static class BuiltInDelegate
    {
        #region Session
        public static bool CheckPositve(int x)
        {
            return x > 0;
        }
        //public static string Casting(int x)
        //{
        //    return x.ToString();
        //}
        public static void Print()
        {
            Console.WriteLine("Hello Saif ");
        }

        public static void Print(string name)
        {
            Console.WriteLine($" Hello {name}");
        }
        #endregion

    }
}