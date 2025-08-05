// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string restart;

        do
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("     WELCOME TO THE MULTI-COURSE GRADE CALCULATOR");
            Console.WriteLine("==============================================\n");

            // Get student name
            Console.Write("Enter the student's full name: ");
            string studentName = Console.ReadLine();

            // Get number of courses
            int numberOfCourses;
            while (true)
            {
                Console.Write("Enter the number of courses: ");
                if (int.TryParse(Console.ReadLine(), out numberOfCourses) && numberOfCourses > 0)
                    break;
                else
                    Console.WriteLine("❌ Please enter a valid positive number.\n");
            }

            // Store course results
            List<string> courseNames = new List<string>();
            List<string> letterGrades = new List<string>();

            // Loop through each course
            for (int i = 1; i <= numberOfCourses; i++)
            {
                Console.Write($"\nEnter name of course #{i}: ");
                string course = Console.ReadLine();
                courseNames.Add(course);

                int grade;
                while (true)
                {
                    Console.Write($"Enter numerical grade for {course} (0 to 100): ");
                    if (int.TryParse(Console.ReadLine(), out grade) && grade >= 0 && grade <= 100)
                        break;
                    else
                        Console.WriteLine("❌ Invalid grade. Please enter a number between 0 and 100.");
                }

                // Determine letter grade
                string letter = grade switch
                {
                    >= 90 => "A",
                    >= 80 => "B",
                    >= 70 => "C",
                    >= 60 => "D",
                    _ => "F"
                };

                letterGrades.Add(letter);
            }

            // Display results
            Console.WriteLine("\n==============================================");
            Console.WriteLine($"STUDENT REPORT CARD FOR: {studentName.ToUpper()}");
            Console.WriteLine("==============================================");
            Console.WriteLine("{0,-5} {1,-25} {2}", "#", "Course", "Grade");
            Console.WriteLine("----------------------------------------------");

            for (int i = 0; i < courseNames.Count; i++)
            {
                Console.WriteLine("{0,-5} {1,-25} {2}", i + 1, courseNames[i], letterGrades[i]);
            }

            // Ask to restart
            Console.Write("\nWould you like to enter grades for another student? (y/n): ");
            restart = Console.ReadLine()?.ToLower();

        } while (restart == "y");

        Console.WriteLine("\n👋 Thank you for using the Grade Calculator. Goodbye!");
    }
}
 

