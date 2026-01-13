using EmployeeService.BusinessLogic.Interfaces;
using System.Net.Http.Json;

namespace EmployeeService.BusinessLogic
{
    public class OrganisationClient : IOrganisationClient
    {

        private readonly HttpClient httpClient;

        public OrganisationClient(HttpClient httpClient) 
        {
            
            this.httpClient = httpClient;

        }

        public async Task<Dictionary<string, string>> GetOrganisationNamesAsync(IEnumerable<string> organisationNumbers)
        {

            var response = await this.httpClient.PostAsJsonAsync("/api/organisation/by-numbers", organisationNumbers);

            response.EnsureSuccessStatusCode();

            var organisations = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();

            if (organisations == null)
            {

                return new Dictionary<string, string>();

            }
            else
            {

                return organisations;

            }

        }

    }
}
