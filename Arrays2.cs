using System;
class Student
{
    public int rollNumber;
    public string name;
    public float points;
}
class Program
{
    static void Main(string[] args)
    {
        Student[] student = new Student[3];
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"enter student{i} data:");
            Console.WriteLine("Roll number:");
            student[i].rollNumber = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Name:");
            student[i].name = Console.ReadLine();
            Console.WriteLine("Points");
            student[i].points = Convert.ToSingle(Console.ReadLine());

        }
        Console.WriteLine("Student Details:"); 
        for(int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Student {i}: {student[i].rollNumber} {student[i].name} {student[i].points}");
        }
    }
}