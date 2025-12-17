using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BaglanCarCare.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "Materials");

            migrationBuilder.RenameColumn(
                name: "Unit",
                table: "Materials",
                newName: "Thickness");

            migrationBuilder.AddColumn<int>(
                name: "PaymentMethod",
                table: "ServiceTransactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ServiceDefinitionId",
                table: "ServiceTransactions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Materials",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Materials",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "QualityGrade",
                table: "Materials",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "WarrantyYears",
                table: "Materials",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ServiceDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    IncludedParts = table.Column<string>(type: "text", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceDefinitions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTransactions_ServiceDefinitionId",
                table: "ServiceTransactions",
                column: "ServiceDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTransactions_ServiceDefinitions_ServiceDefinitionId",
                table: "ServiceTransactions",
                column: "ServiceDefinitionId",
                principalTable: "ServiceDefinitions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTransactions_ServiceDefinitions_ServiceDefinitionId",
                table: "ServiceTransactions");

            migrationBuilder.DropTable(
                name: "ServiceDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTransactions_ServiceDefinitionId",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "ServiceDefinitionId",
                table: "ServiceTransactions");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "QualityGrade",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "WarrantyYears",
                table: "Materials");

            migrationBuilder.RenameColumn(
                name: "Thickness",
                table: "Materials",
                newName: "Unit");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "Materials",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
