// Author: Jashan
// Program: Grade Calculator using OOP, Functions, Exception Handling, Switch
// Date: 2025
// Description: Accepts 4 subject marks, calculates average, determines grade, and prints remarks.

using System;

namespace GradeCalculatorApp
{
    // CLASS IMPLEMENTATION
    class GradeCalculator
    {
        // Function to calculate average of four subjects
        public double CalculateAverage(double maths, double physics, double chemistry, double cs)
        {
            return (maths + physics + chemistry + cs) / 4.0;
        }

        // Function to calculate grade from average
        public char CalculateGrade(double average)
        {
            if (average >= 80)
                return 'A';
            else if (average >= 70)
                return 'B';
            else if (average >= 60)
                return 'C';
            else if (average >= 50)
                return 'D';
            else
                return 'F';
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create object of class
            GradeCalculator gc = new GradeCalculator();

            try
            {
                // INPUT SECTION
                Console.Write("Enter Maths marks: ");
                double maths = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Physics marks: ");
                double physics = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Chemistry marks: ");
                double chemistry = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Computer Science marks: ");
                double cs = Convert.ToDouble(Console.ReadLine());

                // CALCULATE AVERAGE
                double average = gc.CalculateAverage(maths, physics, chemistry, cs);
                Console.WriteLine("\nAverage Marks: " + average);

                // CALCULATE GRADE
                char grade = gc.CalculateGrade(average);
                Console.WriteLine("Your Grade: " + grade);

                // SWITCH FOR REMARKS
                switch (grade)
                {
                    case 'A':
                        Console.WriteLine("Excellent! Your grade is A");
                        break;

                    case 'B':
                        Console.WriteLine("Good! Your grade is B");
                        break;

                    case 'C':
                        Console.WriteLine("Satisfactory. Your grade is C");
                        break;

                    case 'D':
                        Console.WriteLine("Pass. Your grade is D");
                        break;

                    case 'F':
                        Console.WriteLine("Fail. Your grade is F");
                        break;
                }
            }
            catch (Exception ex)
            {
                // EXCEPTION HANDLING
                Console.WriteLine("\nError: Please enter numbers only! " + ex.Message);
            }

            Console.WriteLine("\nProgram Finished.");
        }
    }
}
