using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donaciones_Alimentos.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Donors",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    donor_type = table.Column<string>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    dni = table.Column<string>(type: "TEXT", nullable: true),
                    contact_number = table.Column<string>(type: "TEXT", nullable: true),
                    email = table.Column<string>(type: "TEXT", nullable: true),
                    created_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    created_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    modified_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    modified_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Donations",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    donor_id = table.Column<string>(type: "TEXT", nullable: true),
                    donation_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    type_food = table.Column<string>(type: "TEXT", nullable: true),
                    description = table.Column<string>(type: "TEXT", nullable: true),
                    quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    needs_refrigeration = table.Column<bool>(type: "INTEGER", nullable: false),
                    expiration_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                    created_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    created_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    modified_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    modified_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donations", x => x.id);
                    table.ForeignKey(
                        name: "FK_Donations_Donors_donor_id",
                        column: x => x.donor_id,
                        principalTable: "Donors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Donations_donor_id",
                table: "Donations",
                column: "donor_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Donations");

            migrationBuilder.DropTable(
                name: "Donors");
        }
    }
}
