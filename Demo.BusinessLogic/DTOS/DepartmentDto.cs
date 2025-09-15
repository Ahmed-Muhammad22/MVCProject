using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.DTOS
{
    //V7!
    public class DepartmentDto
    {
        public int DeptId { get; set; }
        public string Code { get; set; } = String.Empty;
        public string Name { get; set; }= String.Empty;
        public string Description { get; set; } = String.Empty;

        public DateOnly DateOfCreation { get; set; }
    }
}
