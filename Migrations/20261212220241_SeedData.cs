using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NationalBankManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CustomerType", "DateOfBirth", "Email", "FullName", "NationalId", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "10 Nasr City, Cairo", "Individual", new DateTime(1995, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.ali@gmail.com", "Ahmed Ali", "29501011234567", "01012345678" },
                    { 2, "25 Smouha, Alexandria", "Business", new DateTime(2015, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@niletrading.com", "Nile Trading LLC", "30001019876543", "01198765432" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "hassan.mahmoud@nationalbank.com", "Hassan Mahmoud", new DateTime(2020, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01001112233" },
                    { 2, "nadia.samir@nationalbank.com", "Nadia Samir", new DateTime(2021, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01004445566" }
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "ManagerId", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "40 Corniche Rd, Alexandria", 2, "Alexandria Branch", "0345678901" },
                    { "CAI-01", "15 Tahrir Square, Cairo", 1, "Cairo Main Branch", "0223456789" }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountNumber", "AccountType", "BranchCode", "CurrentBalance", "OpeningDate" },
                values: new object[,]
                {
                    { "2001-CUR", "Current", "CAI-01", 15400.00m, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "3000-BUS", "Business", "ALX-01", 120000.00m, new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "CustomerAccounts",
                columns: new[] { "AccountNumber", "CustomerId", "AccountStatus", "OwnershipStartDate", "OwnershipType" },
                values: new object[,]
                {
                    { "2001-CUR", 1, "Active", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" },
                    { "3000-BUS", 2, "Active", new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CustomerAccounts",
                keyColumns: new[] { "AccountNumber", "CustomerId" },
                keyValues: new object[] { "2001-CUR", 1 });

            migrationBuilder.DeleteData(
                table: "CustomerAccounts",
                keyColumns: new[] { "AccountNumber", "CustomerId" },
                keyValues: new object[] { "3000-BUS", 2 });

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "AccountNumber",
                keyValue: "2001-CUR");

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "AccountNumber",
                keyValue: "3000-BUS");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
