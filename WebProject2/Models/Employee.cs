using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebProject2.Models
{
	public class Employee
	{
		[Required]
		public int Id { get; set; }


		[StringLength(maximumLength: 100, MinimumLength = 5), Required(ErrorMessage = "يجب ادخال اسم الموظف الكامل / الثلاثي")]
		[DisplayName("الاسم الكامل")]
		public string? EmployeeName { get; set; }


		[Range(0, 99)]
		[DisplayName("سنين الخدمة")]
		public int YearsOfServices { get; set; }


		[Range(0, 99999)]
		[DisplayName("الراتب")]
		public int? Salary { get; set; }


		[DisplayName("هل هو مدير")]
		public bool IsManager { get; set; }


		[DisplayName("القسم")]
		public Department? Department { get; set; }


		[Required(ErrorMessage = "يجب أختيار القسم الذي يعمل فيه الموظف")]
		public int DepartmentId { get; set; }
	}
}
