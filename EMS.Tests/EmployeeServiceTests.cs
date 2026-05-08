using System;
using System.Collections.Generic;
using System.Linq;
using EMS.Business.Services;
using EMS.Data.Models;
using EMS.Data.Repositories;
using Xunit;

namespace EMS.Tests
{
    public class MockEmployeeRepository : IEmployeeRepository
    {
        public List<Employee> Employees = new();
        public bool SaveCalled = false;

        public IEnumerable<Employee> GetAll() => Employees;
        public Employee? GetById(int id) => Employees.FirstOrDefault(e => e.Id == id);
        public void Add(Employee entity) { entity.Id = Employees.Count + 1; Employees.Add(entity); }
        public void Update(Employee entity) { }
        public void Delete(int id) => Employees.RemoveAll(e => e.Id == id);
        public void Save() { SaveCalled = true; }
    }

    public class EmployeeServiceTests
    {
        [Fact]
        public void AddEmployee_InvalidEmail_ThrowsException()
        {
            var repo = new MockEmployeeRepository();
            var service = new EmployeeService(repo);
            var emp = new Employee { FirstName = "A", LastName = "B", Email = "invalid", Salary = 100 };

            Assert.Throws<ArgumentException>(() => service.AddEmployee(emp));
        }

        [Fact]
        public void AddEmployee_NegativeSalary_ThrowsException()
        {
            var repo = new MockEmployeeRepository();
            var service = new EmployeeService(repo);
            var emp = new Employee { FirstName = "A", LastName = "B", Email = "a@b.com", Salary = -1 };

            Assert.Throws<ArgumentException>(() => service.AddEmployee(emp));
        }

        [Fact]
        public void AddEmployee_Valid_CallsSave()
        {
            var repo = new MockEmployeeRepository();
            var service = new EmployeeService(repo);
            var emp = new Employee { FirstName = "A", LastName = "B", Email = "a@b.com", Salary = 100 };

            service.AddEmployee(emp);

            Assert.True(repo.SaveCalled);
            Assert.Single(repo.Employees);
        }
    }
}
