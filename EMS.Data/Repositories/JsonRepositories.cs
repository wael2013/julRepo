using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using EMS.Data.Models;

namespace EMS.Data.Repositories
{
    public class JsonData
    {
        public List<Department> Departments { get; set; } = new();
        public List<Employee> Employees { get; set; } = new();
    }

    public class JsonContext
    {
        private readonly string _filePath = "ems.json";
        public JsonData Data { get; private set; }

        public JsonContext()
        {
            Data = Load();
        }

        public JsonData Load()
        {
            if (!File.Exists(_filePath))
            {
                Data = new JsonData();
                return Data;
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles,
                    PropertyNameCaseInsensitive = true
                };
                Data = JsonSerializer.Deserialize<JsonData>(json, options) ?? new JsonData();
                return Data;
            }
            catch
            {
                Data = new JsonData();
                return Data;
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(Data, options);
            File.WriteAllText(_filePath, json);
        }
    }

    public class JsonEmployeeRepository : IEmployeeRepository
    {
        private readonly JsonContext _context;

        public JsonEmployeeRepository(JsonContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            _context.Load();
            foreach (var emp in _context.Data.Employees)
            {
                emp.Department = _context.Data.Departments.FirstOrDefault(d => d.Id == emp.DepartmentId);
            }
            return _context.Data.Employees;
        }

        public Employee? GetById(int id)
        {
            var emp = _context.Data.Employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                emp.Department = _context.Data.Departments.FirstOrDefault(d => d.Id == emp.DepartmentId);
            }
            return emp;
        }

        public void Add(Employee entity)
        {
            if (_context.Data.Employees.Any())
                entity.Id = _context.Data.Employees.Max(e => e.Id) + 1;
            else
                entity.Id = 1;

            _context.Data.Employees.Add(entity);
        }

        public void Update(Employee entity)
        {
            var existing = _context.Data.Employees.FirstOrDefault(e => e.Id == entity.Id);
            if (existing != null)
            {
                existing.FirstName = entity.FirstName;
                existing.LastName = entity.LastName;
                existing.Email = entity.Email;
                existing.Salary = entity.Salary;
                existing.HireDate = entity.HireDate;
                existing.DepartmentId = entity.DepartmentId;
            }
        }

        public void Delete(int id)
        {
            var emp = _context.Data.Employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                _context.Data.Employees.Remove(emp);
            }
        }

        public void Save()
        {
            _context.Save();
        }
    }

    public class JsonDepartmentRepository : IDepartmentRepository
    {
        private readonly JsonContext _context;

        public JsonDepartmentRepository(JsonContext context)
        {
            _context = context;
        }

        public IEnumerable<Department> GetAll()
        {
            _context.Load();
            foreach (var dept in _context.Data.Departments)
            {
                dept.Employees = _context.Data.Employees.Where(e => e.DepartmentId == dept.Id).ToList();
            }
            return _context.Data.Departments;
        }

        public Department? GetById(int id)
        {
            var dept = _context.Data.Departments.FirstOrDefault(d => d.Id == id);
            if (dept != null)
            {
                dept.Employees = _context.Data.Employees.Where(e => e.DepartmentId == dept.Id).ToList();
            }
            return dept;
        }

        public void Add(Department entity)
        {
            if (_context.Data.Departments.Any())
                entity.Id = _context.Data.Departments.Max(d => d.Id) + 1;
            else
                entity.Id = 1;

            _context.Data.Departments.Add(entity);
        }

        public void Update(Department entity)
        {
            var existing = _context.Data.Departments.FirstOrDefault(d => d.Id == entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Location = entity.Location;
            }
        }

        public void Delete(int id)
        {
            var dept = _context.Data.Departments.FirstOrDefault(d => d.Id == id);
            if (dept != null)
            {
                _context.Data.Departments.Remove(dept);
                var orphaned = _context.Data.Employees.Where(e => e.DepartmentId == id).ToList();
                foreach(var e in orphaned) _context.Data.Employees.Remove(e);
            }
        }

        public void Save()
        {
            _context.Save();
        }
    }
}
