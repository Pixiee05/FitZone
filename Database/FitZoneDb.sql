IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [Equipment] (
        [EquipmentId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Category] nvarchar(50) NOT NULL,
        [Quantity] int NOT NULL,
        [Condition] nvarchar(20) NOT NULL,
        [LastMaintenanceDate] datetime2 NULL,
        CONSTRAINT [PK_Equipment] PRIMARY KEY ([EquipmentId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [MembershipPlans] (
        [MembershipPlanId] int NOT NULL IDENTITY,
        [PlanName] nvarchar(50) NOT NULL,
        [DurationMonths] int NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [Description] nvarchar(250) NULL,
        CONSTRAINT [PK_MembershipPlans] PRIMARY KEY ([MembershipPlanId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [Trainers] (
        [TrainerId] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [PhoneNumber] nvarchar(max) NOT NULL,
        [Specialization] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Trainers] PRIMARY KEY ([TrainerId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [Members] (
        [MemberId] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [PhoneNumber] nvarchar(max) NOT NULL,
        [Gender] nvarchar(10) NULL,
        [DateOfBirth] datetime2 NULL,
        [JoinDate] datetime2 NOT NULL,
        [MembershipStatus] nvarchar(20) NOT NULL,
        [MembershipPlanId] int NULL,
        CONSTRAINT [PK_Members] PRIMARY KEY ([MemberId]),
        CONSTRAINT [FK_Members_MembershipPlans_MembershipPlanId] FOREIGN KEY ([MembershipPlanId]) REFERENCES [MembershipPlans] ([MembershipPlanId]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [TrainingClasses] (
        [TrainingClassId] int NOT NULL IDENTITY,
        [ClassName] nvarchar(100) NOT NULL,
        [Description] nvarchar(250) NULL,
        [ScheduleDateTime] datetime2 NOT NULL,
        [DurationMinutes] int NOT NULL,
        [Capacity] int NOT NULL,
        [Location] nvarchar(100) NULL,
        [TrainerId] int NULL,
        CONSTRAINT [PK_TrainingClasses] PRIMARY KEY ([TrainingClassId]),
        CONSTRAINT [FK_TrainingClasses_Trainers_TrainerId] FOREIGN KEY ([TrainerId]) REFERENCES [Trainers] ([TrainerId]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [Attendances] (
        [AttendanceId] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [CheckInTime] datetime2 NOT NULL,
        [CheckOutTime] datetime2 NULL,
        CONSTRAINT [PK_Attendances] PRIMARY KEY ([AttendanceId]),
        CONSTRAINT [FK_Attendances_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([MemberId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE TABLE [ClassBookings] (
        [ClassBookingId] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [TrainingClassId] int NOT NULL,
        [BookingDate] datetime2 NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_ClassBookings] PRIMARY KEY ([ClassBookingId]),
        CONSTRAINT [FK_ClassBookings_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([MemberId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ClassBookings_TrainingClasses_TrainingClassId] FOREIGN KEY ([TrainingClassId]) REFERENCES [TrainingClasses] ([TrainingClassId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attendances_MemberId] ON [Attendances] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassBookings_MemberId] ON [ClassBookings] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassBookings_TrainingClassId] ON [ClassBookings] ([TrainingClassId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_MembershipPlanId] ON [Members] ([MembershipPlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TrainingClasses_TrainerId] ON [TrainingClasses] ([TrainerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127103349_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127103349_InitialCreate', N'10.0.15');
END;

COMMIT;
GO

