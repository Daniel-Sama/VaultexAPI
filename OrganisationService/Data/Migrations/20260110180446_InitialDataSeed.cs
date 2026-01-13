using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrganisationService.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.InsertData(
                table: "Organisations",
                columns: new[] { "OrganisationName", "OrganisationNumber", "AddressLine1", "AddressLine2", "Town", "Postcode", "Created", "Updated" },
                values: new object[,]
                {
                    {
                        "Barclays UK PLC",
                        "09740322",
                        "1 Churchill Place",
                        string.Empty,
                        "London",
                        "E14 5HP",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "HSBC BANK PLC",
                        "00014259",
                        "8 Canada Square",
                        string.Empty,
                        "London",
                        "E14 5HQ",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "LLOYDS BANK PLC",
                        "00002065",
                        "25 Gresham Street",
                        string.Empty,
                        "London",
                        "EC2V 7HN",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "TSB BANK PLC",
                        "SC095237",
                        "Henry Duncan House",
                        "120 George Street",
                        "Edinburgh",
                        "EH2 4LH",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "CLYDESDALE BANK PLC",
                        "SC001111",
                        "30 St Vincent Place",
                        string.Empty,
                        "Glasgow",
                        "G1 2HL",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "STANDARD CHARTERED PLC",
                        "00966425",
                        "1 Basinghall Avenue",
                        string.Empty,
                        "London",
                        "EC2V 5DD",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    },
                    {
                        "BANK OF SCOTLAND PLC",
                        "SC327000",
                        "The Mound",
                        string.Empty,
                        "Edinburgh",
                        "EH1 1YZ",
                        DateTime.UtcNow,
                        DateTime.UtcNow
                    }
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "OrganisationNumber",
                keyValues: new object[]
                {
                    "09740322",
                    "00014259",
                    "00002065",
                    "SC095237",
                    "SC001111",
                    "00966425",
                    "SC327000"
                });

        }
    }
}
