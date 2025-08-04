using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_03_Assignment
{
    public delegate T3 SortingTypesFuncDelegate<in T1, in T2, out T3>(T1 x, T2 y);

    //public delegate bool SortingTypesFuncDelegate(int x, int y);  non genaric 
    internal static class SortingAlgorithms<T>
    {
        public static void BubbleSort(T[] arr, SortingTypesFuncDelegate<T, T, bool> sortingTypesFunc)
        {
            if (arr is not null && sortingTypesFunc is not null)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int j = 0; j < arr.Length - 1 - i; j++)
                    {
                        //if (arr[j] > arr[j+1])
                        if (sortingTypesFunc.Invoke(arr[j], arr[j + 1])) // Invoke calls the function
                        {
                            Swap(ref arr[j], ref arr[j + 1]);
                        }
                    }
                }
            }
        }
        //public static void BubbleSortDesc(int[] arr)
        //{
        //    if(arr is not null)
        //    {
        //        for(int i =0;i<arr.Length;i++)
        //        {
        //            for(int j = 0; j < arr.Length - 1 - i; j++)
        //            {
        //                if (arr[j] < arr[j+1])
        //                {
        //                    Swap(ref arr[j], ref arr[j + 1]);
        //                }
        //            }
        //        }
        //    }
        //}

        private static void Swap(ref T v1, ref T v2)
        {
            T temp = v1;
            v1 = v2;
            v2 = temp;
        }
    }
}