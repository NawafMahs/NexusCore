-- NexusCore Database Seed Data
-- This script will populate the database with initial data

USE NexusCoreDb;
GO

-- Check if data already exists to avoid duplicates
IF NOT EXISTS (SELECT 1 FROM Companies)
BEGIN
    PRINT '🌱 Seeding Companies...';
    
    INSERT INTO Companies (Id, Name, Address, PhoneNumber, Email, IsActive, CreatedAt, UpdatedAt)
    VALUES 
        (NEWID(), 'NexusCore Industries', '123 Industrial Park, Tech City, TC 12345', '15550123', 'info@nexuscore.com', 1, GETUTCDATE(), NULL);
    
    PRINT '✅ Companies seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Companies already exist, skipping...';
END

-- Seed Branches
IF NOT EXISTS (SELECT 1 FROM Branches)
BEGIN
    PRINT '🌱 Seeding Branches...';
    
    DECLARE @CompanyId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Companies);
    
    INSERT INTO Branches (Id, Name, Address, PhoneNumber, Email, CompanyId, IsActive, CreatedAt, UpdatedAt)
    VALUES 
        (NEWID(), 'Main Production Facility', '456 Factory Street, Production City, PC 67890', '15550456', 'production@nexuscore.com', @CompanyId, 1, GETUTCDATE(), NULL);
    
    PRINT '✅ Branches seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Branches already exist, skipping...';
END

-- Seed Machine Types
IF NOT EXISTS (SELECT 1 FROM MachineTypes)
BEGIN
    PRINT '🌱 Seeding Machine Types...';
    
    INSERT INTO MachineTypes (Id, TypeName, Description, IsActive, CreatedAt, UpdatedAt, MaxOperatingTemp, MinOperatingTemp, MaintenanceIntervalHours, MaxPowerCapacity, Weight, Manufacturer, ModelSeries, VoltageRange, FrequencyRange, Dimensions, SafetyFeatures, MaintenanceRequirements)
    VALUES 
        (NEWID(), 'Ice Cream Machine', 'Industrial ice cream production machine', 1, GETUTCDATE(), NULL, 85.00, -5.00, 720, 5000.00, 2500.00, 'NexusCore', 'ICM-2000-Pro', '220-240V', '50-60Hz', '200x150x180cm', 'Emergency stop, Safety covers, Temperature sensors', 'Daily cleaning, Weekly maintenance check'),
        (NEWID(), 'Frozen Yogurt Machine', 'Frozen yogurt production machine', 1, GETUTCDATE(), NULL, 80.00, -3.00, 720, 4500.00, 2200.00, 'NexusCore', 'FYM-1800-Pro', '220-240V', '50-60Hz', '180x140x170cm', 'Emergency stop, Safety covers, Temperature sensors', 'Daily cleaning, Weekly maintenance check'),
        (NEWID(), 'Sorbet Machine', 'Sorbet production machine', 1, GETUTCDATE(), NULL, 75.00, -8.00, 720, 4000.00, 2000.00, 'NexusCore', 'SM-1600-Pro', '220-240V', '50-60Hz', '160x130x160cm', 'Emergency stop, Safety covers, Temperature sensors', 'Daily cleaning, Weekly maintenance check');
    
    PRINT '✅ Machine Types seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Machine Types already exist, skipping...';
END

-- Seed Machines
IF NOT EXISTS (SELECT 1 FROM Machines)
BEGIN
    PRINT '🌱 Seeding Machines...';
    
    DECLARE @BranchId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Branches);
    DECLARE @MachineTypeId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM MachineTypes);
    
    INSERT INTO Machines (Id, Name, SerialNumber, ModelNumber, BranchRef, MachineTypeRef, IsActive, CreatedDate, Status, LastMaintenanceDate, NextMaintenanceDate)
    VALUES 
        (NEWID(), 'ICM-001', 'SN-ICM-001-2024', 'ICM-2000-Pro', @BranchId, @MachineTypeId, 1, GETUTCDATE(), 1, GETUTCDATE(), DATEADD(HOUR, 720, GETUTCDATE()));
    
    PRINT '✅ Machines seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Machines already exist, skipping...';
END

-- Seed Sensors
IF NOT EXISTS (SELECT 1 FROM Sensors)
BEGIN
    PRINT '🌱 Seeding Sensors...';
    
    DECLARE @MachineId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Machines);
    
    INSERT INTO Sensors (Id, SensorType, Name, ModBusAddress, UnitType, IsActive, CreatedAt, CalibrationIntervalDays)
    VALUES 
        (NEWID(), 1, 'Tank Bottom Temperature', 8, 1, 1, GETUTCDATE(), 180),
        (NEWID(), 2, 'Tank Wall Temperature', 9, 1, 1, GETUTCDATE(), 180),
        (NEWID(), 3, 'Pump Temperature', 10, 1, 1, GETUTCDATE(), 180),
        (NEWID(), 4, 'Fountain Temperature', 11, 1, 1, GETUTCDATE(), 180),
        (NEWID(), 5, 'Pedal Sensor', 1, 3, 1, GETUTCDATE(), 365),
        (NEWID(), 6, 'Cover Sensor', 1, 3, 1, GETUTCDATE(), 365),
        (NEWID(), 7, 'Emergency Stop', 1, 3, 1, GETUTCDATE(), 365);
    
    PRINT '✅ Sensors seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Sensors already exist, skipping...';
END

-- Seed Recipes
IF NOT EXISTS (SELECT 1 FROM Recipes)
BEGIN
    PRINT '🌱 Seeding Recipes...';
    
    DECLARE @MachineId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Machines);
    
    INSERT INTO Recipes (Id, Name, Code, IsActive, CreatedAt, HeatingTemperature, CoolingTemperature, PouringTemperature, TankTemperature, FountainTemperature, MixerSpeed, FountainEnabled, MoldHeaterTemperature, VibrationIntensity, VibrationHeaterTemperature, PedalEnabled, PedalOnTimerSeconds, PedalPiggyRotation, HeatingGoal, CoolingGoal, PouringGoal, TemperatureTolerance, EstimatedCycleTimeMinutes, Version, IsApproved)
    VALUES 
        (NEWID(), 'Classic Vanilla Ice Cream', 'VAN-001', 1, GETUTCDATE(), 85.00, -5.00, 2.00, 85.00, 2.00, 50.00, 1, 25.00, 30.00, 25.00, 0, 5, 0.00, 85.00, -5.00, 2.00, 2.00, 30, 1, 0),
        (NEWID(), 'Chocolate Ice Cream', 'CHO-001', 1, GETUTCDATE(), 85.00, -5.00, 2.00, 85.00, 2.00, 50.00, 1, 25.00, 30.00, 25.00, 0, 5, 0.00, 85.00, -5.00, 2.00, 2.00, 30, 1, 0),
        (NEWID(), 'Strawberry Ice Cream', 'STR-001', 1, GETUTCDATE(), 85.00, -5.00, 2.00, 85.00, 2.00, 50.00, 1, 25.00, 30.00, 25.00, 0, 5, 0.00, 85.00, -5.00, 2.00, 2.00, 30, 1, 0);
    
    PRINT '✅ Recipes seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Recipes already exist, skipping...';
END

-- Seed Recipe Steps
IF NOT EXISTS (SELECT 1 FROM RecipeSteps)
BEGIN
    PRINT '🌱 Seeding Recipe Steps...';
    
    DECLARE @RecipeId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Recipes WHERE Code = 'VAN-001');
    
    INSERT INTO RecipeSteps (Id, RecipeId, StepNumber, Description, Duration, Temperature, IsActive, CreatedAt)
    VALUES 
        (NEWID(), @RecipeId, 1, 'Heat milk and cream to 85°C', 300, 85.00, 1, GETUTCDATE()),
        (NEWID(), @RecipeId, 2, 'Add vanilla extract and sugar', 60, 85.00, 1, GETUTCDATE()),
        (NEWID(), @RecipeId, 3, 'Cool mixture to 2°C', 600, 2.00, 1, GETUTCDATE()),
        (NEWID(), @RecipeId, 4, 'Churn in ice cream machine', 1800, -5.00, 1, GETUTCDATE());
    
    PRINT '✅ Recipe Steps seeded successfully';
END
ELSE
BEGIN
    PRINT 'ℹ️ Recipe Steps already exist, skipping...';
END

PRINT '🎉 Database seeding completed successfully!';
GO
