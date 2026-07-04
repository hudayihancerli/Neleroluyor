using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NelerOluyor.Models.Migrations
{
    /// <inheritdoc />
    public partial class MoveResetCodeToDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ResetCodeExpires",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "ResetCode",
                table: "UserDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetCodeExpires",
                table: "UserDetails",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetCode",
                table: "UserDetails");

            migrationBuilder.DropColumn(
                name: "ResetCodeExpires",
                table: "UserDetails");

            migrationBuilder.AddColumn<string>(
                name: "ResetCode",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetCodeExpires",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
