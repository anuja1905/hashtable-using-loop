using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable emp = new Hashtable();

        // (Key = Employee ID, Value = Salary)
        emp.Add(1, 30000);
        emp.Add(2, 45000);
        emp.Add(3, 50000);

        // Using loop 
        Console.WriteLine("Employee Salaries:");

        foreach (DictionaryEntry item in emp)
        {
            Console.WriteLine("ID: " + item.Key + " Salary: " + item.Value);
        }
    }
}
