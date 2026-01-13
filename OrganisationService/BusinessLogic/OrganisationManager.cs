using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrganisationService.BusinessLogic.Interfaces;
using OrganisationService.Configuration;
using OrganisationService.Data;
using OrganisationService.DTO;
using Shared.DTO;

namespace OrganisationService.BusinessLogic
{
    public class OrganisationManager : IOrganisationManager
    {
        private readonly DefaultOption defaultOptions;
        private readonly OrganisationDbContext context;

        public OrganisationManager(OrganisationDbContext context, IOptions<DefaultOption> defaultOptions)
        {
            this.context = context;
            this.defaultOptions = defaultOptions.Value;
        }

        public async Task<PagedResult<OrganisationDto>> GetOrganisationsAsync(int pageNumber, int pageSize)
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

            var organisationQuery = context.Organisations
                .AsNoTracking()
                .OrderBy(o => o.OrganisationName);

            int totalCount = await organisationQuery.CountAsync();

            List<OrganisationDto> organisations = await organisationQuery.Skip((pageNumber - zeroBasedIndexOffset) * pageSize)
                .Take(pageSize)
                .Select(o => new OrganisationDto
                {
                    Id = o.Id,
                    OrganisationNumber = o.OrganisationNumber,
                    OrganisationName = o.OrganisationName,
                    AddressLine1 = o.AddressLine1,
                    AddressLine2 = o.AddressLine2,
                    AddressLine3 = o.AddressLine3,
                    AddressLine4 = o.AddressLine4,
                    Town = o.Town,
                    Postcode = o.Postcode,
                    Created = o.Created,
                    Updated = o.Updated,
                    Deleted = o.Deleted
                }).ToListAsync();

            PagedResult<OrganisationDto> organisationPagedResult = new PagedResult<OrganisationDto>()
            {
                Items = organisations,
                TotalCount = totalCount
            };

            return organisationPagedResult;
        }

        public async Task<OrganisationDto?> GetByOrganisationNumberAsync(string organisationNumber)
        {

            OrganisationDto? organisation = await context.Organisations
                .AsNoTracking()
                .Select(o => new OrganisationDto
                {
                    Id = o.Id,
                    OrganisationNumber = o.OrganisationNumber,
                    OrganisationName = o.OrganisationName,
                    AddressLine1 = o.AddressLine1,
                    AddressLine2 = o.AddressLine2,
                    AddressLine3 = o.AddressLine3,
                    AddressLine4 = o.AddressLine4,
                    Town = o.Town,
                    Postcode = o.Postcode,
                    Created = o.Created,
                    Updated = o.Updated,
                    Deleted = o.Deleted
                })
                .FirstOrDefaultAsync(o => o.OrganisationNumber == organisationNumber &&
                    o.Deleted == null);

            return organisation;

        }

        public async Task<Dictionary<string, string>> GetOrganisationsByNumbersAsync(IEnumerable<string> organisationNumbers)
        {

            Dictionary<string, string> organisation = await context.Organisations
                .AsNoTracking()
                .Where(o => organisationNumbers.Contains(o.OrganisationNumber))
                .ToDictionaryAsync(o => o.OrganisationNumber, o => o.OrganisationName);

            return organisation;

        }

    }
}
