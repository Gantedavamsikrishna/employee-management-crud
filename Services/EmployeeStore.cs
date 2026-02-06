using EmployeManagement.Models;
using System.Linq;

namespace EmployeManagement.Services;

public class EmployeeStore
{
    private readonly List<Employee> _employees =
    [
        new Employee { Id = 1, Name = "Ava Thomas", Email = "ava.thomas@example.com", Department = "HR" },
        new Employee { Id = 2, Name = "Liam Chen", Email = "liam.chen@example.com", Department = "Engineering" }
    ];

    private int _nextId = 3;
    private readonly object _lock = new();

    public IReadOnlyList<Employee> GetAll()
    {
        lock (_lock)
        {
            return _employees
                .Select(employee => new Employee
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Email = employee.Email,
                    Department = employee.Department
                })
                .ToList();
        }
    }

    public Employee? GetById(int id)
    {
        lock (_lock)
        {
            var employee = _employees.FirstOrDefault(item => item.Id == id);
            return employee is null
                ? null
                : new Employee
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Email = employee.Email,
                    Department = employee.Department
                };
        }
    }

    public Employee Add(Employee employee)
    {
        lock (_lock)
        {
            var created = new Employee
            {
                Id = _nextId++,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department
            };

            _employees.Add(created);
            return new Employee
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email,
                Department = created.Department
            };
        }
    }

    public bool Update(int id, Employee employee)
    {
        lock (_lock)
        {
            var existing = _employees.FirstOrDefault(item => item.Id == id);
            if (existing is null)
            {
                return false;
            }

            existing.Name = employee.Name;
            existing.Email = employee.Email;
            existing.Department = employee.Department;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = _employees.FirstOrDefault(item => item.Id == id);
            if (existing is null)
            {
                return false;
            }

            _employees.Remove(existing);
            return true;
        }
    }
}
