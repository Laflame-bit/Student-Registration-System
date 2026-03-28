namespace SecondConsoleApp1;

public class Customer
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    
    public string AccountNumber { get; private set; }
    
    public void GenerateAccountNumber()
    {
        Random random = new Random();
        
        // Generate 10 digit number
        AccountNumber = random.Next(1000000000,int.MaxValue).ToString().Substring(0,10);
    }
}