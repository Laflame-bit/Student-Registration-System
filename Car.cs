namespace SecondConsoleApp1;

public class Car
{
    public string Model { get; set; }
    public int Year { get; private set; } = 1999;
    public string Color { get; set; }
    
    public string ChasisNumber { private get; set; }
}


// Private ====> An access modifier where you can use the properties only in the same class.