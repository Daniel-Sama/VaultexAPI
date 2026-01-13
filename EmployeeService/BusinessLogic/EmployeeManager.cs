using EmployeeService.BusinessLogic.Interfaces;
using EmployeeService.Configuration;
using EmployeeService.Data;
using EmployeeService.Data.Entities;
using EmployeeService.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shared.DTO;

namespace EmployeeService.BusinessLogic
{
    public class EmployeeManager : IEmployeeManager
    {

        private readonly DefaultOption defaultOptions;
        private readonly EmployeeDbContext context;
        private readonly IOrganisationClient organisationClient;

        public EmployeeManager(EmployeeDbContext context, IOptions<DefaultOption> defaultOptions, IOrganisationClient organisationClient) 
        {
            
            this.context = context;
            this.defaultOptions = defaultOptions.Value;
            this.organisationClient = organisationClient;

        }

        public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(int pageNumber, int pageSize)
        {

            const int minimumPageNumber = 1;
            const int minimumPageSize = 1;
            const int zeroBasedIndexOffset = 1;

            if (pageNumber < minimumPageNumber)
            {
                pageNumber = defaultOptions.PageNumber;
            }

            if (pageSize < minimumPageSize)
            {
                pageSize = defaultOptions.PageSize;
            }

            var employeeQuery = this.context.Employees
                .AsNoTracking()
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName);

            int totalCount = await employeeQuery.CountAsync();

            var employees = await employeeQuery.Skip((pageNumber - zeroBasedIndexOffset) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var organisationNumbers = employees.Select(e => e.OrganisationNumber).Distinct();
            var organisationNames = await organisationClient.GetOrganisationNamesAsync(organisationNumbers);

            List<EmployeeDto> result = employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                OrganisationNumber = e.OrganisationNumber,
                OrganisationName = organisationNames.TryGetValue(e.OrganisationNumber, out var name) ? name : null
            }).ToList();

            PagedResult<EmployeeDto> employeePagedResult = new PagedResult<EmployeeDto>()
            {
                Items = result,
                TotalCount = totalCount
            };

            return employeePagedResult;

        }


    }
}
