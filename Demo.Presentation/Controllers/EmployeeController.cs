using Demo.BusinessLogic.DTOS.DepartmentDTO;
using Demo.BusinessLogic.DTOS.EmployeeDTOS;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class EmployeeController(IEmployeeService _employeeService, IWebHostEnvironment _env,
        ILogger<EmployeeController> _logger) : Controller
    {
        #region Index
        //Master action
        //BaseUrl/Employee/Index ==> Send data Controller to View
        [HttpGet]
        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }
        #endregion


        #region Create
        [HttpGet]
        public IActionResult Create() {

            return View();

        }

        [HttpPost]//Submit Form
        public IActionResult Create(CreateEmployeeDto employeeDto)
        {
            if (ModelState.IsValid)//Server side validation
            {
                //Department ==> ManagerId [Employees 1-5]
                //Attribute ManagerId ==> [range(1-100)]
                //ManagerId >= 6
                try
                {
                    int result = _employeeService.CreateEmployee(employeeDto);
                    if (result > 0)
                        return RedirectToAction(nameof(Index));

                    else
                        ModelState.AddModelError(String.Empty, "Employee can not be created");
                }
                catch (Exception ex)
                {
                    //Development ==> action , Log error in console , View
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Employee can not be created because : {ex.Message} ");

                    }
                    else
                    {
                        _logger.LogError($"Employee can not be created because : {ex} ");

                        return View("ErrorView", ex);

                    }
                    //Production ==> action , Log error in file , db , Return View (error)                }
                }
            }

            return View(employeeDto);
        }
        #endregion



        #region Details
        [HttpGet]

        public IActionResult Details(int? id)
        { 
            if(!id.HasValue) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            return (employee is null) ? NotFound() : View(employee);        
        }

        #endregion
    
    }

}
