using System;

namespace Student
{
    class Program
    {
        static void Main(string[] args)
        {
            // Student 1
            Students s1 = new Students();
            s1.name = "Azzura Nindya Putri";
            s1.age = 18;
            s1.studentID = "25.61.0295";
            s1.score = 85;

            s1.DisplayInfo();
            s1.CheckStatus();

            Console.WriteLine();

            // Student 2
            Students s2 = new Students();
            s2.name = "Budi";
            s2.age = 21;
            s2.studentID = "S002";
            s2.score = 60;

            s2.DisplayInfo();
            s2.CheckStatus();
        }
    }
}