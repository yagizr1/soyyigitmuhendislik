using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GioWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiLangAnnouncements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionDe",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionEs",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionFr",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionIt",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DescriptionPt",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitleAr",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitleDe",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitleEs",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitleFr",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitleIt",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TitlePt",
                table: "Announcements",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DescriptionDe",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DescriptionEs",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DescriptionFr",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DescriptionIt",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DescriptionPt",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitleAr",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitleDe",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitleEs",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitleFr",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitleIt",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TitlePt",
                table: "Announcements");
        }
    }
}
