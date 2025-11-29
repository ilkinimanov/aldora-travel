using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AldoraTravel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "destinations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title_en = table.Column<string>(type: "text", nullable: true),
                    Title_ru = table.Column<string>(type: "text", nullable: true),
                    Title_tr = table.Column<string>(type: "text", nullable: true),
                    Country_en = table.Column<string>(type: "text", nullable: true),
                    Country_ru = table.Column<string>(type: "text", nullable: true),
                    Country_tr = table.Column<string>(type: "text", nullable: true),
                    City_en = table.Column<string>(type: "text", nullable: true),
                    City_ru = table.Column<string>(type: "text", nullable: true),
                    City_tr = table.Column<string>(type: "text", nullable: true),
                    ImagePath = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_destinations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ImagePath = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "travel",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title_en = table.Column<string>(type: "text", nullable: true),
                    Title_ru = table.Column<string>(type: "text", nullable: true),
                    Title_tr = table.Column<string>(type: "text", nullable: true),
                    Description_en = table.Column<string>(type: "text", nullable: true),
                    Description_ru = table.Column<string>(type: "text", nullable: true),
                    Description_tr = table.Column<string>(type: "text", nullable: true),
                    Price_en = table.Column<decimal>(type: "numeric", nullable: false),
                    Price_ru = table.Column<decimal>(type: "numeric", nullable: false),
                    Price_tr = table.Column<decimal>(type: "numeric", nullable: false),
                    ImagePath = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_travel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "destinations");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "travel");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
