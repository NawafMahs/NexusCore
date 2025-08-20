using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMTIMachine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "VibrationIntensity",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "VibrationHeaterTemperature",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TankTemperature",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PouringGoal",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PedalPiggyRotation",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<bool>(
                name: "PedalEnabled",
                table: "Recipes",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<decimal>(
                name: "MoldHeaterTemperature",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MixerSpeed",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "HeatingGoal",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "FountainTemperature",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<bool>(
                name: "FountainEnabled",
                table: "Recipes",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<decimal>(
                name: "CoolingGoal",
                table: "Recipes",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "MTIMachines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MachineId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "معرف الآلة الفريد مثل ESP32_TEMP_CONTROL_001"),
                    MachineName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "اسم الآلة المعروض"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "وصف الآلة"),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "موقع الآلة"),
                    ConnectionType = table.Column<int>(type: "int", nullable: false, comment: "نوع الاتصال: 0=TcpIp, 1=Serial, 2=Usb"),
                    ConnectionDetails = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, comment: "تفاصيل الاتصال بتنسيق نصي"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "حالة الآلة: 0=Registered, 1=Connected, 2=Disconnected, 3=Error, 4=Maintenance, 5=Offline"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "هل الآلة نشطة في النظام"),
                    RegisteredAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "تاريخ تسجيل الآلة في النظام"),
                    RegisteredBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "النظام", comment: "من قام بتسجيل الآلة"),
                    LastConnectedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "تاريخ آخر اتصال ناجح"),
                    LastDisconnectedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "تاريخ آخر قطع اتصال"),
                    ConnectionCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "عدد مرات الاتصال الناجح"),
                    TotalUptimeMinutes = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L, comment: "إجمالي وقت التشغيل بالدقائق"),
                    LastErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "آخر رسالة خطأ"),
                    LastErrorAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "تاريخ آخر خطأ"),
                    FirmwareVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "إصدار البرنامج الثابت للآلة"),
                    AdditionalInfo = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "معلومات إضافية بتنسيق JSON"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "تاريخ الإنشاء"),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "تاريخ آخر تعديل")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MTIMachines", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MTIMachines_IsActive",
                table: "MTIMachines",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MTIMachines_LastConnectedAt",
                table: "MTIMachines",
                column: "LastConnectedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MTIMachines_MachineId",
                table: "MTIMachines",
                column: "MachineId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MTIMachines_RegisteredAt",
                table: "MTIMachines",
                column: "RegisteredAt");

            migrationBuilder.CreateIndex(
                name: "IX_MTIMachines_Status",
                table: "MTIMachines",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MTIMachines");

            migrationBuilder.AlterColumn<decimal>(
                name: "VibrationIntensity",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "VibrationHeaterTemperature",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "TankTemperature",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "PouringGoal",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "PedalPiggyRotation",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<bool>(
                name: "PedalEnabled",
                table: "Recipes",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MoldHeaterTemperature",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "MixerSpeed",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "HeatingGoal",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "FountainTemperature",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<bool>(
                name: "FountainEnabled",
                table: "Recipes",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CoolingGoal",
                table: "Recipes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);
        }
    }
}
