using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject2.Models;
using WebProject2.services;

namespace WebProject2.Controllers
{
	[Authorize]
	public class DepartmentController : Controller
	{
		private readonly IDepartmentService _departmentService;
		public DepartmentController(IDepartmentService departmentService)
		{
			_departmentService = departmentService;
		}
		public IActionResult Index()
		{
			var departments = _departmentService.GetAllDepartments();
			return View(departments);
		}

		public IActionResult Create()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Create(Department department)
		{
			_departmentService.CreateDepartment(department);
			return RedirectToAction("Index");
		}


		public IActionResult Edit(int id)
		{
			var department = _departmentService.GetDepartmentById(id);
			if (department == null)
			{
				return NotFound();
			}
			return View(department);
		}
		[HttpPost]
		public IActionResult Edit(Department department)
		{
			_departmentService.UpdateDepartment(department);
			return RedirectToAction("Index");
		}



		public IActionResult Delete(int id)
		{
			var Department = _departmentService.GetDepartmentById(id);
			if (Department == null)
			{
				return NotFound();
			}
			return View(Department);
		}
		[HttpPost, ActionName("Delete")]
		public IActionResult DeleteDeprtment(int id)
		{
			_departmentService.DeleteDepartment(id);
			return RedirectToAction("Index");
		}
	}
}