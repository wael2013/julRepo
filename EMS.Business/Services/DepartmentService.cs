using System;
using System.Collections.Generic;
using EMS.Data.Models;
using EMS.Data.Repositories;

namespace EMS.Business.Services
{
    public class DepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Department> GetAllDepartments() => _repository.GetAll();

        public Department? GetDepartment(int id) => _repository.GetById(id);

        public void AddDepartment(Department department)
        {
            if (string.IsNullOrWhiteSpace(department.Name))
            {
                throw new ArgumentException("Department Name is required.");
            }
            _repository.Add(department);
            _repository.Save();
        }

        public void UpdateDepartment(Department department)
        {
            if (string.IsNullOrWhiteSpace(department.Name))
            {
                throw new ArgumentException("Department Name is required.");
            }
            _repository.Update(department);
            _repository.Save();
        }

        public void DeleteDepartment(int id)
        {
            _repository.Delete(id);
            _repository.Save();
        }
    }
}
