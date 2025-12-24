using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiveAid.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProgramEventInterestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProgramEventInterests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProgramEventId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramEventInterests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProgramEventInterests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProgramEventInterests_ProgramEvents_ProgramEventId",
                        column: x => x.ProgramEventId,
                        principalTable: "ProgramEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgramEventInterests_ProgramEventId",
                table: "ProgramEventInterests",
                column: "ProgramEventId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramEventInterests_UserId",
                table: "ProgramEventInterests",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProgramEventInterests");
        }
    }
}
