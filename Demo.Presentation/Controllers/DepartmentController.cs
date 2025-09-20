using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    //V7!
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController( IDepartmentService departmentService)
        { 
        this._departmentService = departmentService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
