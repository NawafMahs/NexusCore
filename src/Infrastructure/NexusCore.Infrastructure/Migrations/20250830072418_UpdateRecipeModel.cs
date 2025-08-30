using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRecipeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines");

            migrationBuilder.DropIndex(
                name: "IX_Machines_RecipeRef",
                table: "Machines");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyRef",
                table: "Recipes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MachineRef",
                table: "Recipes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentRecipeId",
                table: "Machines",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Machines_CurrentRecipeId",
                table: "Machines",
                column: "CurrentRecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Machines_Recipes_CurrentRecipeId",
                table: "Machines",
                column: "CurrentRecipeId",
                principalTable: "Recipes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Machines_Recipes_CurrentRecipeId",
                table: "Machines");

            migrationBuilder.DropIndex(
                name: "IX_Machines_CurrentRecipeId",
                table: "Machines");

            migrationBuilder.DropColumn(
                name: "CompanyRef",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MachineRef",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "CurrentRecipeId",
                table: "Machines");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_RecipeRef",
                table: "Machines",
                column: "RecipeRef");

            migrationBuilder.AddForeignKey(
                name: "FK_Machines_Recipes_RecipeRef",
                table: "Machines",
                column: "RecipeRef",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
