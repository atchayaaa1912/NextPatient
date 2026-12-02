using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NextPatient.Migrations
{
    /// <inheritdoc />
    public partial class LoginRegister : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoginEmail",
                table: "Clinics",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Clinics",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_LoginEmail",
                table: "Clinics",
                column: "LoginEmail",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clinics_LoginEmail",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "LoginEmail",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Clinics");
        }
    }
}
