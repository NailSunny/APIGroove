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
CREATE TABLE [Halls] (
    [Id_hall] int NOT NULL IDENTITY,
    [Number_hall] nvarchar(max) NULL,
    [Is_Rentable] bit NOT NULL,
    CONSTRAINT [PK_Halls] PRIMARY KEY ([Id_hall])
);

CREATE TABLE [Trainers] (
    [Id_trainer] int NOT NULL IDENTITY,
    [Name_trainer] nvarchar(max) NULL,
    [Familia_trainer] nvarchar(max) NULL,
    [Photo] nvarchar(max) NULL,
    [Information] nvarchar(max) NULL,
    CONSTRAINT [PK_Trainers] PRIMARY KEY ([Id_trainer])
);

CREATE TABLE [TypeClasses] (
    [Id_type] int NOT NULL IDENTITY,
    [Name_type] nvarchar(max) NULL,
    [Discription] nvarchar(max) NULL,
    CONSTRAINT [PK_TypeClasses] PRIMARY KEY ([Id_type])
);

CREATE TABLE [Users] (
    [Id_user] int NOT NULL IDENTITY,
    [Name_user] nvarchar(max) NULL,
    [Familia_user] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Phone] nvarchar(max) NULL,
    [Photo] nvarchar(max) NULL,
    [Password] nvarchar(max) NULL,
    [Balance] int NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id_user])
);

CREATE TABLE [Abonements] (
    [Id_abonement] int NOT NULL IDENTITY,
    [Name_abonement] nvarchar(max) NULL,
    [Id_type] int NOT NULL,
    [Is_private] bit NOT NULL,
    [Duration] nvarchar(max) NULL,
    [Price] int NOT NULL,
    [Photo] nvarchar(max) NULL,
    [Kol_classes] int NOT NULL,
    CONSTRAINT [PK_Abonements] PRIMARY KEY ([Id_abonement]),
    CONSTRAINT [FK_Abonements_TypeClasses_Id_type] FOREIGN KEY ([Id_type]) REFERENCES [TypeClasses] ([Id_type]) ON DELETE NO ACTION
);

CREATE TABLE [GroupClasses] (
    [Id_group_class] int NOT NULL IDENTITY,
    [Id_type] int NOT NULL,
    [Id_trainer] int NOT NULL,
    [DateTime_start] datetime2 NOT NULL,
    [Duration] int NOT NULL,
    [Id_hall] int NOT NULL,
    CONSTRAINT [PK_GroupClasses] PRIMARY KEY ([Id_group_class]),
    CONSTRAINT [FK_GroupClasses_Halls_Id_hall] FOREIGN KEY ([Id_hall]) REFERENCES [Halls] ([Id_hall]) ON DELETE CASCADE,
    CONSTRAINT [FK_GroupClasses_Trainers_Id_trainer] FOREIGN KEY ([Id_trainer]) REFERENCES [Trainers] ([Id_trainer]) ON DELETE CASCADE,
    CONSTRAINT [FK_GroupClasses_TypeClasses_Id_type] FOREIGN KEY ([Id_type]) REFERENCES [TypeClasses] ([Id_type]) ON DELETE CASCADE
);

CREATE TABLE [ArendaHalls] (
    [Id_arenda] int NOT NULL IDENTITY,
    [Id_user] int NOT NULL,
    [Id_hall] int NOT NULL,
    [Date_start] datetime2 NOT NULL,
    [Date_end] datetime2 NOT NULL,
    [Date_arenda] datetime2 NOT NULL,
    [Price_hour] int NOT NULL,
    [Sum] int NOT NULL,
    [Is_busy] bit NOT NULL,
    CONSTRAINT [PK_ArendaHalls] PRIMARY KEY ([Id_arenda]),
    CONSTRAINT [FK_ArendaHalls_Halls_Id_hall] FOREIGN KEY ([Id_hall]) REFERENCES [Halls] ([Id_hall]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArendaHalls_Users_Id_user] FOREIGN KEY ([Id_user]) REFERENCES [Users] ([Id_user]) ON DELETE CASCADE
);

CREATE TABLE [PersClasses] (
    [Id_pers_class] int NOT NULL IDENTITY,
    [Id_user] int NOT NULL,
    [Id_trainer] int NOT NULL,
    [Id_type] int NOT NULL,
    [Date_pers_class] datetime2 NOT NULL,
    [Id_hall] int NOT NULL,
    CONSTRAINT [PK_PersClasses] PRIMARY KEY ([Id_pers_class]),
    CONSTRAINT [FK_PersClasses_Halls_Id_hall] FOREIGN KEY ([Id_hall]) REFERENCES [Halls] ([Id_hall]) ON DELETE CASCADE,
    CONSTRAINT [FK_PersClasses_Trainers_Id_trainer] FOREIGN KEY ([Id_trainer]) REFERENCES [Trainers] ([Id_trainer]) ON DELETE CASCADE,
    CONSTRAINT [FK_PersClasses_TypeClasses_Id_type] FOREIGN KEY ([Id_type]) REFERENCES [TypeClasses] ([Id_type]) ON DELETE CASCADE,
    CONSTRAINT [FK_PersClasses_Users_Id_user] FOREIGN KEY ([Id_user]) REFERENCES [Users] ([Id_user]) ON DELETE CASCADE
);

CREATE TABLE [Purchases] (
    [Id_purchase] int NOT NULL IDENTITY,
    [Id_user] int NOT NULL,
    [Summa] int NOT NULL,
    [Date_purchase] datetime2 NOT NULL,
    [Discount] int NULL,
    CONSTRAINT [PK_Purchases] PRIMARY KEY ([Id_purchase]),
    CONSTRAINT [FK_Purchases_Users_Id_user] FOREIGN KEY ([Id_user]) REFERENCES [Users] ([Id_user]) ON DELETE CASCADE
);

CREATE TABLE [ActiveAbonements] (
    [Id_active] int NOT NULL IDENTITY,
    [Id_user] int NOT NULL,
    [Id_abonement] int NOT NULL,
    [Ostatok] int NOT NULL,
    [Date_activation] datetime2 NOT NULL,
    [Date_end] datetime2 NOT NULL,
    CONSTRAINT [PK_ActiveAbonements] PRIMARY KEY ([Id_active]),
    CONSTRAINT [FK_ActiveAbonements_Abonements_Id_abonement] FOREIGN KEY ([Id_abonement]) REFERENCES [Abonements] ([Id_abonement]) ON DELETE CASCADE,
    CONSTRAINT [FK_ActiveAbonements_Users_Id_user] FOREIGN KEY ([Id_user]) REFERENCES [Users] ([Id_user]) ON DELETE CASCADE
);

CREATE TABLE [CartItems] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [AbonementId] int NOT NULL,
    [Quantity] int NOT NULL,
    CONSTRAINT [PK_CartItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CartItems_Abonements_AbonementId] FOREIGN KEY ([AbonementId]) REFERENCES [Abonements] ([Id_abonement]) ON DELETE CASCADE,
    CONSTRAINT [FK_CartItems_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id_user]) ON DELETE CASCADE
);

CREATE TABLE [Sostavs] (
    [Id_sostav] int NOT NULL IDENTITY,
    [Id_purchase] int NOT NULL,
    [Id_abonement] int NOT NULL,
    [Kol] int NOT NULL,
    CONSTRAINT [PK_Sostavs] PRIMARY KEY ([Id_sostav]),
    CONSTRAINT [FK_Sostavs_Abonements_Id_abonement] FOREIGN KEY ([Id_abonement]) REFERENCES [Abonements] ([Id_abonement]) ON DELETE CASCADE,
    CONSTRAINT [FK_Sostavs_Purchases_Id_purchase] FOREIGN KEY ([Id_purchase]) REFERENCES [Purchases] ([Id_purchase]) ON DELETE CASCADE
);

CREATE TABLE [RegistryLists] (
    [Id_registry] int NOT NULL IDENTITY,
    [Id_user] int NOT NULL,
    [Id_class] int NOT NULL,
    [Id_active] int NOT NULL,
    [Date_registry] datetime2 NOT NULL,
    CONSTRAINT [PK_RegistryLists] PRIMARY KEY ([Id_registry]),
    CONSTRAINT [FK_RegistryLists_ActiveAbonements_Id_active] FOREIGN KEY ([Id_active]) REFERENCES [ActiveAbonements] ([Id_active]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistryLists_GroupClasses_Id_class] FOREIGN KEY ([Id_class]) REFERENCES [GroupClasses] ([Id_group_class]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistryLists_Users_Id_user] FOREIGN KEY ([Id_user]) REFERENCES [Users] ([Id_user]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Abonements_Id_type] ON [Abonements] ([Id_type]);

CREATE INDEX [IX_ActiveAbonements_Id_abonement] ON [ActiveAbonements] ([Id_abonement]);

CREATE INDEX [IX_ActiveAbonements_Id_user] ON [ActiveAbonements] ([Id_user]);

CREATE INDEX [IX_ArendaHalls_Id_hall] ON [ArendaHalls] ([Id_hall]);

CREATE INDEX [IX_ArendaHalls_Id_user] ON [ArendaHalls] ([Id_user]);

CREATE INDEX [IX_CartItems_AbonementId] ON [CartItems] ([AbonementId]);

CREATE INDEX [IX_CartItems_UserId] ON [CartItems] ([UserId]);

CREATE INDEX [IX_GroupClasses_Id_hall] ON [GroupClasses] ([Id_hall]);

CREATE INDEX [IX_GroupClasses_Id_trainer] ON [GroupClasses] ([Id_trainer]);

CREATE INDEX [IX_GroupClasses_Id_type] ON [GroupClasses] ([Id_type]);

CREATE INDEX [IX_PersClasses_Id_hall] ON [PersClasses] ([Id_hall]);

CREATE INDEX [IX_PersClasses_Id_trainer] ON [PersClasses] ([Id_trainer]);

CREATE INDEX [IX_PersClasses_Id_type] ON [PersClasses] ([Id_type]);

CREATE INDEX [IX_PersClasses_Id_user] ON [PersClasses] ([Id_user]);

CREATE INDEX [IX_Purchases_Id_user] ON [Purchases] ([Id_user]);

CREATE INDEX [IX_RegistryLists_Id_active] ON [RegistryLists] ([Id_active]);

CREATE INDEX [IX_RegistryLists_Id_class] ON [RegistryLists] ([Id_class]);

CREATE INDEX [IX_RegistryLists_Id_user] ON [RegistryLists] ([Id_user]);

CREATE INDEX [IX_Sostavs_Id_abonement] ON [Sostavs] ([Id_abonement]);

CREATE INDEX [IX_Sostavs_Id_purchase] ON [Sostavs] ([Id_purchase]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250523203958_first', N'9.0.0');

ALTER TABLE [Users] ADD [Role] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Users] ADD [TrainerId] int NULL;

CREATE UNIQUE INDEX [IX_Users_TrainerId] ON [Users] ([TrainerId]) WHERE [TrainerId] IS NOT NULL;

ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Trainers_TrainerId] FOREIGN KEY ([TrainerId]) REFERENCES [Trainers] ([Id_trainer]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260429124237_AddRolesAndTrainerLink', N'9.0.0');

COMMIT;
GO

