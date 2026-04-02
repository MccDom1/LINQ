using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ
{
    class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // 1) Positive Numbers using LINQ
            // -------------------------------
            Console.WriteLine("1) Positive Numbers:");

            List<int> numbers = new List<int> { 2, -1, 3, -3, 10, -200 };

            var positiveNums = numbers.Where(n => n > 0);

            Console.WriteLine("Output: " + string.Join(", ", positiveNums));

            // -------------------------------
            // 2) Employees Filter
            // -------------------------------
            Console.WriteLine("\n2) Employees with Salary > 5000 and Age < 30:");

            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "John", Age = 25, Salary = 6000 },
                new Employee { Name = "Alice", Age = 35, Salary = 7000 },
                new Employee { Name = "Bob", Age = 28, Salary = 4000 },
                new Employee { Name = "Emma", Age = 27, Salary = 8000 }
            };

            var filteredEmployees = employees
                .Where(e => e.Salary > 5000 && e.Age < 30);

            foreach (var emp in filteredEmployees)
            {
                Console.WriteLine($"{emp.Name} - Age: {emp.Age}, Salary: {emp.Salary}");
            }

            // -------------------------------
            // 3) Cities Filter
            // -------------------------------
            Console.WriteLine("\n3) Cities starting and ending with given characters:");

            List<string> cities = new List<string>
            {
                "ROME","LONDON","NAIROBI","CALIFORNIA","ZURICH",
                "NEW DELHI","AMSTERDAM","ABU DHABI","PARIS"
            };

            Console.Write("Enter starting character: ");
            char start = Convert.ToChar(Console.ReadLine().ToUpper());

            Console.Write("Enter ending character: ");
            char end = Convert.ToChar(Console.ReadLine().ToUpper());

            var resultCity = cities
                .Where(c => c.StartsWith(start.ToString()) && c.EndsWith(end.ToString()));

            foreach (var city in resultCity)
            {
                Console.WriteLine("Match: " + city);
            }

            // -------------------------------
            // 4) Numbers > 80
            // -------------------------------
            Console.WriteLine("\n4) Numbers greater than 80:");

            List<int> nums = new List<int> { 55, 200, 740, 76, 230, 482, 95 };

            var greaterThan80 = nums.Where(n => n > 80);

            foreach (var num in greaterThan80)
            {
                Console.WriteLine(num);
            }
        }
    }
}