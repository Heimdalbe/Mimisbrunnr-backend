using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mimisbrunnr.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Verkiezingsmodule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "SuperSchacht",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(4187),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 506, DateTimeKind.Utc).AddTicks(5832));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "SuperSchacht",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(3893),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 506, DateTimeKind.Utc).AddTicks(5264));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Sponsor",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 836, DateTimeKind.Utc).AddTicks(4988),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 511, DateTimeKind.Utc).AddTicks(1057));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Sponsor",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 836, DateTimeKind.Utc).AddTicks(4710),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 511, DateTimeKind.Utc).AddTicks(505));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "SocialType",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(9180),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(8746));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "SocialType",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(8911),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(8263));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Social",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(5329),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(1879));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Social",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(5000),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(1248));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "PraesidiumTerm",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(9766),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 507, DateTimeKind.Utc).AddTicks(6838));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PraesidiumTerm",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(9437),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 507, DateTimeKind.Utc).AddTicks(6213));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "PraesidiumRole",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(8213),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 505, DateTimeKind.Utc).AddTicks(3832));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PraesidiumRole",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(7927),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 505, DateTimeKind.Utc).AddTicks(3211));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "MemberDetails",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(1945),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 504, DateTimeKind.Utc).AddTicks(681));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "MemberDetails",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(1664),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 504, DateTimeKind.Utc).AddTicks(122));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "LustrumLid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 832, DateTimeKind.Utc).AddTicks(4797),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 502, DateTimeKind.Utc).AddTicks(4556));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "LustrumLid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 832, DateTimeKind.Utc).AddTicks(4493),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 502, DateTimeKind.Utc).AddTicks(3950));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Image",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 830, DateTimeKind.Utc).AddTicks(6409),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 500, DateTimeKind.Utc).AddTicks(7669));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Image",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 830, DateTimeKind.Utc).AddTicks(6058),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 500, DateTimeKind.Utc).AddTicks(6940));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Event",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 823, DateTimeKind.Utc).AddTicks(7670),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 492, DateTimeKind.Utc).AddTicks(1465));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Event",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 823, DateTimeKind.Utc).AddTicks(7327),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 492, DateTimeKind.Utc).AddTicks(643));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Erelid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 831, DateTimeKind.Utc).AddTicks(9910),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 501, DateTimeKind.Utc).AddTicks(4111));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Erelid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 831, DateTimeKind.Utc).AddTicks(9586),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 501, DateTimeKind.Utc).AddTicks(3575));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Album",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 813, DateTimeKind.Utc).AddTicks(1053),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 471, DateTimeKind.Utc).AddTicks(8160));

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "Album",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(2026, 12, 16),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldDefaultValue: new DateOnly(2026, 10, 12));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Album",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 813, DateTimeKind.Utc).AddTicks(720),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 471, DateTimeKind.Utc).AddTicks(7530));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Account",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 809, DateTimeKind.Utc).AddTicks(7187),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 465, DateTimeKind.Utc).AddTicks(841));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Account",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 808, DateTimeKind.Utc).AddTicks(2805),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 461, DateTimeKind.Utc).AddTicks(5851));

            migrationBuilder.CreateTable(
                name: "Verkiezing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false, defaultValue: new DateOnly(2026, 12, 16)),
                    Published = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 839, DateTimeKind.Utc).AddTicks(1697)),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 839, DateTimeKind.Utc).AddTicks(2073)),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verkiezing", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Ronde",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Published = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    VerkiezingId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 837, DateTimeKind.Utc).AddTicks(4195)),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 837, DateTimeKind.Utc).AddTicks(4442)),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ronde", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ronde_Verkiezing_VerkiezingId",
                        column: x => x.VerkiezingId,
                        principalTable: "Verkiezing",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "VerkiesbareFunctie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Stembaar = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RondeId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 838, DateTimeKind.Utc).AddTicks(2401)),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 838, DateTimeKind.Utc).AddTicks(2975)),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerkiesbareFunctie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerkiesbareFunctie_Ronde_RondeId",
                        column: x => x.RondeId,
                        principalTable: "Ronde",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Kandidaat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AantalStemmen = table.Column<int>(type: "int", nullable: false),
                    VerkiesbareFunctieId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 837, DateTimeKind.Utc).AddTicks(801)),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 837, DateTimeKind.Utc).AddTicks(1099)),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kandidaat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kandidaat_VerkiesbareFunctie_VerkiesbareFunctieId",
                        column: x => x.VerkiesbareFunctieId,
                        principalTable: "VerkiesbareFunctie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Voter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    VolmachtId = table.Column<int>(type: "int", nullable: true),
                    VerkiesbareFunctieId = table.Column<int>(type: "int", nullable: true),
                    VerkiezingId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 839, DateTimeKind.Utc).AddTicks(9128)),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 839, DateTimeKind.Utc).AddTicks(9803)),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Voter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Voter_Account_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Voter_Account_VolmachtId",
                        column: x => x.VolmachtId,
                        principalTable: "Account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Voter_VerkiesbareFunctie_VerkiesbareFunctieId",
                        column: x => x.VerkiesbareFunctieId,
                        principalTable: "VerkiesbareFunctie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Voter_Verkiezing_VerkiezingId",
                        column: x => x.VerkiezingId,
                        principalTable: "Verkiezing",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Kandidaat_VerkiesbareFunctieId",
                table: "Kandidaat",
                column: "VerkiesbareFunctieId");

            migrationBuilder.CreateIndex(
                name: "IX_Ronde_VerkiezingId",
                table: "Ronde",
                column: "VerkiezingId");

            migrationBuilder.CreateIndex(
                name: "IX_VerkiesbareFunctie_RondeId",
                table: "VerkiesbareFunctie",
                column: "RondeId");

            migrationBuilder.CreateIndex(
                name: "IX_Voter_AccountId",
                table: "Voter",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Voter_VerkiesbareFunctieId",
                table: "Voter",
                column: "VerkiesbareFunctieId");

            migrationBuilder.CreateIndex(
                name: "IX_Voter_VerkiezingId",
                table: "Voter",
                column: "VerkiezingId");

            migrationBuilder.CreateIndex(
                name: "IX_Voter_VolmachtId",
                table: "Voter",
                column: "VolmachtId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kandidaat");

            migrationBuilder.DropTable(
                name: "Voter");

            migrationBuilder.DropTable(
                name: "VerkiesbareFunctie");

            migrationBuilder.DropTable(
                name: "Ronde");

            migrationBuilder.DropTable(
                name: "Verkiezing");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "SuperSchacht",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 506, DateTimeKind.Utc).AddTicks(5832),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(4187));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "SuperSchacht",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 506, DateTimeKind.Utc).AddTicks(5264),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(3893));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Sponsor",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 511, DateTimeKind.Utc).AddTicks(1057),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 836, DateTimeKind.Utc).AddTicks(4988));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Sponsor",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 511, DateTimeKind.Utc).AddTicks(505),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 836, DateTimeKind.Utc).AddTicks(4710));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "SocialType",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(8746),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(9180));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "SocialType",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(8263),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(8911));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Social",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(1879),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(5329));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Social",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 509, DateTimeKind.Utc).AddTicks(1248),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 835, DateTimeKind.Utc).AddTicks(5000));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "PraesidiumTerm",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 507, DateTimeKind.Utc).AddTicks(6838),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(9766));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PraesidiumTerm",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 507, DateTimeKind.Utc).AddTicks(6213),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 834, DateTimeKind.Utc).AddTicks(9437));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "PraesidiumRole",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 505, DateTimeKind.Utc).AddTicks(3832),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(8213));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PraesidiumRole",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 505, DateTimeKind.Utc).AddTicks(3211),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(7927));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "MemberDetails",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 504, DateTimeKind.Utc).AddTicks(681),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(1945));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "MemberDetails",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 504, DateTimeKind.Utc).AddTicks(122),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 833, DateTimeKind.Utc).AddTicks(1664));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "LustrumLid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 502, DateTimeKind.Utc).AddTicks(4556),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 832, DateTimeKind.Utc).AddTicks(4797));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "LustrumLid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 502, DateTimeKind.Utc).AddTicks(3950),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 832, DateTimeKind.Utc).AddTicks(4493));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Image",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 500, DateTimeKind.Utc).AddTicks(7669),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 830, DateTimeKind.Utc).AddTicks(6409));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Image",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 500, DateTimeKind.Utc).AddTicks(6940),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 830, DateTimeKind.Utc).AddTicks(6058));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Event",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 492, DateTimeKind.Utc).AddTicks(1465),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 823, DateTimeKind.Utc).AddTicks(7670));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Event",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 492, DateTimeKind.Utc).AddTicks(643),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 823, DateTimeKind.Utc).AddTicks(7327));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Erelid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 501, DateTimeKind.Utc).AddTicks(4111),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 831, DateTimeKind.Utc).AddTicks(9910));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Erelid",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 501, DateTimeKind.Utc).AddTicks(3575),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 831, DateTimeKind.Utc).AddTicks(9586));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Album",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 471, DateTimeKind.Utc).AddTicks(8160),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 813, DateTimeKind.Utc).AddTicks(1053));

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "Album",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(2026, 10, 12),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldDefaultValue: new DateOnly(2026, 12, 16));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Album",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 471, DateTimeKind.Utc).AddTicks(7530),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 813, DateTimeKind.Utc).AddTicks(720));

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Account",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 465, DateTimeKind.Utc).AddTicks(841),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 809, DateTimeKind.Utc).AddTicks(7187));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Account",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2026, 10, 12, 14, 52, 44, 461, DateTimeKind.Utc).AddTicks(5851),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValue: new DateTime(2026, 12, 16, 1, 47, 41, 808, DateTimeKind.Utc).AddTicks(2805));
        }
    }
}
