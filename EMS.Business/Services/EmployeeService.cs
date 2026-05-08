using System;
using System.Collections.Generic;
using EMS.Data.Models;
using EMS.Data.Repositories;

namespace EMS.Business.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Employee> GetAllEmployees() => _repository.GetAll();

        public Employee? GetEmployee(int id) => _repository.GetById(id);

        public void AddEmployee(Employee employee)
        {
            ValidateEmployee(employee);
            _repository.Add(employee);
            _repository.Save();
        }

        public void UpdateEmployee(Employee employee)
        {
            ValidateEmployee(employee);
            _repository.Update(employee);
            _repository.Save();
        }

        public void DeleteEmployee(int id)
        {
            _repository.Delete(id);
            _repository.Save();
        }

        private void ValidateEmployee(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.Email) || !employee.Email.Contains("@"))
            {
                throw new ArgumentException("Invalid email address. It must contain '@'.");
            }

            if (employee.Salary <= 0)
            {
                throw new ArgumentException("Salary must be greater than 0.");
            }

            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                throw new ArgumentException("First Name is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                throw new ArgumentException("Last Name is required.");
            }
        }
    }
}
