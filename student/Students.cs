using System;

namespace Student;

public class Students
{
    // Properties
    public string name;
    public int age;
    public string studentID;
    public double score;

    // Method 1: Display student information
    public void DisplayInfo()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Student ID: " + studentID);
    }

    // Method 2: Check pass/fail status
    public void CheckStatus()
    {
        if (score >= 75)
        {
            Console.WriteLine("Passed");
        }
        else
        {
            Console.WriteLine("Failed");
        }
    }
}
