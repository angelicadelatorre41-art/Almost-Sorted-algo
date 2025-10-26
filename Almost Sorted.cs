using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'almostSorted' function below.
     *
     * The function accepts INTEGER_ARRAY arr as parameter.
     */

    public static void almostSorted(List<int> arr)
    {
    int n = arr.Count;
    List<int> sorted = new List<int>(arr);
    sorted.Sort();

    int left = -1, right = -1;
    for (int i = 0; i < n; i++)
    {
        if (arr[i] != sorted[i])
        {
            if (left == -1) left = i;
            right = i;
        }
    }

    if (left == -1)
    {
        Console.WriteLine("yes");
        return;
    }

    List<int> temp = new List<int>(arr);
    (temp[left], temp[right]) = (temp[right], temp[left]);
    if (temp.SequenceEqual(sorted))
    {
        Console.WriteLine("yes");
        Console.WriteLine($"swap {left + 1} {right + 1}");
        return;
    }

    temp = new List<int>(arr);
    temp.Reverse(left, right - left + 1);
    if (temp.SequenceEqual(sorted))
    {
        Console.WriteLine("yes");
        Console.WriteLine($"reverse {left + 1} {right + 1}");
        return;
    }

    Console.WriteLine("no");
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();

        Result.almostSorted(arr);
    }
}
