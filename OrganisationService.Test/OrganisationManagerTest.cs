using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using OrganisationService.BusinessLogic;
using OrganisationService.Configuration;
using OrganisationService.Data;
using OrganisationService.Data.Entities;
using OrganisationService.DTO;
using Shared.DTO;

namespace OrganisationService.Test
{

    public class OrganisationManagerTest
    {

        private readonly OrganisationDbContext context;
        private readonly OrganisationManager manager;

        public OrganisationManagerTest()
        {

            context = OrganisationDbContextTestHelper.Create();
            var defaultOptions = Options.Create(new DefaultOption
            {
                PageNumber = 1,
                PageSize = 10
            });

            manager = new OrganisationManager(context, defaultOptions);

            SeedData();

        }

        private void SeedData()
        {

            context.Organisations.AddRange(
                new Organisation
                {
                    OrganisationNumber = "HSBC01",
                    OrganisationName = "HSBC",
                    AddressLine1 = "1 Testing Street",
                    Town = "Manchester",
                    Postcode = "M20 1AA",
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                },
                new Organisation
                {
                    OrganisationNumber = "Barclays01",
                    OrganisationName = "Barclays",
                    AddressLine1 = "2 Testing Street",
                    Town = "Manchester",
                    Postcode = "M19 2BB",
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                },
                new Organisation
                {
                    OrganisationNumber = "Hal99",
                    OrganisationName = "Halifax",
                    AddressLine1 = "15 Massive Street",
                    Town = "Manchester",
                    Postcode = "M31 9CA",
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                },
                new Organisation
                {
                    OrganisationNumber = "Llo21",
                    OrganisationName = "Lloyds21",
                    AddressLine1 = "9 Random Street",
                    Town = "Manchester",
                    Postcode = "M42 6AW",
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                });

            context.SaveChanges();

        }

        [Fact]
        public async Task GetOrganisationAsync_ShouldGetAllOrganisations() 
        {

            PagedResult<OrganisationDto> result = await manager.GetOrganisationsAsync(1, 10);

            Assert.Equal(4, result.Items.Count);

        }

        [Fact]
        public async Task GetByOrganisationNumberAsync_ShouldReturnOneOrganisation()
        {

            OrganisationDto? organisation = await manager.GetByOrganisationNumberAsync("Barclays01");

            Assert.NotNull(organisation);
            Assert.Equal("Barclays01", organisation.OrganisationNumber);

        }

        [Fact]
        public async Task GetOrganisationsByNumbersAsync_ShouldReturnTwoItems()
        {

            IEnumerable<string> request = new[]
            {
                "HSBC01",
                "Llo21"
            };

            var organisationNames = await manager.GetOrganisationsByNumbersAsync(request);

            Assert.Equal(2, organisationNames.Count());

        }

    }
}
