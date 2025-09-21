using Demo.BusinessLogic.DTOS.EmployeeDTOS;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeService(IEmployeeRepository _employeeRepository) : IEmployeeService
    {

        public IEnumerable<EmployeeDto> GetAllEmployees(bool withTracking = false)
        {
            var employees = _employeeRepository.GetAll(withTracking);
            var employeesDto = employees.Select(e => new EmployeeDto()
            {
                Email = e.Email,
                Age = e.Age,
                Id = e.Id,
                Name = e.Name,
                Salary = e.Salary,
                IsActive = e.IsActive,
                Gender = e.Gender.ToString(),
                EmployeeType = e.EmployeeType.ToString()

            });
            return employeesDto;
        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var employee = _employeeRepository.GetById(id);
            return employee is null ? null :  new EmployeeDetailsDto()
                {
                    Email = employee.Email,
                    Address = employee.Address,
                    Age = employee.Age,
                    Name = employee.Name,
                    PhoneNumber = employee.PhoneNumber,
                    IsActive = employee.IsActive,
                    Id = employee.Id,
                    Salary = employee.Salary,
                    HiringDate = DateOnly.FromDateTime(employee.HiringDate),
                    CreatedOn = employee.CreatedOn,
                    ModifiedOn  = employee.ModifiedOn,
                    CreatedBy =1,
                    ModifiedBy =1,
                    EmployeeType = employee.EmployeeType.ToString(),
                    Gender = employee.Gender.ToString()


                };
            }
            
        

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            throw new NotImplementedException();
        }

        public bool DeleteEmployee(int id)
        {
            throw new NotImplementedException();
        }

      

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            throw new NotImplementedException();
        }
    }
}
