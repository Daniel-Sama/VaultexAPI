using OrganisationService.DTO;
using Shared.DTO;

namespace OrganisationService.BusinessLogic.Interfaces
{
    public interface IOrganisationManager
    {

        Task<PagedResult<OrganisationDto>> GetOrganisationsAsync(int pageNumber, int pageSize);

        Task<OrganisationDto?> GetByOrganisationNumberAsync(string organisationNumber);

        Task<Dictionary<string, string>> GetOrganisationsByNumbersAsync(IEnumerable<string> organisationNumbers);


    }
}
