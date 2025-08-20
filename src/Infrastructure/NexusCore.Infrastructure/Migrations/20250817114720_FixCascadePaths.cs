using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the existing FK with SET NULL that causes the circular reference
            migrationBuilder.DropForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines");

            // Re-add it with NO ACTION to prevent cycles in cascade paths
            migrationBuilder.AddForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines",
                column: "RecipeRef",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            // Also fix the other problematic foreign key
            migrationBuilder.DropForeignKey(
                name: "FK_MachineOperationLogs_Recipes_MachineOperationLog_RecipeRef",
                table: "MachineOperationLogs");

            migrationBuilder.AddForeignKey(
                name: "FK_MachineOperationLogs_Recipes_MachineOperationLog_RecipeRef",
                table: "MachineOperationLogs",
                column: "MachineOperationLog_RecipeRef",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restore original foreign keys
            migrationBuilder.DropForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines");

            migrationBuilder.AddForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines",
                column: "RecipeRef",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.DropForeignKey(
                name: "FK_MachineOperationLogs_Recipes_MachineOperationLog_RecipeRef",
                table: "MachineOperationLogs");

            migrationBuilder.AddForeignKey(
                name: "FK_MachineOperationLogs_Recipes_MachineOperationLog_RecipeRef",
                table: "MachineOperationLogs",
                column: "MachineOperationLog_RecipeRef",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
