using System;
using System.Collections.Generic;
using System.IO;

namespace StudentGradeManager
{
    class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }

        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var students = new List<Student>();

            Console.WriteLine("Student Grade Manager");
            Console.WriteLine("Enter 'done' when you have finished.");

            try
            {
                while (true)
                {
                    string? name = ReadName();

                    if (name == null)
                    {
                        break;
                    }

                    int? grade = ReadGrade();

                    if (grade == null)
                    {
                        break;
                    }

                    students.Add(new Student(name, grade.Value));
                    Console.WriteLine("Student added.\n");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Unable to read input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            ShowResults(students);
        }

        static string? ReadName()
        {
            while (true)
            {
                Console.Write("Enter student name: ");
                string? name = Console.ReadLine();

                if (name == null)
                {
                    return null;
                }

                name = name.Trim();

                if (name.Equals("done", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }

                Console.WriteLine("Name cannot be empty. Please try again.");
            }
        }

        static int? ReadGrade()
        {
            while (true)
            {
                Console.Write("Enter grade (0-100): ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return null;
                }

                if (int.TryParse(input, out int grade) && grade >= 0 && grade <= 100)
                {
                    return grade;
                }

                Console.WriteLine("Invalid grade. Enter a whole number from 0 to 100.");
            }
        }

        static void ShowResults(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students were entered.");
                return;
            }

            int total = 0;
            int highest = students[0].Grade;
            int lowest = students[0].Grade;

            Console.WriteLine("\nStudent Grades:");

            foreach (Student student in students)
            {
                Console.WriteLine($"{student.Name}: {student.Grade}");

                total += student.Grade;

                if (student.Grade > highest)
                {
                    highest = student.Grade;
                }

                if (student.Grade < lowest)
                {
                    lowest = student.Grade;
                }
            }

            double average = (double)total / students.Count;

            Console.WriteLine($"\nAverage Grade: {average:F2}");
            Console.WriteLine($"Highest Grade: {highest}");
            Console.WriteLine($"Lowest Grade: {lowest}");
        }
    }
}
