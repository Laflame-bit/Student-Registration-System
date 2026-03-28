namespace SecondConsoleApp1;

public class Calculator
{
    public int AddNumbers()
    {
        int a = 20;
        int b = 15;
        
        var result = a + b;
        
        return result;
    }

    public void Greet()
    {
        Console.WriteLine("Hello,Student. I am greeting you from the calculator class");
    }

    public string MethodName()
    {
        var name = "Olalekan";
        return name;
    }

    public double AcctBalance()
    {
     var balance = 44.98;
     return balance;
    }
    
    public int Addnumberswithparameters(int a, int b)
    {
        return a + b;
    }

    public int Substractnumberswithparameters2(int a, int b)
    {
        return a - b;
    }

    public void WelcomeMsg(string name)
    {
        Console.WriteLine($"Thank you for joining this class {name} , you are highly regarded.");
    }
}


// Method: This is a block of code created inside a class