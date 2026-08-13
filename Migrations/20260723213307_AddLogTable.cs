using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PasswordManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserCompanyAccesses_Companies_CompanyId",
                table: "UserCompanyAccesses");

            migrationBuilder.DropForeignKey(
                name: "FK_UserCompanyAccesses_Users_UserId",
                table: "UserCompanyAccesses");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserCompanyAccesses",
                table: "UserCompanyAccesses");

            migrationBuilder.DropIndex(
                name: "IX_UserCompanyAccesses_UserId_CompanyId",
                table: "UserCompanyAccesses");

            migrationBuilder.RenameTable(
                name: "UserCompanyAccesses",
                newName: "UserCompanyAccess");

            migrationBuilder.RenameIndex(
                name: "IX_UserCompanyAccesses_CompanyId",
                table: "UserCompanyAccess",
                newName: "IX_UserCompanyAccess_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserCompanyAccess",
                table: "UserCompanyAccess",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyAccess_UserId",
                table: "UserCompanyAccess",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserCompanyAccess_Companies_CompanyId",
                table: "UserCompanyAccess",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserCompanyAccess_Users_UserId",
                table: "UserCompanyAccess",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserCompanyAccess_Companies_CompanyId",
                table: "UserCompanyAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_UserCompanyAccess_Users_UserId",
                table: "UserCompanyAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserCompanyAccess",
                table: "UserCompanyAccess");

            migrationBuilder.DropIndex(
                name: "IX_UserCompanyAccess_UserId",
                table: "UserCompanyAccess");

            migrationBuilder.RenameTable(
                name: "UserCompanyAccess",
                newName: "UserCompanyAccesses");

            migrationBuilder.RenameIndex(
                name: "IX_UserCompanyAccess_CompanyId",
                table: "UserCompanyAccesses",
                newName: "IX_UserCompanyAccesses_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserCompanyAccesses",
                table: "UserCompanyAccesses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyAccesses_UserId_CompanyId",
                table: "UserCompanyAccesses",
                columns: new[] { "UserId", "CompanyId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserCompanyAccesses_Companies_CompanyId",
                table: "UserCompanyAccesses",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserCompanyAccesses_Users_UserId",
                table: "UserCompanyAccesses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
