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
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Action] nvarchar(max) NOT NULL,
        [EntityName] nvarchar(max) NOT NULL,
        [EntityId] nvarchar(max) NULL,
        [Details] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Crops] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Crops] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Employers] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(max) NOT NULL,
        [ContactDetails] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Employers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [ExpenseCategories] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Type] nvarchar(32) NOT NULL DEFAULT N'Expense',
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_ExpenseCategories] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [FarmerCrops] (
        [Id] uniqueidentifier NOT NULL,
        [FarmerProfileId] uniqueidentifier NOT NULL,
        [CropId] uniqueidentifier NOT NULL,
        [Area] decimal(18,2) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FarmerCrops] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [FarmingExpenses] (
        [Id] uniqueidentifier NOT NULL,
        [FarmerProfileId] uniqueidentifier NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ExpenseDate] datetime2 NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FarmingExpenses] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [FarmingSales] (
        [Id] uniqueidentifier NOT NULL,
        [FarmerProfileId] uniqueidentifier NOT NULL,
        [CropId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Quantity] decimal(18,2) NOT NULL,
        [SaleDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FarmingSales] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [GovernmentSchemes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [EligibilitySummary] nvarchar(max) NULL,
        [OfficialUrl] nvarchar(max) NOT NULL,
        [LastVerifiedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_GovernmentSchemes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [States] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_States] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Jobs] (
        [Id] uniqueidentifier NOT NULL,
        [EmployerId] uniqueidentifier NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Location] nvarchar(max) NOT NULL,
        [Salary] decimal(18,2) NULL,
        [JobType] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [IsVerified] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Jobs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Jobs_Employers_EmployerId] FOREIGN KEY ([EmployerId]) REFERENCES [Employers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [SchemeDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [SchemeId] uniqueidentifier NOT NULL,
        [DocumentName] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_SchemeDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SchemeDocuments_GovernmentSchemes_SchemeId] FOREIGN KEY ([SchemeId]) REFERENCES [GovernmentSchemes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Districts] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [StateId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Districts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Districts_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [JobApplications] (
        [Id] uniqueidentifier NOT NULL,
        [JobId] uniqueidentifier NOT NULL,
        [ApplicantUserId] uniqueidentifier NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_JobApplications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_JobApplications_Jobs_JobId] FOREIGN KEY ([JobId]) REFERENCES [Jobs] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Mandis] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [DistrictId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Mandis] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Mandis_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Villages] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [PinCode] nvarchar(max) NULL,
        [DistrictId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Villages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Villages_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [WeatherRecords] (
        [Id] uniqueidentifier NOT NULL,
        [DistrictId] uniqueidentifier NOT NULL,
        [Temperature] decimal(18,2) NOT NULL,
        [RainProbability] decimal(18,2) NOT NULL,
        [Humidity] decimal(18,2) NOT NULL,
        [ForecastDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_WeatherRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WeatherRecords_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [MandiPrices] (
        [Id] uniqueidentifier NOT NULL,
        [MandiId] uniqueidentifier NOT NULL,
        [CropId] uniqueidentifier NOT NULL,
        [MinimumPrice] decimal(18,2) NOT NULL,
        [MaximumPrice] decimal(18,2) NOT NULL,
        [ModalPrice] decimal(18,2) NOT NULL,
        [PriceDate] datetime2 NOT NULL,
        [DataSource] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_MandiPrices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MandiPrices_Crops_CropId] FOREIGN KEY ([CropId]) REFERENCES [Crops] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_MandiPrices_Mandis_MandiId] FOREIGN KEY ([MandiId]) REFERENCES [Mandis] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [LocalServiceProviders] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Phone] nvarchar(max) NULL,
        [VillageId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LocalServiceProviders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LocalServiceProviders_Villages_VillageId] FOREIGN KEY ([VillageId]) REFERENCES [Villages] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [MobileNumber] nvarchar(450) NOT NULL,
        [Email] nvarchar(450) NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [VillageId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Villages_VillageId] FOREIGN KEY ([VillageId]) REFERENCES [Villages] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [LocalServices] (
        [Id] uniqueidentifier NOT NULL,
        [ProviderId] uniqueidentifier NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [PinCode] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LocalServices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LocalServices_LocalServiceProviders_ProviderId] FOREIGN KEY ([ProviderId]) REFERENCES [LocalServiceProviders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [AIConversations] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Prompt] nvarchar(max) NOT NULL,
        [Response] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_AIConversations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AIConversations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [FarmerProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [LandArea] decimal(18,2) NOT NULL,
        [ContactInformation] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FarmerProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FarmerProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Loans] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Direction] nvarchar(max) NOT NULL,
        [PrincipalAmount] decimal(18,2) NOT NULL,
        [RepaidAmount] decimal(18,2) NOT NULL,
        [Counterparty] nvarchar(max) NOT NULL,
        [DueDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Loans_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [RefreshTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [TokenHash] nvarchar(450) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [RevokedAt] datetime2 NULL,
        [ReplacedByTokenHash] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Transactions] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Type] nvarchar(max) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ExpenseCategoryId] uniqueidentifier NOT NULL,
        [TransactionDate] datetime2 NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Transactions_ExpenseCategories_ExpenseCategoryId] FOREIGN KEY ([ExpenseCategoryId]) REFERENCES [ExpenseCategories] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Transactions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [UserPreferences] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [PreferredLanguage] nvarchar(max) NOT NULL,
        [PersonalizationEnabled] bit NOT NULL,
        [OnboardingCompleted] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_UserPreferences] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserPreferences_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [UserProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [UserType] nvarchar(max) NOT NULL,
        [Address] nvarchar(max) NULL,
        [Phone] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_UserProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [Reviews] (
        [Id] uniqueidentifier NOT NULL,
        [LocalServiceId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Rating] int NOT NULL,
        [Comment] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Reviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reviews_LocalServices_LocalServiceId] FOREIGN KEY ([LocalServiceId]) REFERENCES [LocalServices] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanRepayments] (
        [Id] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [RepaymentDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LoanRepayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanRepayments_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [Loans] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE TABLE [UserPreferenceRoles] (
        [UserPreferencesId] uniqueidentifier NOT NULL,
        [RoleCode] nvarchar(32) NOT NULL,
        CONSTRAINT [PK_UserPreferenceRoles] PRIMARY KEY ([UserPreferencesId], [RoleCode]),
        CONSTRAINT [FK_UserPreferenceRoles_UserPreferences_UserPreferencesId] FOREIGN KEY ([UserPreferencesId]) REFERENCES [UserPreferences] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AIConversations_UserId] ON [AIConversations] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Districts_StateId_Name] ON [Districts] ([StateId], [Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FarmerProfiles_UserId] ON [FarmerProfiles] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_JobApplications_JobId_ApplicantUserId] ON [JobApplications] ([JobId], [ApplicantUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Jobs_EmployerId] ON [Jobs] ([EmployerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanRepayments_LoanId] ON [LoanRepayments] ([LoanId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_UserId] ON [Loans] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LocalServiceProviders_VillageId] ON [LocalServiceProviders] ([VillageId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LocalServices_ProviderId] ON [LocalServices] ([ProviderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MandiPrices_CropId] ON [MandiPrices] ([CropId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MandiPrices_MandiId] ON [MandiPrices] ([MandiId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Mandis_DistrictId] ON [Mandis] ([DistrictId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reviews_LocalServiceId_UserId] ON [Reviews] ([LocalServiceId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SchemeDocuments_SchemeId] ON [SchemeDocuments] ([SchemeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_States_Name] ON [States] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_ExpenseCategoryId] ON [Transactions] ([ExpenseCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_UserId] ON [Transactions] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserPreferences_UserId] ON [UserPreferences] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserProfiles_UserId] ON [UserProfiles] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_MobileNumber] ON [Users] ([MobileNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_VillageId] ON [Users] ([VillageId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Villages_DistrictId_Name] ON [Villages] ([DistrictId], [Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WeatherRecords_DistrictId] ON [WeatherRecords] ([DistrictId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142206_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215142206_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'PasswordHash');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Users] ALTER COLUMN [PasswordHash] nvarchar(512) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DROP INDEX [IX_Users_MobileNumber] ON [Users];
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'MobileNumber');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [Users] ALTER COLUMN [MobileNumber] nvarchar(10) NOT NULL;
    CREATE UNIQUE INDEX [IX_Users_MobileNumber] ON [Users] ([MobileNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'FullName');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [Users] ALTER COLUMN [FullName] nvarchar(120) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DROP INDEX [IX_Users_Email] ON [Users];
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Email');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [Users] ALTER COLUMN [Email] nvarchar(254) NULL;
    CREATE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Transactions]') AND [c].[name] = N'Type');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Transactions] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [Transactions] ALTER COLUMN [Type] nvarchar(32) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Transactions]') AND [c].[name] = N'Description');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Transactions] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [Transactions] ALTER COLUMN [Description] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DROP INDEX [IX_Roles_Name] ON [Roles];
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Roles]') AND [c].[name] = N'Name');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Roles] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [Roles] ALTER COLUMN [Name] nvarchar(32) NOT NULL;
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DROP INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens];
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RefreshTokens]') AND [c].[name] = N'TokenHash');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [RefreshTokens] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [RefreshTokens] ALTER COLUMN [TokenHash] nvarchar(64) NOT NULL;
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RefreshTokens]') AND [c].[name] = N'ReplacedByTokenHash');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [RefreshTokens] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [RefreshTokens] ALTER COLUMN [ReplacedByTokenHash] nvarchar(64) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LocalServices]') AND [c].[name] = N'PinCode');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [LocalServices] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [LocalServices] ALTER COLUMN [PinCode] nvarchar(6) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Jobs]') AND [c].[name] = N'Title');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Jobs] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [Jobs] ALTER COLUMN [Title] nvarchar(200) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Jobs]') AND [c].[name] = N'Location');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Jobs] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [Jobs] ALTER COLUMN [Location] nvarchar(200) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Jobs]') AND [c].[name] = N'JobType');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Jobs] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [Jobs] ALTER COLUMN [JobType] nvarchar(32) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GovernmentSchemes]') AND [c].[name] = N'OfficialUrl');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [GovernmentSchemes] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [GovernmentSchemes] ALTER COLUMN [OfficialUrl] nvarchar(2048) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GovernmentSchemes]') AND [c].[name] = N'Name');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [GovernmentSchemes] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [GovernmentSchemes] ALTER COLUMN [Name] nvarchar(200) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GovernmentSchemes]') AND [c].[name] = N'Category');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [GovernmentSchemes] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [GovernmentSchemes] ALTER COLUMN [Category] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ExpenseCategories]') AND [c].[name] = N'Name');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [ExpenseCategories] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [ExpenseCategories] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Crops]') AND [c].[name] = N'Name');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Crops] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [Crops] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [Reviews] ADD CONSTRAINT [CK_Reviews_Rating_1_5] CHECK ([Rating] >= 1 AND [Rating] <= 5)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_LocalServiceProviders_UserId] ON [LocalServiceProviders] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_JobApplications_ApplicantUserId] ON [JobApplications] ([ApplicantUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_FarmingSales_CropId] ON [FarmingSales] ([CropId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_FarmingSales_FarmerProfileId] ON [FarmingSales] ([FarmerProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_FarmingExpenses_FarmerProfileId] ON [FarmingExpenses] ([FarmerProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_FarmerCrops_CropId] ON [FarmerCrops] ([CropId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_FarmerCrops_FarmerProfileId] ON [FarmerCrops] ([FarmerProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    CREATE INDEX [IX_Employers_UserId] ON [Employers] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [Employers] ADD CONSTRAINT [FK_Employers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [FarmerCrops] ADD CONSTRAINT [FK_FarmerCrops_Crops_CropId] FOREIGN KEY ([CropId]) REFERENCES [Crops] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [FarmerCrops] ADD CONSTRAINT [FK_FarmerCrops_FarmerProfiles_FarmerProfileId] FOREIGN KEY ([FarmerProfileId]) REFERENCES [FarmerProfiles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [FarmingExpenses] ADD CONSTRAINT [FK_FarmingExpenses_FarmerProfiles_FarmerProfileId] FOREIGN KEY ([FarmerProfileId]) REFERENCES [FarmerProfiles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [FarmingSales] ADD CONSTRAINT [FK_FarmingSales_Crops_CropId] FOREIGN KEY ([CropId]) REFERENCES [Crops] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [FarmingSales] ADD CONSTRAINT [FK_FarmingSales_FarmerProfiles_FarmerProfileId] FOREIGN KEY ([FarmerProfileId]) REFERENCES [FarmerProfiles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [JobApplications] ADD CONSTRAINT [FK_JobApplications_Users_ApplicantUserId] FOREIGN KEY ([ApplicantUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    ALTER TABLE [LocalServiceProviders] ADD CONSTRAINT [FK_LocalServiceProviders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142410_ImproveRelationshipsAndConstraints'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215142410_ImproveRelationshipsAndConstraints', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142608_SeedRolesAndCategories'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'IsActive', N'Name', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[ExpenseCategories]'))
        SET IDENTITY_INSERT [ExpenseCategories] ON;
    EXEC(N'INSERT INTO [ExpenseCategories] ([Id], [CreatedAt], [IsActive], [Name], [Type], [UpdatedAt])
    VALUES (''20000000-0000-0000-0000-000000000001'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Food'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000002'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Education'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000003'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Electricity'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000004'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Medical'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000005'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Travel'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000006'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Agriculture'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000007'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Rent'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000008'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Household'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000009'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Other'', N''Expense'', NULL),
    (''20000000-0000-0000-0000-000000000010'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Income'', N''Income'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'IsActive', N'Name', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[ExpenseCategories]'))
        SET IDENTITY_INSERT [ExpenseCategories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142608_SeedRolesAndCategories'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'IsActive', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [CreatedAt], [IsActive], [Name], [UpdatedAt])
    VALUES (''10000000-0000-0000-0000-000000000001'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Farmer'', NULL),
    (''10000000-0000-0000-0000-000000000002'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Worker'', NULL),
    (''10000000-0000-0000-0000-000000000003'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Family'', NULL),
    (''10000000-0000-0000-0000-000000000004'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Shopkeeper'', NULL),
    (''10000000-0000-0000-0000-000000000005'', ''2026-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''Admin'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'IsActive', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215142608_SeedRolesAndCategories'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215142608_SeedRolesAndCategories', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [AIActionRequests] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Intent] nvarchar(100) NOT NULL,
        [PayloadJson] nvarchar(max) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_AIActionRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AIActionRequests_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [FamilyGroups] (
        [Id] uniqueidentifier NOT NULL,
        [OwnerUserId] uniqueidentifier NOT NULL,
        [OwnerId] uniqueidentifier NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FamilyGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FamilyGroups_Users_OwnerId] FOREIGN KEY ([OwnerId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [LifeDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Category] nvarchar(50) NOT NULL,
        [ExpiryDate] datetime2 NULL,
        [StorageReference] nvarchar(2048) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LifeDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LifeDocuments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [LifeInsights] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [InsightType] nvarchar(50) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LifeInsights] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LifeInsights_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [LifeReminders] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [RemindAt] datetime2 NOT NULL,
        [SourceType] nvarchar(max) NOT NULL,
        [SourceId] uniqueidentifier NULL,
        [IsDismissed] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LifeReminders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LifeReminders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [LifeTasks] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [DueAt] datetime2 NOT NULL,
        [Priority] nvarchar(32) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LifeTasks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LifeTasks_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [UserMemories] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Key] nvarchar(100) NOT NULL,
        [Value] nvarchar(2000) NOT NULL,
        [PersonalizationEnabled] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_UserMemories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserMemories_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [FamilyInvitations] (
        [Id] uniqueidentifier NOT NULL,
        [FamilyGroupId] uniqueidentifier NOT NULL,
        [InvitedUserId] uniqueidentifier NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FamilyInvitations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FamilyInvitations_FamilyGroups_FamilyGroupId] FOREIGN KEY ([FamilyGroupId]) REFERENCES [FamilyGroups] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FamilyInvitations_Users_InvitedUserId] FOREIGN KEY ([InvitedUserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE TABLE [FamilyMembers] (
        [Id] uniqueidentifier NOT NULL,
        [FamilyGroupId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Role] nvarchar(32) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_FamilyMembers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FamilyMembers_FamilyGroups_FamilyGroupId] FOREIGN KEY ([FamilyGroupId]) REFERENCES [FamilyGroups] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FamilyMembers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_AIActionRequests_UserId] ON [AIActionRequests] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_FamilyGroups_OwnerId] ON [FamilyGroups] ([OwnerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FamilyInvitations_FamilyGroupId_InvitedUserId] ON [FamilyInvitations] ([FamilyGroupId], [InvitedUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_FamilyInvitations_InvitedUserId] ON [FamilyInvitations] ([InvitedUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FamilyMembers_FamilyGroupId_UserId] ON [FamilyMembers] ([FamilyGroupId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_FamilyMembers_UserId] ON [FamilyMembers] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_LifeDocuments_UserId] ON [LifeDocuments] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_LifeInsights_UserId] ON [LifeInsights] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_LifeReminders_UserId] ON [LifeReminders] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE INDEX [IX_LifeTasks_UserId] ON [LifeTasks] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserMemories_UserId_Key] ON [UserMemories] ([UserId], [Key]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215144326_AddLifeIntelligenceEntities'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215144326_AddLifeIntelligenceEntities', N'8.0.22');
END;
GO

COMMIT;
GO

