using System.Collections.Generic;
using System.Linq;
using EMS.Data.Context;
using EMS.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.Data.Repositories
{
    public class SqliteEmployeeRepository : IEmployeeRepository
    {
        private readonly EmsContext _context;

        public SqliteEmployeeRepository(EmsContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _context.Employees.Include(e => e.Department).ToList();
        }

        public Employee? GetById(int id)
        {
            return _context.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee entity)
        {
            _context.Employees.Add(entity);
        }

        public void Update(Employee entity)
        {
            _context.Employees.Update(entity);
        }

        public void Delete(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }

    public class SqliteDepartmentRepository : IDepartmentRepository
    {
        private readonly EmsContext _context;

        public SqliteDepartmentRepository(EmsContext context)
        {
            _context = context;
        }

        public IEnumerable<Department> GetAll()
        {
            return _context.Departments.Include(d => d.Employees).ToList();
        }

        public Department? GetById(int id)
        {
            return _context.Departments.Include(d => d.Employees).FirstOrDefault(d => d.Id == id);
        }

        public void Add(Department entity)
        {
            _context.Departments.Add(entity);
        }

        public void Update(Department entity)
        {
            _context.Departments.Update(entity);
        }

        public void Delete(int id)
        {
            var department = _context.Departments.Find(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
