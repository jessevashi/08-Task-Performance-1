using EmployeeManagementSystem;


public class Program
{
    public static void Main(string[] args)
    {
        IEmployee fullTime = new FullTimeEmployee("John", "Doe", "IT", "Software Engineer", 5000);
        fullTime.DisplaySalary();
    }
}