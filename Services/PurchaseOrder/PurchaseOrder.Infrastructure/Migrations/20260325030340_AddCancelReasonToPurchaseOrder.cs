using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PurchaseOrder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCancelReasonToPurchaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "PurchaseOrders");
        }
    }
}
