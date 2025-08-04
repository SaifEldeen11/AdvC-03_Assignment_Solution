using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    internal static class FunctionReturnFunction
    {
        public static Action DelegateAction()
        {
            return () => Console.WriteLine("hello saif"); ;
        }
        public static Predicate<int> DelegatePred()
        {
            return x => x % 2 == 0;
        }
        public static Func<char[], string> DelegateFunc()
        {
            return x => new string(x);
        }
    }
}