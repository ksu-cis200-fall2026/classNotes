// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;

public class Program
{
    public static void Main(string[] args)
    {
        /*
        Console.Write("Enter age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        //You are ?? years old.
        Console.WriteLine($"You are {age} years old.");
        */

        //Bob, age 20
        Person p = new Person("Bob") {Age = 25};
        p.Print();
        p.Age = -20;
        Console.WriteLine(p.Age);
    }
}


