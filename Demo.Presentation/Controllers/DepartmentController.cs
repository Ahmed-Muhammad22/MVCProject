using Demo.BusinessLogic.DTOS;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Demo.Presentation.Controllers
{
    //V7!
    public class DepartmentController(IDepartmentService _departmentService,
        IWebHostEnvironment _env,
        ILogger<DepartmentController> _logger
        ) : Controller
    {
        //private readonly IDepartmentService _departmentService = departmentService;

        //BaseUrl / Department / Index
        #region Index
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments();
            return View(departments);
        }
        #endregion


        #region Create
        //Return view [Form]
        [HttpGet]
        public IActionResult Create()
        {
            return View();//Same name as action [Create]
        }

        [HttpPost]//Submit Form
        public IActionResult Create(CreateDepartmentDto departmentDto)
        {
            if (ModelState.IsValid)//Server side validation
            {
                //Department ==> ManagerId [Employees 1-5]
                //Attribute ManagerId ==> [range(1-100)]
                //ManagerId >= 6
                try
                {
                    int result = _departmentService.AddDepartment(departmentDto);
                    if (result > 0)
                    {
                        //return View("Index", _departmentService.GetAllDepartments());
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(String.Empty, "Department can not be created");
                        //return View(departmentDto);
                    }
                }
                catch (Exception ex)
                {
                    //Development ==> action , Log error in console , View
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Department can not be created because : {ex.Message} ");
                        //return View(departmentDto);
                    }
                    else
                    {
                        _logger.LogError($"Department can not be created because : {ex} ");
                        //return View(departmentDto);
                        return View("ErrorView");

                    }
                    //Production ==> action , Log error in file , db , Return View (error)                }
                }
            }

            return View(departmentDto);
        }
        #endregion


        #region Details
        [HttpGet]
        public IActionResult Details (int? id)
        {
            if (!id.HasValue) return BadRequest(); //400
            var department = _departmentService.GetDepartmentById(id.Value);
            if(department is null) return NotFound();
            return View(department);
        }
        #endregion

    }
}
