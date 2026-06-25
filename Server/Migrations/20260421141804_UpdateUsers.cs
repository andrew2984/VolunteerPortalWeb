using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VolunteerPortal.Server.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Goals",
                table: "Users",
                newName: "EventName");

            migrationBuilder.RenameColumn(
                name: "Frustrations",
                table: "Users",
                newName: "EventLocation");

            migrationBuilder.RenameColumn(
                name: "Bio",
                table: "Users",
                newName: "Email");

            migrationBuilder.AddColumn<DateTime>(
                name: "EventDate",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventDate",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "EventName",
                table: "Users",
                newName: "Goals");

            migrationBuilder.RenameColumn(
                name: "EventLocation",
                table: "Users",
                newName: "Frustrations");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Users",
                newName: "Bio");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Users",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MobileNumber",
                table: "Users",
                type: "INTEGER",
                nullable: true);
        }
    }
}
