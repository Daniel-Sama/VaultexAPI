using EmployeeService.DTO;
using Shared.DTO;

namespace EmployeeService.BusinessLogic.Interfaces
{
    public interface IEmployeeManager
    {

        Task<PagedResult<EmployeeDto>> GetEmployeesAsync(int pageNumber, int pageSize);

    }
}
