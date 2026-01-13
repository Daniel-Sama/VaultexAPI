using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrganisationService.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNewPrimaryKeyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Organisations",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("UPDATE Organisations SET Id = 12 WHERE OrganisationNumber = '09740322';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 8 WHERE OrganisationNumber = '00014259';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 18 WHERE OrganisationNumber = '00002065';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 10 WHERE OrganisationNumber = 'SC095237';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 3 WHERE OrganisationNumber = 'SC001111';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 16 WHERE OrganisationNumber = '00966425';");
            migrationBuilder.Sql("UPDATE Organisations SET Id = 9 WHERE OrganisationNumber = 'SC327000';");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Organisations",
                nullable: false);

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organisations",
                table: "Organisations");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organisations",
                table: "Organisations",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_OrganisationNumber",
                table: "Organisations",
                column: "OrganisationNumber",
                unique: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Organisations",
                table: "Organisations");

            migrationBuilder.DropIndex(
                name: "IX_Organisations_OrganisationNumber",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Organisations");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organisations",
                table: "Organisations",
                column: "OrganisationNumber");
        }
    }
}
