using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TailorShopManage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StageName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkStages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkerTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkerId = table.Column<int>(type: "int", nullable: false),
                    WorkStageId = table.Column<int>(type: "int", nullable: false),
                    WorkDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerTasks_WorkStages_WorkStageId",
                        column: x => x.WorkStageId,
                        principalTable: "WorkStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkerTasks_Workers_WorkerId",
                        column: x => x.WorkerId,
                        principalTable: "Workers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "WorkStages",
                columns: new[] { "Id", "Code", "CreatedDate", "Description", "IsActive", "StageName", "UnitPrice", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "CS001", new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(4330), "Công đoạn cắt vải theo mẫu", true, "Cắt vải", 5000m, null },
                    { 2, "CS002", new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(4434), "Công đoạn may các đường chính", true, "May cơ bản", 8000m, null },
                    { 3, "CS003", new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(4436), "Công đoạn khóa khâu", true, "Khóa khâu", 3000m, null },
                    { 4, "CS004", new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(4438), "Công đoạn ủi và hoàn thiện", true, "Ủi quần áo", 4000m, null }
                });

            migrationBuilder.InsertData(
                table: "Workers",
                columns: new[] { "Id", "Address", "Code", "CreatedDate", "Email", "FullName", "HireDate", "IsActive", "Phone", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "123 Nguyễn Hữu Cảnh, Bình Thạnh, TP.HCM", "NV001", new DateTime(2026, 4, 26, 12, 41, 35, 769, DateTimeKind.Local).AddTicks(9216), "nvana@email.com", "Nguyễn Văn A", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "0912345678", null },
                    { 2, "456 Phan Xích Long, Phú Nhuận, TP.HCM", "NV002", new DateTime(2026, 4, 26, 12, 41, 35, 769, DateTimeKind.Local).AddTicks(9324), "nvanb@email.com", "Trần Thị B", new DateTime(2023, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "0913456789", null },
                    { 3, "789 Đường Láng, Đống Đa, Hà Nội", "NV003", new DateTime(2026, 4, 26, 12, 41, 35, 769, DateTimeKind.Local).AddTicks(9326), "nvanc@email.com", "Lê Văn C", new DateTime(2023, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "0914567890", null }
                });

            migrationBuilder.InsertData(
                table: "WorkerTasks",
                columns: new[] { "Id", "CreatedDate", "Notes", "Quantity", "TotalAmount", "UnitPrice", "UpdatedDate", "WorkDate", "WorkStageId", "WorkerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(5536), "Cắt vải cho áo sơ mi", 10, 50000m, 5000m, null, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(5628), "May cơ bản áo sơ mi", 8, 64000m, 8000m, null, new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 3, new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(5631), "Khóa khâu", 15, 45000m, 3000m, null, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2 },
                    { 4, new DateTime(2026, 4, 26, 12, 41, 35, 770, DateTimeKind.Local).AddTicks(5633), "Ủi quần áo hoàn thiện", 12, 48000m, 4000m, null, new DateTime(2024, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Workers_Code",
                table: "Workers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTasks_WorkerId",
                table: "WorkerTasks",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTasks_WorkStageId",
                table: "WorkerTasks",
                column: "WorkStageId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkStages_Code",
                table: "WorkStages",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkerTasks");

            migrationBuilder.DropTable(
                name: "WorkStages");

            migrationBuilder.DropTable(
                name: "Workers");
        }
    }
}
