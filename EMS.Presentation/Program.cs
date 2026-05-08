using System;
using System.Collections.Generic;
using System.Linq;
using EMS.Business.Services;
using EMS.Data.Context;
using EMS.Data.Models;
using EMS.Data.Repositories;

namespace EMS.Presentation
{
    class Program
    {
        private static EmployeeService _employeeService = null!;
        private static DepartmentService _departmentService = null!;
        private static bool _useSqlite = true;

        static void Main(string[] args)
        {
            InitializeServices();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Employee Management System ===");
                Console.WriteLine($"Current Storage: {(_useSqlite ? "SQLite" : "JSON")}");
                Console.WriteLine("1. Employee Management");
                Console.WriteLine("2. Department Management");
                Console.WriteLine("3. Switch Storage");
                Console.WriteLine("4. Seed Data (if empty)");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        EmployeeMenu();
                        break;
                    case "2":
                        DepartmentMenu();
                        break;
                    case "3":
                        _useSqlite = !_useSqlite;
                        InitializeServices();
                        Console.WriteLine($"Switched to {(_useSqlite ? "SQLite" : "JSON")}. Press any key...");
                        Console.ReadKey();
                        break;
                    case "4":
                        SeedData();
                        break;
                    case "0":
                        exit = true;
                        break;
                }
            }
        }

        static void InitializeServices()
        {
            if (_useSqlite)
            {
                var context = new EmsContext();
                context.Database.EnsureCreated();
                var empRepo = new SqliteEmployeeRepository(context);
                var deptRepo = new SqliteDepartmentRepository(context);
                _employeeService = new EmployeeService(empRepo);
                _departmentService = new DepartmentService(deptRepo);
            }
            else
            {
                var context = new JsonContext();
                var empRepo = new JsonEmployeeRepository(context);
                var deptRepo = new JsonDepartmentRepository(context);
                _employeeService = new EmployeeService(empRepo);
                _departmentService = new DepartmentService(deptRepo);
            }
        }

        static void SeedData()
        {
            if (!_departmentService.GetAllDepartments().Any() && !_employeeService.GetAllEmployees().Any())
            {
                var hr = new Department { Name = "HR", Location = "New York" };
                var it = new Department { Name = "IT", Location = "San Francisco" };

                _departmentService.AddDepartment(hr);
                _departmentService.AddDepartment(it);

                _employeeService.AddEmployee(new Employee
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@example.com",
                    Salary = 50000,
                    HireDate = DateTime.Now.AddYears(-1),
                    DepartmentId = hr.Id
                });

                _employeeService.AddEmployee(new Employee
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@example.com",
                    Salary = 60000,
                    HireDate = DateTime.Now.AddMonths(-6),
                    DepartmentId = it.Id
                });

                Console.WriteLine("Seed data added successfully!");
            }
            else
            {
                Console.WriteLine("Storage is not empty. Seed skipped.");
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        #region Employee Management
        static void EmployeeMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- Employee Management ---");
                Console.WriteLine("1. List All Employees");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ListEmployees();
                        break;
                    case "2":
                        AddEmployee();
                        break;
                    case "3":
                        UpdateEmployee();
                        break;
                    case "4":
                        DeleteEmployee();
                        break;
                    case "0":
                        back = true;
                        break;
                }
            }
        }

        static void ListEmployees()
        {
            var employees = _employeeService.GetAllEmployees();
            Console.WriteLine("\nID   Name                   Dept   Salary      Hired");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var emp in employees)
            {
                Console.WriteLine(emp.ToString());
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void AddEmployee()
        {
            try
            {
                var emp = new Employee();
                Console.Write("First Name: "); emp.FirstName = Console.ReadLine() ?? "";
                Console.Write("Last Name: "); emp.LastName = Console.ReadLine() ?? "";
                Console.Write("Email: "); emp.Email = Console.ReadLine() ?? "";
                Console.Write("Salary: "); emp.Salary = decimal.Parse(Console.ReadLine() ?? "0");
                emp.HireDate = DateTime.Now;

                var depts = _departmentService.GetAllDepartments().ToList();
                if (!depts.Any())
                {
                    Console.WriteLine("No departments exist. Please create one first.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Available Departments:");
                foreach (var d in depts) Console.WriteLine($"{d.Id}: {d.Name}");
                Console.Write("Department ID: "); emp.DepartmentId = int.Parse(Console.ReadLine() ?? "0");

                _employeeService.AddEmployee(emp);
                Console.WriteLine("Employee added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void UpdateEmployee()
        {
            try
            {
                Console.Write("Enter Employee ID to update: ");
                int id = int.Parse(Console.ReadLine() ?? "0");
                var emp = _employeeService.GetEmployee(id);
                if (emp == null) { Console.WriteLine("Not found."); Console.ReadKey(); return; }

                Console.Write($"First Name [{emp.FirstName}]: ");
                string? fn = Console.ReadLine(); if (!string.IsNullOrEmpty(fn)) emp.FirstName = fn;

                Console.Write($"Last Name [{emp.LastName}]: ");
                string? ln = Console.ReadLine(); if (!string.IsNullOrEmpty(ln)) emp.LastName = ln;

                Console.Write($"Email [{emp.Email}]: ");
                string? email = Console.ReadLine(); if (!string.IsNullOrEmpty(email)) emp.Email = email;

                Console.Write($"Salary [{emp.Salary}]: ");
                string? sal = Console.ReadLine(); if (!string.IsNullOrEmpty(sal)) emp.Salary = decimal.Parse(sal);

                _employeeService.UpdateEmployee(emp);
                Console.WriteLine("Employee updated!");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            Console.ReadKey();
        }

        static void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                _employeeService.DeleteEmployee(id);
                Console.WriteLine("Deleted.");
            }
            Console.ReadKey();
        }
        #endregion

        #region Department Management
        static void DepartmentMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- Department Management ---");
                Console.WriteLine("1. List All Departments");
                Console.WriteLine("2. Add Department");
                Console.WriteLine("3. Update Department");
                Console.WriteLine("4. Delete Department");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ListDepartments();
                        break;
                    case "2":
                        AddDepartment();
                        break;
                    case "3":
                        UpdateDepartment();
                        break;
                    case "4":
                        DeleteDepartment();
                        break;
                    case "0":
                        back = true;
                        break;
                }
            }
        }

        static void ListDepartments()
        {
            var depts = _departmentService.GetAllDepartments();
            foreach (var d in depts) Console.WriteLine(d.ToString());
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void AddDepartment()
        {
            try
            {
                var dept = new Department();
                Console.Write("Name: "); dept.Name = Console.ReadLine() ?? "";
                Console.Write("Location: "); dept.Location = Console.ReadLine() ?? "";
                _departmentService.AddDepartment(dept);
                Console.WriteLine("Department added!");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            Console.ReadKey();
        }

        static void UpdateDepartment()
        {
            try
            {
                Console.Write("Enter Department ID to update: ");
                int id = int.Parse(Console.ReadLine() ?? "0");
                var dept = _departmentService.GetDepartment(id);
                if (dept == null) { Console.WriteLine("Not found."); Console.ReadKey(); return; }

                Console.Write($"Name [{dept.Name}]: ");
                string? name = Console.ReadLine(); if (!string.IsNullOrEmpty(name)) dept.Name = name;

                Console.Write($"Location [{dept.Location}]: ");
                string? loc = Console.ReadLine(); if (!string.IsNullOrEmpty(loc)) dept.Location = loc;

                _departmentService.UpdateDepartment(dept);
                Console.WriteLine("Department updated!");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            Console.ReadKey();
        }

        static void DeleteDepartment()
        {
            Console.Write("Enter Department ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                _departmentService.DeleteDepartment(id);
                Console.WriteLine("Deleted.");
            }
            Console.ReadKey();
        }
        #endregion
    }
}
