using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeService.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "OrganisationNumber", "FirstName", "LastName" },
                values: new object[,]
                {
                    { Guid.NewGuid(), "09740322", "Janet", "Smith"},
                    { Guid.NewGuid(), "09740322", "Frank", "Bloswick"},
                    { Guid.NewGuid(), "09740322", "Tonya", "Bazinaw"},
                    { Guid.NewGuid(), "09740322", "Mike", "St. Onge"},
                    { Guid.NewGuid(), "09740322", "Jackie", "Jones"},
                    { Guid.NewGuid(), "09740322", "Darren", "Tillbrooke"},
                    { Guid.NewGuid(), "09740322", "Stephanie", "Holsinger"},
                    { Guid.NewGuid(), "09740322", "Rene", "Hughey"},
                    { Guid.NewGuid(), "09740322", "Robert", "Rogers"},
                    { Guid.NewGuid(), "09740322", "Richard", "LaPine"},
                    { Guid.NewGuid(), "09740322", "Kathy", "Summerfield"},
                    { Guid.NewGuid(), "09740322", "Kathy", "Bodwin"},
                    { Guid.NewGuid(), "00002065", "Mitch", "Krause"},
                    { Guid.NewGuid(), "00002065", "George", "Dow"},
                    { Guid.NewGuid(), "00002065", "Jack", "Malone"},
                    { Guid.NewGuid(), "00002065", "Bill", "Schweiz"},
                    { Guid.NewGuid(), "00002065", "Mark", "Gunter"},
                    { Guid.NewGuid(), "00002065", "Bob", "Anderson"},
                    { Guid.NewGuid(), "00002065", "Scott", "Simpson"},
                    { Guid.NewGuid(), "00002065", "Phil", "Dingman"},
                    { Guid.NewGuid(), "00002065", "Chad", "Leiker"},
                    { Guid.NewGuid(), "00002065", "Ian", "Benson"},
                    { Guid.NewGuid(), "00002065", "Nicole", "Lane"},
                    { Guid.NewGuid(), "00002065", "Steve", "Lundeen"},
                    { Guid.NewGuid(), "00002065", "Erica", "Black"},
                    { Guid.NewGuid(), "00002065", "Xenos", "Mathis"},
                    { Guid.NewGuid(), "00002065", "Kyle", "Good"},
                    { Guid.NewGuid(), "00002065", "Raja", "Dejesus"},
                    { Guid.NewGuid(), "00002065", "Timothy", "Frazier"},
                    { Guid.NewGuid(), "00002065", "Francine", "Morrison"},
                    { Guid.NewGuid(), "SC095237", "Avram", "Pate"},
                    { Guid.NewGuid(), "SC095237", "Hammett", "Coffey"},
                    { Guid.NewGuid(), "SC095237", "Hasad", "Wise"},
                    { Guid.NewGuid(), "SC095237", "Cullen", "Riddle"},
                    { Guid.NewGuid(), "SC095237", "Kato", "Delgado"},
                    { Guid.NewGuid(), "SC095237", "Todd", "Wright"},
                    { Guid.NewGuid(), "SC095237", "Troy", "Mccoy"},
                    { Guid.NewGuid(), "SC095237", "Gil", "Duncan"},
                    { Guid.NewGuid(), "SC095237", "Lionel", "Espinoza"},
                    { Guid.NewGuid(), "SC095237", "Victor", "Merrill"},
                    { Guid.NewGuid(), "SC001111", "Gennifer", "Vance"},
                    { Guid.NewGuid(), "SC001111", "Chancellor", "Warner"},
                    { Guid.NewGuid(), "SC001111", "Davis", "Wolf"},
                    { Guid.NewGuid(), "00966425", "Carlos", "Clarke"},
                    { Guid.NewGuid(), "00966425", "Dolan", "Mercado"},
                    { Guid.NewGuid(), "00966425", "Helen", "Guthrie"},
                    { Guid.NewGuid(), "00966425", "Elmo", "Douglas"},
                    { Guid.NewGuid(), "00966425", "Kane", "Rice"},
                    { Guid.NewGuid(), "00966425", "Colt", "Rowland"},
                    { Guid.NewGuid(), "00966425", "John", "Rose"},
                    { Guid.NewGuid(), "00966425", "Alfonso", "Hopkins"},
                    { Guid.NewGuid(), "00966425", "Ida", "Watts"},
                    { Guid.NewGuid(), "00966425", "Jennifer", "Coleman"},
                    { Guid.NewGuid(), "00966425", "Ciaran", "Newton"},
                    { Guid.NewGuid(), "00966425", "Hiram", "Carrillo"},
                    { Guid.NewGuid(), "00966425", "Devin", "Russell"},
                    { Guid.NewGuid(), "00966425", "Arsenio", "Jensen"},
                    { Guid.NewGuid(), "00966425", "Otto", "Gibbs"},
                    { Guid.NewGuid(), "00966425", "Hiram", "Vega"},
                    { Guid.NewGuid(), "SC327000", "Jarrod", "Randolph"},
                    { Guid.NewGuid(), "SC327000", "Josiah", "Gates"},
                    { Guid.NewGuid(), "SC327000", "Brandon", "Stanley"},
                    { Guid.NewGuid(), "SC327000", "Kennedy", "Nunez"},
                    { Guid.NewGuid(), "SC327000", "Lewis", "Sanchez"},
                    { Guid.NewGuid(), "SC327000", "Kassie", "Chaney"},
                    { Guid.NewGuid(), "SC327000", "Lance", "Knox"},
                    { Guid.NewGuid(), "SC327000", "Lamar", "Harrison"},
                    { Guid.NewGuid(), "SC327000", "Honorato", "Montgomery"},
                    { Guid.NewGuid(), "00014259", "Lisa", "Nielsen"},
                    { Guid.NewGuid(), "00014259", "Layla", "Barr"},
                    { Guid.NewGuid(), "00014259", "Nancy", "Mcclain"},
                    { Guid.NewGuid(), "00014259", "Kato", "Delgado"},
                    { Guid.NewGuid(), "00014259", "Todd", "Wright"},
                    { Guid.NewGuid(), "00014259", "Troy", "Mccoy"},
                    { Guid.NewGuid(), "00014259", "Gil", "Duncan"},
                    { Guid.NewGuid(), "00014259", "Lionel", "Espinoza"}
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            // 09740322
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Janet", "Smith" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Frank", "Bloswick" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Tonya", "Bazinaw" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Mike", "St. Onge" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Jackie", "Jones" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Darren", "Tillbrooke" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Stephanie", "Holsinger" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Rene", "Hughey" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Robert", "Rogers" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Richard", "LaPine" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Kathy", "Summerfield" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "09740322", "Kathy", "Bodwin" });

            // 00002065
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Mitch", "Krause" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "George", "Dow" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Jack", "Malone" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Bill", "Schweiz" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Mark", "Gunter" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Bob", "Anderson" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Scott", "Simpson" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Phil", "Dingman" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Chad", "Leiker" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Ian", "Benson" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Nicole", "Lane" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Steve", "Lundeen" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Erica", "Black" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Xenos", "Mathis" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Kyle", "Good" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Raja", "Dejesus" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Timothy", "Frazier" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00002065", "Francine", "Morrison" });

            // SC095237
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Avram", "Pate" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Hammett", "Coffey" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Hasad", "Wise" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Cullen", "Riddle" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Kato", "Delgado" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Todd", "Wright" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Troy", "Mccoy" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Gil", "Duncan" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Lionel", "Espinoza" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC095237", "Victor", "Merrill" });

            // SC001111
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC001111", "Gennifer", "Vance" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC001111", "Chancellor", "Warner" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC001111", "Davis", "Wolf" });

            // 00966425
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Carlos", "Clarke" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Dolan", "Mercado" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Helen", "Guthrie" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Elmo", "Douglas" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Kane", "Rice" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Colt", "Rowland" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "John", "Rose" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Alfonso", "Hopkins" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Ida", "Watts" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Jennifer", "Coleman" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Ciaran", "Newton" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Hiram", "Carrillo" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Devin", "Russell" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Arsenio", "Jensen" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Otto", "Gibbs" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00966425", "Hiram", "Vega" });

            // SC327000
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Jarrod", "Randolph" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Josiah", "Gates" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Brandon", "Stanley" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Kennedy", "Nunez" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Lewis", "Sanchez" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Kassie", "Chaney" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Lance", "Knox" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Lamar", "Harrison" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "SC327000", "Honorato", "Montgomery" });

            // 00014259
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Lisa", "Nielsen" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Layla", "Barr" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Nancy", "Mcclain" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Kato", "Delgado" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Todd", "Wright" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Troy", "Mccoy" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Gil", "Duncan" });
            migrationBuilder.DeleteData("Employees", new[] { "OrganisationNumber", "FirstName", "LastName" }, new object[] { "00014259", "Lionel", "Espinoza" });

        }
    }
}
