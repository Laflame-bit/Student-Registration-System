// Creating a Student Object from our student class.
using SecondConsoleApp1;

// var student1 = new Student(); // Declaring the object class and saving it in student1
//
// student1.Name = "Olaoye Olalekan";
// student1.Age = 22;
// student1.MatricNumber = "2021/34076";
//
// Console.WriteLine(student1.Name);
// Console.WriteLine(student1.Age);
// Console.WriteLine(student1.MatricNumber);
//
// var student2 = new Student();
//
// student2.Name = "Jimoh Faridat";
// student2.Age = 33;
// student2.MatricNumber = "2016/34001";
//
// Console.WriteLine(student2.Name);
// Console.WriteLine(student2.Age);
// Console.WriteLine(student2.MatricNumber);

// For Class Car

// var car1 = new Car();
// var car3 = new Car();
//
// car1.Model = "BMW";
// car1.Color = "Red";
// car1.ChasisNumber = "BM34588";
//
// Console.WriteLine(car1.Model);
// Console.WriteLine(car1.Color);
// Console.WriteLine(car1.Year);


// Second Way

// car3 = new Car() {Model = "Toyota" , Color = "White"};
//
// Console.WriteLine(car3.Model);
// Console.WriteLine(car3.Color);
// Console.WriteLine(car3.Year);

using SecondConsoleApp1;

// var calc1 = new Calculator();

// calc1.Greet(); // We called greet method from our calculator.
//
// var addResult = calc1.AddNumbers();
//     Console.WriteLine(addResult);
//
//     var name = calc1.MethodName();
//     Console.WriteLine($"Hello, {name}");

// Calling our calc object with methods that has parameters

// calc1.WelcomeMsg("Olalekan");
// calc1.WelcomeMsg("Mariam");      ===> 1 method
// calc1.WelcomeMsg("Ademola");


// string[] students = { "Muhammed", "Shuaib", "Damilare" };
//
// foreach (var student in students) 
// {
//     calc1.WelcomeMsg($"{student}");
// }

// calc1.Addnumberswithparameters(10, 20);
//
// var additionResult = calc1.Addnumberswithparameters(10, 20);
// Console.WriteLine($"{additionResult}");
//
// calc1.Substractnumberswithparameters2(100, 50);
//
// var substractResult = calc1.Substractnumberswithparameters2(100, 50);
// Console.WriteLine($"{substractResult}");


// var customer1 =  new Customer(); // object for customer
//
// Console.WriteLine("-------------------------------");
// Console.WriteLine("====>Welcome to First Bank<====");
// Console.WriteLine("-------------------------------");
// Console.Write("Please enter your first name: ");
//
// customer1.FirstName = Console.ReadLine();
//
// Console.WriteLine("-------------------------");
// Console.Write("Please enter your last name: ");
//
// customer1.LastName = Console.ReadLine();
//
// Console.WriteLine("-------------------------");
// Console.Write("Please enter your email address: ");
//
// customer1.Email = Console.ReadLine();
//
// customer1.GenerateAccountNumber();
//
// Console.WriteLine("-------------------------------");
// Console.WriteLine("====>Customer 1 Profile<====");
// Console.WriteLine($"First Name: {customer1.FirstName}");
// Console.WriteLine($"Last Name: {customer1.LastName}");
// Console.WriteLine($"Email Address: {customer1.Email}");
// Console.WriteLine($"Account Number: {customer1.AccountNumber}");














var students = new List<Student>();

bool running = true;

while (running)
{
    Console.WriteLine("\n--- MAIN MENU ---");
    Console.WriteLine("1. Register Students");
    Console.WriteLine("2. Admin Login");
    Console.WriteLine("3. Exit");

    Console.Write("Select option: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            // Register 3 students
            for (int i = 0; i < 3; i++)
            {
                Student student = new Student();

                Console.Write("Enter Name: ");
                student.Name = Console.ReadLine();

                Console.Write("Enter Age: ");
                string ageInput = Console.ReadLine();

                if (!int.TryParse(ageInput, out int age))
                {
                    Console.WriteLine("Invalid age. Try again.");
                    i--;
                    continue;
                }

                student.Age = age;

                Console.Write("Enter Course: ");
                student.Course = Console.ReadLine();

                student.GenerateStudentId();
                student.SetCreatedAt();

                students.Add(student);

                Console.WriteLine("Student registered successfully!");
                Console.WriteLine($"Generated ID: {student.StudentId}");
            }

            break;

        case "2":
            bool adminRunning = true;

            while (adminRunning)
            {
                Console.WriteLine("\n--- ADMIN MENU ---");
                Console.WriteLine("1. Find Student by ID");
                Console.WriteLine("2. Display All Students");
                Console.WriteLine("3. Main Menu");

                Console.Write("Select option: ");
                string adminChoice = Console.ReadLine();

                switch (adminChoice)
                {
                    case "1":
                        Console.Write("Enter Student ID: ");
                        string searchId = Console.ReadLine();

                        bool found = false;

                        foreach (var student in students)
                        {
                            if (student.StudentId == searchId)
                            {
                                student.DisplayStudentInfo();
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Student not found");
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case "2":
                        if (students.Count == 0)
                        {
                            Console.WriteLine("No students registered.");
                        }
                        else
                        {
                            foreach (var student in students)
                            {
                                student.DisplayStudentInfo();
                            }
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case "3":
                        adminRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
            break;

        case "3":
            running = false;
            Console.WriteLine("Exiting application...");
            break;

        default:
            Console.WriteLine("Invalid option");
            break;
    }
}