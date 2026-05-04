using WebProject2.Data;
using WebProject2.Models;

namespace WebProject2.services
{
	public class DepartmentService : IDepartmentService
	{
		private readonly ApplicationDbContext _context;
		public DepartmentService(ApplicationDbContext applicationDbContext) 
		{
			_context = applicationDbContext;
		}

		public void CreateDepartment(Department department)
		{
			_context.Departments.Add(department);
			_context.SaveChanges();
		}

		public void DeleteDepartment(int id)
		{
			var Department = _context.Departments.Find(id);
			if (Department != null)
			{
				_context.Departments.Remove(Department);
				_context.SaveChanges();
			}
		}

		public List<Department> GetAllDepartments()
		{
			return _context.Departments.ToList();
		}

		public Department? GetDepartmentById(int id)
		{
			return _context.Departments.Find(id);
		}

		public void UpdateDepartment(Department department)
		{
			_context.Departments.Update(department);
			_context.SaveChanges();
		}
	}
}
