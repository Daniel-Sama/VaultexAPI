namespace OrganisationService.Data.Entities
{
    public class Organisation
    {
        public int Id { get; set; }
        public string OrganisationNumber { get; set; }
        public string OrganisationName { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? AddressLine4 { get; set; }
        public string Town { get; set; }
        public string Postcode { get; set; }

        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public DateTime? Deleted { get; set; }

    }
}
