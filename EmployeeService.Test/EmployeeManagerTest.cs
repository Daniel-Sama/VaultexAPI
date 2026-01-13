
using EmployeeService.BusinessLogic;
using EmployeeService.Configuration;
using EmployeeService.Data;
using EmployeeService.Data.Entities;
using EmployeeService.DTO;
using Microsoft.Extensions.Options;
using Shared.DTO;

namespace EmployeeService.Test
{
    public class EmployeeManagerTest
    {

        private readonly EmployeeDbContext context;
        private readonly EmployeeManager manager;

        public EmployeeManagerTest()
        {

            context = EmployeeDbContextTestHelper.Create();
            var defaultOptions = Options.Create(new DefaultOption
            {
                PageNumber = 1,
                PageSize = 10
            });

            var mockOrgClient = EmployeeDbContextTestHelper.CreateMockOrganisationClient();

            manager = new EmployeeManager(context, defaultOptions, mockOrgClient);

            SeedData();

        }

        private void SeedData()
        {

            context.Employees.AddRange(
                new Employee
                {
                    Id = Guid.NewGuid(),
                    OrganisationNumber = "HSBC01",
                    FirstName = "Danny",
                    LastName = "Chen"
                },
                new Employee
                {
                    Id = Guid.NewGuid(),
                    OrganisationNumber = "Barclays01",
                    FirstName = "Andrew",
                    LastName = "Sutherland"
                },
                new Employee
                {
                    Id = Guid.NewGuid(),
                    OrganisationNumber = "Barclays01",
                    FirstName = "Alex",
                    LastName = "Dean"
                });

            context.SaveChanges();

        }

        [Fact]
        public async Task GetEmployeesAsync_ShouldReturnAllEmployees()
        {

            PagedResult<EmployeeDto> result = await manager.GetEmployeesAsync(1, 10);

            Assert.Equal(3, result.Items.Count);

        }

    }
}
