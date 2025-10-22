using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CMD.Hackathon.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clinics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ClinicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "Age", "ClinicId", "DateOfBirth", "DateTime", "DoctorId", "Gender", "PatientName", "Reason" },
                values: new object[,]
                {
                    { new Guid("10626721-e7e7-40af-a9eb-ab2950ee4987"), 35, new Guid("691d38a3-dc15-4c2f-8a27-b000efa55f36"), new DateTime(1990, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 23, 22, 57, 38, 882, DateTimeKind.Utc).AddTicks(7927), new Guid("b7a709ad-2c9a-446c-8614-1665a38ce348"), 0, "Ravi Kumar", "General Checkup" },
                    { new Guid("672e6478-be96-430d-9859-b50934d353e7"), 40, new Guid("27f814e8-dc0e-4bab-a262-942002d686b2"), new DateTime(1985, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 25, 2, 57, 38, 882, DateTimeKind.Utc).AddTicks(7939), new Guid("bfa4ca73-d0f7-4eba-bfa9-cc8a3b7ff2ea"), 1, "Anita Reddy", "Consultation" }
                });

            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "Id", "Address", "City", "Country", "IsActive", "Name", "State", "ZipCode" },
                values: new object[,]
                {
                    { new Guid("27f814e8-dc0e-4bab-a262-942002d686b2"), "45 Brigade Road", "Bengaluru", "India", true, "Eastside Clinic", "Karnataka", "560002" },
                    { new Guid("691d38a3-dc15-4c2f-8a27-b000efa55f36"), "123 MG Road", "Bengaluru", "India", true, "Central Clinic", "Karnataka", "560001" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Category", "ClinicId", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("b7a709ad-2c9a-446c-8614-1665a38ce348"), "General Physician", new Guid("691d38a3-dc15-4c2f-8a27-b000efa55f36"), true, "Dr. A. Sharma" },
                    { new Guid("bfa4ca73-d0f7-4eba-bfa9-cc8a3b7ff2ea"), "Specialist", new Guid("27f814e8-dc0e-4bab-a262-942002d686b2"), true, "Dr. B. Kumar" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Clinics");

            migrationBuilder.DropTable(
                name: "Doctors");
        }
    }
}
