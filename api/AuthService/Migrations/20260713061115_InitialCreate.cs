using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "auth_service");

            migrationBuilder.CreateTable(
                name: "UserCredentials",
                schema: "auth_service",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCredentials", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserCredentials_email",
                schema: "auth_service",
                table: "UserCredentials",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserCredentials_phone_number",
                schema: "auth_service",
                table: "UserCredentials",
                column: "phone_number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserCredentials",
                schema: "auth_service");
        }
    }
}
