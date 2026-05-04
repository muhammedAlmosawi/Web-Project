using WebProject2.Data;
using WebProject2.Models;
using Microsoft.EntityFrameworkCore;

namespace WebProject2.services
{
	public class EmployeeService : IEmployeeService
	{
		private readonly ApplicationDbContext _context;
		public EmployeeService(ApplicationDbContext applicationDbContext) 
		{
			_context = applicationDbContext;
		}

		public void CreateEmployee(Employee employee)
		{
			_context.Employees.Add(employee);
			_context.SaveChanges();
		}

		public void DeleteEmployee(int id)
		{
			var Employee = GetEmployee(id);
			if (Employee != null)
			{
				_context.Employees.Remove(Employee);
				_context.SaveChanges();
			}
		}

		public List<Employee> GetAllEmployees()
		{
			return _context.Employees
				.Include(e=>e.Department)
				.ToList();
		}

		public Employee? GetEmployee(int id)
		{
			return _context.Employee.Find(id);
		}

		public void UpdateEmployee(Employee employee)
		{
			_context.Employee.Update(employee);
			_context.SaveChanges();
		}
	}
}
