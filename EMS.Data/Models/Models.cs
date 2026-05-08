using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EMS.Data.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }

        // Navigation (used by EF Core; ignored by JSON serializer when null)
        [JsonIgnore]
        public Department? Department { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public override string ToString() =>
            $"[{Id}] {FullName,-22} dept={DepartmentId,-3} salary={Salary,10:C}  hired={HireDate:yyyy-MM-dd}";
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";

        // Navigation
        [JsonIgnore]
        public List<Employee> Employees { get; set; } = [];

        public override string ToString() =>
            $"[{Id}] {Name,-20} loc={Location,-12}";
    }
}
