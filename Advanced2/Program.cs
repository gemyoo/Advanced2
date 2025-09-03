// Advanced Topics Assignment 2
using System;
using System.Collections;
using System.Collections.Generic;

namespace Advanced2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Reverse ArrayList in-place
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
            for (int i = 0, j = list.Count - 1; i < j; i++, j--)
            {
                var temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
            Console.WriteLine("Reversed ArrayList: ");
            foreach (var item in list) Console.Write(item + " ");
            Console.WriteLine();
            #endregion

            #region Extract even numbers from List<int>
            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            List<int> evens = nums.FindAll(x => x % 2 == 0);
            Console.WriteLine("Even numbers: " + string.Join(", ", evens));
            #endregion

            #region FixedSizeList<T> Example
            FixedSizeList<int> fixedList = new FixedSizeList<int>(3);
            fixedList.Add(10);
            fixedList.Add(20);
            fixedList.Add(30);
            Console.WriteLine("FixedSizeList contents:");
            for (int i = 0; i < fixedList.Count; i++)
            {
                Console.WriteLine(fixedList.Get(i));
            }
            #endregion

            #region Count numbers greater than X
            int X = 5;
            int countGreater = nums.FindAll(n => n > X).Count;
            Console.WriteLine($"Numbers greater than {X}: {countGreater}");
            #endregion

            #region Check Palindrome array
            int[] arr = { 1, 2, 3, 2, 1 };
            bool isPalindrome = true;
            for (int i = 0, j = arr.Length - 1; i < j; i++, j--)
            {
                if (arr[i] != arr[j]) { isPalindrome = false; break; }
            }
            Console.WriteLine("Is palindrome? " + isPalindrome);
            #endregion

            #region Remove duplicates from array
            int[] arrWithDup = { 1, 2, 2, 3, 4, 4, 5 };
            List<int> noDup = new List<int>();
            foreach (var n in arrWithDup)
            {
                if (!noDup.Contains(n))
                    noDup.Add(n);
            }
            Console.WriteLine("Array without duplicates: " + string.Join(", ", noDup));
            #endregion

            #region Remove odd numbers from ArrayList
            ArrayList arrList = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            for (int i = arrList.Count - 1; i >= 0; i--)
            {
                if ((int)arrList[i] % 2 != 0)
                    arrList.RemoveAt(i);
            }
            Console.WriteLine("ArrayList without odd numbers:");
            foreach (var item in arrList) Console.Write(item + " ");
            Console.WriteLine();
            #endregion
        }
    }

    public class FixedSizeList<T>
    {
        private T[] items;
        private int count;

        public FixedSizeList(int capacity)
        {
            items = new T[capacity];
            count = 0;
        }

        public int Count => count;
        public int Capacity => items.Length;

        public void Add(T item)
        {
            if (count >= Capacity)
                throw new InvalidOperationException("List is full");
            items[count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();
            return items[index];
        }
    }
}
