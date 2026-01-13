using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganisationService.BusinessLogic.Interfaces;
using OrganisationService.Data.Entities;
using OrganisationService.DTO;
using Shared.DTO;

namespace OrganisationService.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class OrganisationController : ControllerBase
    {

        private readonly IOrganisationManager organisationManager;

        public OrganisationController(IOrganisationManager organisationManager)
        {

            this.organisationManager = organisationManager;

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<Organisation>>> GetOrganisations([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {

            var pagedOrganisation = await organisationManager.GetOrganisationsAsync(pageNumber, pageSize);

            return Ok(pagedOrganisation);

        }

        [HttpGet("{organisationNumber}")]
        public async Task<ActionResult<OrganisationDto>> GetByOrganisationNumber(string organisationNumber)
        {

            OrganisationDto? organisation = await organisationManager.GetByOrganisationNumberAsync(organisationNumber);

            if (organisation == null)
            {

                return NotFound();

            }
            else
            {

                return Ok(organisation);

            }

        }

        [HttpPost("by-numbers")]
        public async Task<IActionResult> GetOrganisationsByNumbersAsync([FromBody] IEnumerable<string> organisationNumbers)
        {

            if (organisationNumbers == null || organisationNumbers.Count() == 0)
            {
                return BadRequest("No organisation numbers provided.");
            }

            var organisations = await organisationManager.GetOrganisationsByNumbersAsync(organisationNumbers);

            return Ok(organisations);

        }

    }
}
