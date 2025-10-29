using System;
class Student
{
    public int rollNumber;
    public string Name;
    public float points;
}
class Program
{
    static void Main(string[] args)
    {
        Student[] student = new Student[3];
        for (int i = 0; i < 3; i++)
        {
            student[i] = new Student();
            Console.WriteLine($"enter student{i} data:");
            Console.WriteLine("Roll number:");
            student[i].rollNumber = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Name:");
            student[i].Name = Console.ReadLine();
            Console.WriteLine("Points");
            student[i].points = Convert.ToSingle(Console.ReadLine());

        }
        // sorting in decending order
        // Array.Sort(student, (a, b) => b.points.CompareTo(a.points));
        //sorting when they have same marks so they should go to rollnumber
        Array.Sort(student, (a, b) =>
        {

            int marksCompare = b.points.CompareTo(a.points);
            if (marksCompare == 0)
            {
                return
                b.rollNumber.CompareTo(a.rollNumber);
            }
            return marksCompare;

        });

        // finding average points
        float marks = 0;
        foreach (Student s in student)
        {
            marks += s.points;
        }
        float avg = marks / student.Length;

        Console.WriteLine("\nSorted Student Details (by marks):");
        Console.WriteLine("Student Details:");
        foreach (Student s in student)
        {
            Console.WriteLine($"Roll No: {s.rollNumber}, Name: {s.Name}, Marks: {s.points}");
        }

        Console.WriteLine($"\nAverage Marks: {avg}");
    }
}