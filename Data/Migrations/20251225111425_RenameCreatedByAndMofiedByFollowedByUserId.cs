using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameCreatedByAndMofiedByFollowedByUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Teachers",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Teachers",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Students",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Students",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Standards",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Standards",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Sections",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Sections",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Schools",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Schools",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Branches",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Branches",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "AspNetUsers",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "AcademicYears",
                newName: "ModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "AcademicYears",
                newName: "CreatedByUserId");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Teachers",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Teachers",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Students",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Students",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Standards",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Standards",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Sections",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Sections",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Schools",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Schools",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "Branches",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Branches",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "AspNetUsers",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedByUserId",
                table: "AcademicYears",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "AcademicYears",
                newName: "CreatedBy");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
