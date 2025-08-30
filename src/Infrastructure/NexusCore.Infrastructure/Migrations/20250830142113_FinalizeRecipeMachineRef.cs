using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FinalizeRecipeMachineRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Try to drop the foreign key constraint that uses MachineId, but handle if it doesn't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Recipes_Machines_MachineId')
                BEGIN
                    ALTER TABLE [Recipes] DROP CONSTRAINT [FK_Recipes_Machines_MachineId]
                END
            ");

            // Try to drop the index on MachineId, but handle if it doesn't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Recipes_MachineId' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    DROP INDEX [IX_Recipes_MachineId] ON [Recipes]
                END
            ");

            // Try to drop the MachineId column, but handle if it doesn't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE name = 'MachineId' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    ALTER TABLE [Recipes] DROP COLUMN [MachineId]
                END
            ");

            // Create index on MachineRef if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Recipes_MachineRef' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    CREATE INDEX [IX_Recipes_MachineRef] ON [Recipes] ([MachineRef])
                END
            ");

            // Add the foreign key constraint using MachineRef if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Recipes_Machines_MachineRef')
                BEGIN
                    ALTER TABLE [Recipes] ADD CONSTRAINT [FK_Recipes_Machines_MachineRef] FOREIGN KEY ([MachineRef]) REFERENCES [Machines] ([Id]) ON DELETE NO ACTION
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Try to drop the foreign key constraint that uses MachineRef, but handle if it doesn't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Recipes_Machines_MachineRef')
                BEGIN
                    ALTER TABLE [Recipes] DROP CONSTRAINT [FK_Recipes_Machines_MachineRef]
                END
            ");

            // Try to drop the index on MachineRef, but handle if it doesn't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Recipes_MachineRef' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    DROP INDEX [IX_Recipes_MachineRef] ON [Recipes]
                END
            ");

            // Add back the MachineId column if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'MachineId' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    ALTER TABLE [Recipes] ADD [MachineId] uniqueidentifier NULL
                END
            ");

            // Create index on MachineId if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Recipes_MachineId' AND object_id = OBJECT_ID('Recipes'))
                BEGIN
                    CREATE INDEX [IX_Recipes_MachineId] ON [Recipes] ([MachineId])
                END
            ");

            // Add back the foreign key constraint using MachineId if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Recipes_Machines_MachineId')
                BEGIN
                    ALTER TABLE [Recipes] ADD CONSTRAINT [FK_Recipes_Machines_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machines] ([Id])
                END
            ");
        }
    }
}