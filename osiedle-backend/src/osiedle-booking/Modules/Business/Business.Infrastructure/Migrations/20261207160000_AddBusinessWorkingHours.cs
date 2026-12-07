using System;
using Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Business.Infrastructure.Migrations
{
    [DbContext(typeof(BusinessDbContext))]
    [Migration("20261207160000_AddBusinessWorkingHours")]
    public partial class AddBusinessWorkingHours : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "WorkingHours",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "BusinessId",
                table: "WorkingHours",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkingHours_Owner",
                table: "WorkingHours",
                sql: "(\"EmployeeId\" IS NOT NULL AND \"BusinessId\" IS NULL) OR (\"EmployeeId\" IS NULL AND \"BusinessId\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_WorkingHours_BusinessId_Date",
                table: "WorkingHours",
                columns: new[] { "BusinessId", "Date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkingHours_Businesses_BusinessId",
                table: "WorkingHours",
                column: "BusinessId",
                principalTable: "Businesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkingHours_Businesses_BusinessId",
                table: "WorkingHours");

            migrationBuilder.DropIndex(
                name: "IX_WorkingHours_BusinessId_Date",
                table: "WorkingHours");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkingHours_Owner",
                table: "WorkingHours");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "WorkingHours");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeId",
                table: "WorkingHours",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
