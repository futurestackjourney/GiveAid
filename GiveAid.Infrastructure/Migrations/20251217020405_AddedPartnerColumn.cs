using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiveAid.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedPartnerColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "PartnerCompanies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "PartnerCompanies");
        }
    }
}
