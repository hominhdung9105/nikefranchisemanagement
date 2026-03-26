using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IAM.Infrastructure.Migrations
{
    public partial class AddFullNameToStaffProfile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "StaffProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE sp
                SET sp.FullName = ISNULL(NULLIF(sp.FullName, ''), u.Username)
                FROM StaffProfiles sp
                INNER JOIN Users u ON u.Id = sp.UserId
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullName",
                table: "StaffProfiles");
        }
    }
}
