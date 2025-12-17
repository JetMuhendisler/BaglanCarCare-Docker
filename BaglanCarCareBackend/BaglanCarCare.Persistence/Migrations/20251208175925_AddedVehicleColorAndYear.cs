using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BaglanCarCare.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedVehicleColorAndYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTransactions_Personnels_PersonnelId",
                table: "ServiceTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTransactions_Vehicles_VehicleId",
                table: "ServiceTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTransactions_PersonnelId",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "PersonnelId",
                table: "ServiceTransactions");

            migrationBuilder.RenameColumn(
                name: "ProcessApplied",
                table: "ServiceTransactionItems",
                newName: "SelectedParts");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Vehicles",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Vehicles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "ServiceTransactions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ServiceTransactions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<DateTime>(
                name: "AppointmentDate",
                table: "ServiceTransactions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "ServiceDefinitions",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "PersonnelServiceTransaction",
                columns: table => new
                {
                    PersonnelsId = table.Column<int>(type: "integer", nullable: false),
                    ServiceTransactionsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonnelServiceTransaction", x => new { x.PersonnelsId, x.ServiceTransactionsId });
                    table.ForeignKey(
                        name: "FK_PersonnelServiceTransaction_Personnels_PersonnelsId",
                        column: x => x.PersonnelsId,
                        principalTable: "Personnels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonnelServiceTransaction_ServiceTransactions_ServiceTran~",
                        column: x => x.ServiceTransactionsId,
                        principalTable: "ServiceTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ServiceTransactionId = table.Column<int>(type: "integer", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    ProductName = table.Column<string>(type: "text", nullable: false),
                    Specification = table.Column<string>(type: "text", nullable: true),
                    ItemName = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionDetails_ServiceTransactions_ServiceTransactionId",
                        column: x => x.ServiceTransactionId,
                        principalTable: "ServiceTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonnelServiceTransaction_ServiceTransactionsId",
                table: "PersonnelServiceTransaction",
                column: "ServiceTransactionsId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionDetails_ServiceTransactionId",
                table: "TransactionDetails",
                column: "ServiceTransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTransactions_Vehicles_VehicleId",
                table: "ServiceTransactions",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTransactions_Vehicles_VehicleId",
                table: "ServiceTransactions");

            migrationBuilder.DropTable(
                name: "PersonnelServiceTransaction");

            migrationBuilder.DropTable(
                name: "TransactionDetails");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "AppointmentDate",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "ServiceDefinitions");

            migrationBuilder.RenameColumn(
                name: "SelectedParts",
                table: "ServiceTransactionItems",
                newName: "ProcessApplied");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "ServiceTransactions",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ServiceTransactions",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PersonnelId",
                table: "ServiceTransactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTransactions_PersonnelId",
                table: "ServiceTransactions",
                column: "PersonnelId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTransactions_Personnels_PersonnelId",
                table: "ServiceTransactions",
                column: "PersonnelId",
                principalTable: "Personnels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTransactions_Vehicles_VehicleId",
                table: "ServiceTransactions",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
