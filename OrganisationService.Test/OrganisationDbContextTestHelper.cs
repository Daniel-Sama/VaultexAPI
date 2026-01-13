using OrganisationService.Data;
using Microsoft.EntityFrameworkCore;


namespace OrganisationService.Test
{
    public static class OrganisationDbContextTestHelper
    {

        public static OrganisationDbContext Create()
        {

            var options = new DbContextOptionsBuilder<OrganisationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

            OrganisationDbContext context = new OrganisationDbContext(options);

            return context;

        }

    }
}
