using System;

class Student
{
    public int rollNumber;
    public string Name;
    public float points;
    public int age;
}

class Program
{
    static void Main(string[] args)
    {
        Student[] students = new Student[3];

        for (int i = 0; i < students.Length; i++)
        {
            students[i] = new Student();

            Console.WriteLine($"Enter data for student {i + 1}:");
            Console.Write("Roll Number: ");
            students[i].rollNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Name: ");
            students[i].Name = Console.ReadLine();

            Console.Write("Marks: ");
            students[i].points = float.Parse(Console.ReadLine());

            Console.Write("Age: ");
            students[i].age = Convert.ToInt32(Console.ReadLine());
        }

        // Sort by marks (desc), then age (asc), then roll number (asc)
        Array.Sort(students, (a, b) =>
        {
            int markCompare = b.points.CompareTo(a.points); // Descending
            if (markCompare == 0)
            {
                int ageCompare = a.age.CompareTo(b.age); // Ascending
                if (ageCompare == 0)
                {
                    return a.rollNumber.CompareTo(b.rollNumber); // Ascending
                }
                return ageCompare;
            }
            return markCompare;
        });

        Console.WriteLine("\nSorted Student Details:");
        foreach (Student s in students)
        {
            Console.WriteLine($"Roll No: {s.rollNumber}, Name: {s.Name}, Marks: {s.points}, Age: {s.age}");
        }
    }
}