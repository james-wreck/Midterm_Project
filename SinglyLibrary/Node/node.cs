using System;

namespace SinglyLibrary
{
    public class Node
    {
        public int StudentID;
        public string Name;
        public int Age;
        public string Course;
        public int YearLevel;
        public double GPA;
        public Node Next;

        public Node(int studentID, string name, int age, string course, int yearLevel, double gpa)
        {
            StudentID = studentID;
            Name = name;
            Age = age;
            Course = course;
            YearLevel = yearLevel;
            GPA = gpa;
            Next = null;
        }
    }
}