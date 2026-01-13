using EmployeeService.BusinessLogic.Interfaces;
using EmployeeService.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO;


namespace EmployeeService.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {

        private readonly IEmployeeManager employeeManager;

        public EmployeeController(IEmployeeManager employeeManager)
        {

            this.employeeManager = employeeManager;

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<Employee>>> GetEmployees([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {

            var pagedEmployees = await this.employeeManager.GetEmployeesAsync(pageNumber, pageSize);

            return Ok(pagedEmployees);

        }

    }
}
