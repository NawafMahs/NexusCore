-- Script to rename MachineTypeId column to MachineTypeRef in Machines table
-- This script should be run against the NexusCoreDb database

USE NexusCoreDb;
GO

-- Check if the column exists before renaming
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
           WHERE TABLE_NAME = 'Machines' AND COLUMN_NAME = 'MachineTypeId')
BEGIN
    -- Rename the column from MachineTypeId to MachineTypeRef
    EXEC sp_rename 'Machines.MachineTypeId', 'MachineTypeRef', 'COLUMN';
    
    PRINT 'Column MachineTypeId has been successfully renamed to MachineTypeRef in Machines table.';
END
ELSE
BEGIN
    PRINT 'Column MachineTypeId does not exist in Machines table.';
END
GO

-- Verify the change
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
           WHERE TABLE_NAME = 'Machines' AND COLUMN_NAME = 'MachineTypeRef')
BEGIN
    PRINT 'Verification: Column MachineTypeRef exists in Machines table.';
END
ELSE
BEGIN
    PRINT 'ERROR: Column MachineTypeRef was not created successfully.';
END
GO


