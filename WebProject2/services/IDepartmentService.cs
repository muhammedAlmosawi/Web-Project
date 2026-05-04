using WebProject2.Models;

namespace WebProject2.services
{
	public interface IDepartmentService
	{
		List<Department> GetAllDepartments();
		Department? GetDepartmentById(int id);
		void CreateDepartment(Department department);
		void UpdateDepartment(Department department);
		void DeleteDepartment(int id);
	}
}
