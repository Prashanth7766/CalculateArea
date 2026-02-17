// See https://aka.ms/new-console-template for more information

using CalculateArea;
using System;

class Program
{ 
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the length");
        int Length = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the breadth");
        int Breadth = int.Parse(Console.ReadLine());

        Area area = new Area();

        area.length = Length;
        area.breadth = Breadth;

        Console.WriteLine(area.GetArea());
    }
}

