using System;
using System.Collections.Generic;

public abstract class Employee
{
    public string Name { get; }
    public int Id { get; }

    protected Employee(string name, int id)
    {
        Name = name;
        Id = id;
    }

    public abstract double CalculateSalary();

    // Không check type, dùng polymorphism
    public abstract string EmployeeType { get; }
}


public class PermanentEmployee : Employee
{
    private double BaseSalary;

    public PermanentEmployee(string name, int id, double baseSalary)
        : base(name, id)
    {
        BaseSalary = baseSalary;
    }

    public override string EmployeeType => "Permanent Employee";

    public override double CalculateSalary()
    {
        return BaseSalary + 500;
    }
}

public class ContractEmployee : Employee
{
    private double HourlyRate;
    private int HoursWorked;

    public ContractEmployee(string name, int id, double hourlyRate, int hoursWorked)
        : base(name, id)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public override string EmployeeType => "Contract Employee";

    public override double CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

public class Intern : Employee
{
    private double Stipend;

    public Intern(string name, int id, double stipend)
        : base(name, id)
    {
        Stipend = stipend;
    }

    public override string EmployeeType => "Intern";

    public override double CalculateSalary()
    {
        return Stipend;
    }
}

public static class Question2
{
    public static void Run()
    {
        List<Employee> employees = new()
        {
            new PermanentEmployee("Alice", 1, 2000),
            new ContractEmployee("Bob", 2, 25, 160),
            new Intern("Cara", 3, 500)
        };

        foreach (var employee in employees)
        {
            Console.WriteLine($"{employee.EmployeeType} - {employee.Name} ({employee.Id}): {employee.CalculateSalary()}");
        }
    }
}
