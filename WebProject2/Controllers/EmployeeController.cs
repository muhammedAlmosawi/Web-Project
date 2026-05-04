using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProject2.Models;
using WebProject2.services;

namespace WebProject2.Controllers
{
	[Authorize]
	public class EmployeeController : Controller
	{
		private readonly IEmployeeService _employeeService;
		private readonly IDepartmentService _departmentService;
		public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService) 
		{
			_employeeService = employeeService;
			_departmentService = departmentService;
		}
		public IActionResult Index()
		{
			var Employees = _employeeService.GetAllEmployees();
			return View(Employees);
		}


		public IActionResult Create()
		{
			ViewBag.Department = _departmentService.GetAllDepartments();
			return View();
		}
		[HttpPost]
		public IActionResult Create(Employee employee)
		{
			_employeeService.CreateEmployee(employee);
			return RedirectToAction("Index");
		}


		public IActionResult Edit(int id)
		{
			var employee = _employeeService.GetEmployee(id);
			if (employee == null)
			{
				return NotFound();
			}
			ViewBag.Department = _departmentService.GetAllDepartments();
			return View(employee);

		}
		[HttpPost]
		public IActionResult Edit(Employee employee)
		{
			_employeeService.UpdateEmployee(employee);
			return RedirectToAction("Index");
		}


		public IActionResult Delete(int id)
		{
			var employee = _employeeService.GetEmployee(id);
			if (employee == null)
			{
				return NotFound();
			}
			return View(employee);
		}
		[HttpPost, ActionName("Delete")]
		public IActionResult DeleteEmployee(int id)
		{
			_employeeService.DeleteEmployee(id);
			return RedirectToAction("Index");
		}
	}
}
