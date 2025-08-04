// These Codes was made by Eng Saif :)
namespace AdvC_03_Assignment
{
    // Step 0. [Create Delegate]
    public delegate int StringFuncDelegate(string s);
    // new delegate , the refrence from this delegate can refere to
    // a function or more than one function [ Pointer to function ] 
    // Class Member function , static function , object member function [Non-Static]
    // But these functions must have the same signature of delegate
    // Return Type and Parameter Type and Number
    // Regardless function's Access modifier and name of it  
    public delegate bool CondtionDelegate<T>(T x);
    internal class Program
    {
        public static List<T> FindItems<T>(List<T> list, CondtionDelegate<T> condtionfunc)
        {
            List<T> ans = new List<T>();
            for (int i = 0; i < list.Count; i++)
            {
                if (condtionfunc(list[i]))
                {
                    ans.Add(list[i]);
                }
            }
            return ans;
        }
        public static List<int> FindEvenItems(List<int> list)
        {
            List<int> ans = new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0)
                {
                    ans.Add(list[i]);
                }
            }
            return ans;
        }
            static void Main(string[] args)
            {
            #region Delegate
            /* ========= Delegate ==========*/
            // 1. It is a type represent refrences to  methods with a particular Signiture ( parametars, return Type )
            // 2. Implements Functional Programming Paradime
            // 3. Implements Event - Driven Programming Paradime
            // 4. Is Written in side name space


            #region Example 01 
            // Step 01 : Create ref from delegate
            //StringFuncDelegate? stringFunc;
            //// step 02 : Inilize ref with new obj 
            //stringFunc = StringFunctions.GetCountOfUpperCaseChars;
            //stringFunc += StringFunctions.GetCountOfLowerCaseChars;
            //stringFunc -= StringFunctions.GetCountOfLowerCaseChars; // returns to one function [the warnning is as if he removes it
            //                                                        //  there might be null ]
            //// step 03: use the ref : call method
            ////int result = stringFunc.Invoke("SaIf");
            //int result = stringFunc("SaIF");
            //Console.WriteLine(result);
            #endregion

            #region Example 02 [Genaric]
            //string[] numbers = {"Mahmoude","Basha","saif","omar","hamada"};

            ////SortingTypesFuncDelegate<string> sortingTypes;
            ////sortingTypes = SortTypes.SortAsc;

            ////SortingAlgorithms.BubbleSort(numbers, sortingTypes);

            //SortingAlgorithms<string>.BubbleSort(numbers, SortTypes.SortAsc);
            //foreach (string i in numbers)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Example 03 [ non Genaric ]
            //List<int> numbers = Enumerable.Range(1, 100).ToList();

            //List<int> oddNumbers = FindItems(numbers,ConditionFunctions.CheckOdd);
            //List<int> EvenNumbers = FindItems(numbers,ConditionFunctions.CheckEven);

            //foreach (int i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Example 03 [Genarics]
            //List<string> names = ["saif", "basha", "omar"];
            //List<string> result = FindItems(names, ConditionFunctions.CheckLengthLessThan4);
            //foreach (string s in result) 
            //{
            //    Console.WriteLine(s);
            //} 
            #endregion

            #region Built-In-Delecates
            //Predicate<int> predicate01 = BuiltInDelegate.CheckPositve;  
            //bool result= predicate01(5);
            //Console.WriteLine(result);

            //Func<int, string> func = delegate (int x)
            //{
            //return x.ToString();
            //};

            //string s = func.Invoke(15);
            //Console.WriteLine(s);

            //Action action = BuiltInDelegate.Print;
            //action.Invoke();
            //action();

            //Action<string> action = BuiltInDelegate.Print;
            //action("Saif");
            #endregion

            #region Lambda Exepression
            //Predicate<int> predicate01 = x => { return x > 0; };
            //bool result = predicate01(5);
            //Console.WriteLine(result);

            //Func<int, string> func = x=>{return x.ToString();};


            //string s = func.Invoke(15);
            //Console.WriteLine(s);

            //Action action = ()=> { Console.WriteLine("hello saif"); };
            //action();

            //Action<string> action02 = (name)=> { Console.WriteLine($"hello {name}"); };
            //action02("Saif"); 
            #endregion

            #region List Finction that takes a Function as a parametar
            //List<int> numbers = new List<int>()
            //{ 1,2,3,4,5,6,7,8,9,10};
            //Console.WriteLine(numbers.Exists(x => x==7 ));
            //Console.WriteLine(numbers.Find(x => x % 2 == 0));
            //Console.WriteLine(numbers.FindLast(x => x % 2 == 0));
            //Console.WriteLine(numbers.FindIndex(x => x % 2 == 0));
            //Console.WriteLine(numbers.FindLastIndex(x => x % 2 == 0));
            //Console.WriteLine(numbers.FindAll(x => x % 2 == 0));
            //List<int> odds = numbers.FindAll(x => x % 2 == 1);
            //foreach(int i in odds)
            //{
            //Console.WriteLine(i);
            //}
            //Console.WriteLine(numbers.RemoveAll(x => x % 2 == 0));
            //Console.WriteLine(numbers.TrueForAll(x => x % 2 == 0));
            //Console.WriteLine(numbers.TrueForAll(x => x % 2 == 1));
            //Console.WriteLine(numbers.TrueForAll(x => x  > 0)); 
            #endregion

            #region Function Returns Function
            //FunctionReturnFunction.DelegateAction(); Do nothing
            //FunctionReturnFunction.DelegateAction()();
            //Action action = FunctionReturnFunction.DelegateAction();
            //action();

            //Predicate < int > predicate= FunctionReturnFunction.DelegatePred();
            //Console.WriteLine(predicate(5));
            //Console.WriteLine(predicate(6));

            //Func<char[], string> func = FunctionReturnFunction.DelegateFunc();
            //string s= func(['S','A','I','F']);
            //Console.WriteLine(s); 
            #endregion

            #endregion

            #region Part 02
            #region Test task 2 part 2
            //List<Book> books = new List<Book>
            //{
            //    new Book { Title = "Clean Code", ISBN = "978-0132350884" },
            //    new Book { Title = "The Pragmatic Programmer", ISBN = "978-0201616224" },
            //    new Book { Title = "Design Patterns", ISBN = "978-0201633610" }
            //};

            //// Test Option 1: Using BookFunctionsDelegate
            //Console.WriteLine("=== Testing ProcessBooks (User-defined delegate) ===");
            //LibiraryEngine.ProcessBooks(books, book => $"Book Title: {book.Title}");

            //// Test Option 2: Using Func<Book, Book>
            //Console.WriteLine("\n=== Testing ProcessBooksBID (Func<Book, Book>) ===");
            //LibiraryEngine.ProcessBooksBID(books, book =>
            //{
            //    book.Title = book.Title.ToUpper(); // Modify the book
            //    return book;
            //});
            #endregion
            #endregion

        }
    }
    }

