using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechHub.Data.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSettingsFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Settings",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BrandName",
                table: "Settings",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "DefaultDiscountRial",
                table: "Settings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "DefaultInvoiceNote",
                table: "Settings",
                type: "TEXT",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OwnerName",
                table: "Settings",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentInfo",
                table: "Settings",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Settings",
                type: "TEXT",
                maxLength: 32,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "BrandName",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "DefaultDiscountRial",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "DefaultInvoiceNote",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "OwnerName",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "PaymentInfo",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Settings");
        }
    }
}
