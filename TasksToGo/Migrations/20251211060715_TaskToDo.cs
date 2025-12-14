using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TasksToGo.Migrations
{
    /// <inheritdoc />
    public partial class TaskToDo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "todoTasks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 12, 11, 6, 7, 14, 991, DateTimeKind.Utc).AddTicks(2640),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 12, 8, 5, 58, 53, 723, DateTimeKind.Utc).AddTicks(1494));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TaskCategories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 12, 11, 6, 7, 14, 991, DateTimeKind.Utc).AddTicks(476),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 12, 8, 5, 58, 53, 721, DateTimeKind.Utc).AddTicks(8764));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "todoTasks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 12, 8, 5, 58, 53, 723, DateTimeKind.Utc).AddTicks(1494),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 12, 11, 6, 7, 14, 991, DateTimeKind.Utc).AddTicks(2640));

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TaskCategories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 12, 8, 5, 58, 53, 721, DateTimeKind.Utc).AddTicks(8764),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 12, 11, 6, 7, 14, 991, DateTimeKind.Utc).AddTicks(476));
        }
    }
}
