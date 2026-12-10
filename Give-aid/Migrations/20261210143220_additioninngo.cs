using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Give_aid.Migrations
{
    /// <inheritdoc />
    public partial class additioninngo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Company_Address",
                table: "NGOs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Company_Contact",
                table: "NGOs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Company_Email",
                table: "NGOs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company_Address",
                table: "NGOs");

            migrationBuilder.DropColumn(
                name: "Company_Contact",
                table: "NGOs");

            migrationBuilder.DropColumn(
                name: "Company_Email",
                table: "NGOs");
        }
    }
}
