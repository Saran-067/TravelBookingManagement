using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelBooking.Infra.Migrations
{
    /// <inheritdoc />
    public partial class cancellationTesting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cancellations_BookingId",
                table: "Cancellations");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Cancellations");

            migrationBuilder.RenameIndex(
                name: "UQ_Cancellations_TransactionId",
                table: "Cancellations",
                newName: "UQ_Cancellations_RefundTransactionId");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentStatus",
                table: "Payments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                defaultValue: "Pending",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                table: "Cancellations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Cancellations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Requested",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefundDate",
                table: "Cancellations",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefundMethod",
                table: "Cancellations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cancellations_BookingId",
                table: "Cancellations",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cancellations_TransactionId",
                table: "Cancellations",
                column: "TransactionId",
                unique: true,
                filter: "[TransactionId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cancellations_BookingId",
                table: "Cancellations");

            migrationBuilder.DropIndex(
                name: "IX_Cancellations_TransactionId",
                table: "Cancellations");

            migrationBuilder.DropColumn(
                name: "RefundDate",
                table: "Cancellations");

            migrationBuilder.DropColumn(
                name: "RefundMethod",
                table: "Cancellations");

            migrationBuilder.RenameIndex(
                name: "UQ_Cancellations_RefundTransactionId",
                table: "Cancellations",
                newName: "UQ_Cancellations_TransactionId");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentStatus",
                table: "Payments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldDefaultValue: "Pending");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionId",
                table: "Cancellations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Cancellations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "Requested");

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Cancellations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cancellations_BookingId",
                table: "Cancellations",
                column: "BookingId");
        }
    }
}
