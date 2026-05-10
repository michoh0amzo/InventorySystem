using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierPortal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PortalUserId",
                table: "Suppliers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EstimatedDeliveryDate",
                table: "PurchaseOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SupplierConfirmed",
                table: "PurchaseOrders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SupplierConfirmedAt",
                table: "PurchaseOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupplierNotes",
                table: "PurchaseOrders",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PortalUserId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "EstimatedDeliveryDate",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierConfirmed",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierConfirmedAt",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierNotes",
                table: "PurchaseOrders");
        }
    }
}
