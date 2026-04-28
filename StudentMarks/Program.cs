using System;
using System.Numerics;

namespace StudentMarks;

public class StudentMarks
{
    public static void Main(String[] args)
    {
        Console.Write("Enter your name ");
        String name = Console.ReadLine();

        int subject1;
        Console.Write("Enter your mark for subject 1: ");
        while (!int.TryParse(Console.ReadLine(), out subject1))
        {
            Console.WriteLine("Invalid input please enter a numeric value");
            Console.Write("Enter your mark for subject 1 again: ");
        }

        int subject2;
        Console.Write("Enter your marks for subject 2: ");
        while(!int.TryParse(Console.ReadLine(), out subject2))
        {
            Console.WriteLine("Invalid input please enter a numeric value");
            Console.Write("Enter your mark for subject 2 again: ");
        }
        
        int subject3;
        Console.Write("Enter your marks for subject 3: ");
        while(!int.TryParse(Console.ReadLine(), out subject3))
        {
            Console.WriteLine("Invalid input please enter a numeric value");
            Console.Write("Enter your mark subject 3 again: ");
        }
        int totalmarks = subject1 + subject2 + subject3;
        double average = totalmarks / 3.0;

        

        Console.WriteLine("=====Student Results=====");
        Console.WriteLine("Student name: " + name);
        Console.WriteLine("Total marks: " + totalmarks);
        Console.WriteLine("Average marks: " + average);

        if (average >= 50)
        {
           Console.WriteLine("Result: PASS");
        }
        else
        {
            Console.WriteLine("Results: FAIL");
        }
        DateTime resultdate = DateTime.Now;
        Console.WriteLine("Result issued at: " + resultdate);

    }

}