namespace SecondConsoleApp1;

public class Student
{
    public string Name;
    public int Age;
    public string Course;
    public string StudentId;
    public DateTime CreatedAt;

    // Method to generate Student ID
    public void GenerateStudentId()
    {
        Random rand = new Random();
        int number = rand.Next(1000, 9999);
        StudentId = $"STD/{number}";
    }

    // Method to set created date
    public void SetCreatedAt()
    {
        CreatedAt = DateTime.Now;
    }

    // Method to display student info
    public void DisplayStudentInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Course: {Course}");
        Console.WriteLine($"Student ID: {StudentId}");
        Console.WriteLine($"Created At: {CreatedAt}");
        Console.WriteLine("---------------------------");
    }
}