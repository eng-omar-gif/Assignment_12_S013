
using System;
using System.Collections.Generic;
using System.Linq;

class Exercise_1
{
    static void Main()
    {
        // 1. Create collection
        List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

        // 2. Print collection, Count, first and last
        Console.WriteLine("Grades: " + string.Join(", ", grades));
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First Grade: " + grades.First());
        Console.WriteLine("Last Grade: " + grades.Last());

        // 3. Sort ascending
        grades.Sort();
        Console.WriteLine("\nSorted Grades: " + string.Join(", ", grades));

        // 4. First grade above 90
        int firstAbove90 = grades.First(g => g > 90);
        Console.WriteLine("First Grade Above 90: " + firstAbove90);

        // 5. All grades below 75
        List<int> failingGrades = grades.Where(g => g < 75).ToList();
        Console.WriteLine("Failing Grades: " + string.Join(", ", failingGrades));

        // 6. Remove all failing grades
        grades.RemoveAll(g => g < 75);
        Console.WriteLine("After Removing Failing Grades: " + string.Join(", ", grades));

        // 7. Check if any grade equals 100
        Console.WriteLine("Has Grade 100: " + grades.Any(g => g == 100));

        // 8. Convert grades to List<string>
        List<string> gradeMessages = grades.Select(g => "Grade: " + g) .ToList();

        Console.WriteLine("Grade Messages:");
        foreach (string message in gradeMessages)
        {
            Console.WriteLine(message);
        }
    }
}
