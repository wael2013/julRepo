using System.Collections.Generic;
using EMS.Data.Models;

namespace EMS.Data.Repositories
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Save();
    }

    public interface IEmployeeRepository : IRepository<Employee>
    {
    }

    public interface IDepartmentRepository : IRepository<Department>
    {
    }
}
