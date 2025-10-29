using System;
class Program
{
    static void Main(string[] args)
    {
        int[] rollNumbers = new int[3];
        string[] names = new string[3];
        float[] points = new float[3];
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"enter student{i} data:");
            Console.Write("enter roll number:");
            rollNumbers[i] = Convert.ToInt32(Console.ReadLine());
            names[i] = Console.ReadLine();
            points[i] = Convert.ToDecimal(Console.ReadLine());
        }
        for(int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Student{i}:\n Rollnumber:{rollNumbers[i]}  Name:{names[i]}  Points:{points[i]}");
        }
    }
    
}