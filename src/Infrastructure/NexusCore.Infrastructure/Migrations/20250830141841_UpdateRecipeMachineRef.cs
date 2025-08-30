using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRecipeMachineRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the existing foreign key constraint that uses MachineId
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_Machines_MachineId",
                table: "Recipes");

            // Drop the MachineId index
            migrationBuilder.DropIndex(
                name: "IX_Recipes_MachineId",
                table: "Recipes");

            // Drop the nullable MachineId column
            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "Recipes");

            // Make MachineRef required (non-nullable)
            migrationBuilder.AlterColumn<Guid>(
                name: "MachineRef",
                table: "Recipes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            // Add the foreign key constraint using MachineRef
            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_Machines_MachineRef",
                table: "Recipes",
                column: "MachineRef",
                principalTable: "Machines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the foreign key constraint that uses MachineRef
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_Machines_MachineRef",
                table: "Recipes");

            // Make MachineRef nullable again
            migrationBuilder.AlterColumn<Guid>(
                name: "MachineRef",
                table: "Recipes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            // Add back the MachineId column
            migrationBuilder.AddColumn<Guid>(
                name: "MachineId",
                table: "Recipes",
                type: "uniqueidentifier",
                nullable: true);

            // Add back the index on MachineId
            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MachineId",
                table: "Recipes",
                column: "MachineId");

            // Add back the foreign key constraint using MachineId
            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_Machines_MachineId",
                table: "Recipes",
                column: "MachineId",
                principalTable: "Machines",
                principalColumn: "Id");
        }
    }
}