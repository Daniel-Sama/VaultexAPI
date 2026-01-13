using EmployeeService.BusinessLogic.Interfaces;
using EmployeeService.Data;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace EmployeeService.Test
{
    public static class EmployeeDbContextTestHelper
    {

        public static EmployeeDbContext Create()
        {
            
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

            EmployeeDbContext context = new EmployeeDbContext(options);

            return context;

        }

        public static IOrganisationClient CreateMockOrganisationClient()
        {

            var mockOrgClient = new Mock<IOrganisationClient>();

            mockOrgClient
                .Setup(c => c.GetOrganisationNamesAsync(It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync((IEnumerable<string> orgNumbers) =>
                {
                    var dict = new Dictionary<string, string>();
                    foreach (var num in orgNumbers)
                    {
                        dict[num] = "Fake Org " + num;
                    }
                    return dict;
                });

            return mockOrgClient.Object;

        }


    }
}
