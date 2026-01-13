namespace EmployeeService.BusinessLogic.Interfaces
{
    public interface IOrganisationClient
    {

        Task<Dictionary<string, string>> GetOrganisationNamesAsync(IEnumerable<string> organisationNumbers);

    }
}
