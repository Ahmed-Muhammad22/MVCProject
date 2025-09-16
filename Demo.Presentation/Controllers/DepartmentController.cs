using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    //V7!
    public class DepartmentController(IDepartmentService _departmentService) : Controller
    {
        //private readonly IDepartmentService _departmentService = departmentService;

        //BaseUrl / Department / Index
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments();
            return View(departments);
        }
    }
}
