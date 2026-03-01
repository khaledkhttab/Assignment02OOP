using Assignment02OOP;
class Program
{
    static void Main(string[] args)
    {
        Employee[] empArr = new Employee[3];

        empArr[0] = new Employee()
        {
            Name = "Khaled Khttab",
            Id = 1,
            Salary = 50000m,
            securitylevel = SecurityLevel.DBA,
            HireDate = new HireDate() { Day = 1, Month = 1, Year = 2020 },
            gender = Gender.M

        };

        empArr[1] = new Employee()
        {
            Name = "Sara Ahmed",
            Id = 2,
            gender = Gender.F,
            Salary = 45000m,
            securitylevel = SecurityLevel.Developer,
            HireDate = new HireDate() { Day = 15, Month = 6, Year = 2025 }
        };


        empArr[2] = new Employee()
        {
            Name = "John Doe",
            Id = 3,
            Salary = 40000m,
            securitylevel = SecurityLevel.secretary,
            HireDate = new HireDate() { Day = 10, Month = 3, Year = 2022 },
            gender = Gender.M,
        };

        foreach (var emp in empArr)
        {
            Console.WriteLine(emp);
        }
        Console.ReadLine();
    }
}

