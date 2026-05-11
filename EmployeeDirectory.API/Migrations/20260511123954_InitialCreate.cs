using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeDirectory.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedOn", "Department", "Email", "HireDate", "ModifiedOn", "Name", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engineering", "sarah.johnson@company.com", new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sarah Johnson", "Senior Software Engineer" },
                    { 2, new DateTime(2021, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engineering", "michael.chen@company.com", new DateTime(2021, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michael Chen", "Software Engineer" },
                    { 3, new DateTime(2019, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Product", "emily.rodriguez@company.com", new DateTime(2019, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Emily Rodriguez", "Product Manager" },
                    { 4, new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Design", "david.kim@company.com", new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "David Kim", "UI/UX Designer" },
                    { 5, new DateTime(2018, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", "lisa.thompson@company.com", new DateTime(2018, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lisa Thompson", "HR Manager" },
                    { 6, new DateTime(2021, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engineering", "james.wilson@company.com", new DateTime(2021, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "James Wilson", "DevOps Engineer" },
                    { 7, new DateTime(2022, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marketing", "amanda.foster@company.com", new DateTime(2022, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amanda Foster", "Marketing Specialist" },
                    { 8, new DateTime(2020, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finance", "robert.patel@company.com", new DateTime(2020, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Robert Patel", "Financial Analyst" },
                    { 9, new DateTime(2023, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Product", "natalie.brown@company.com", new DateTime(2023, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natalie Brown", "Business Analyst" },
                    { 10, new DateTime(2023, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engineering", "kevin.martinez@company.com", new DateTime(2023, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kevin Martinez", "Junior Software Engineer" },
                    { 11, new DateTime(2022, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Design", "olivia.scott@company.com", new DateTime(2022, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Olivia Scott", "Graphic Designer" },
                    { 12, new DateTime(2021, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", "daniel.lee@company.com", new DateTime(2021, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Daniel Lee", "Recruiter" },
                    { 13, new DateTime(2020, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marketing", "sophia.wang@company.com", new DateTime(2020, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sophia Wang", "Content Strategist" },
                    { 14, new DateTime(2019, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finance", "ethan.harris@company.com", new DateTime(2019, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ethan Harris", "Accountant" },
                    { 15, new DateTime(2022, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engineering", "isabella.clark@company.com", new DateTime(2022, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Isabella Clark", "QA Engineer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
