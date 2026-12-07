CREATE TABLE PlatoConversationAppSettings (
	OwnerId uniqueidentifier NULL,
    Theme NVARCHAR(50) NOT NULL default 'color',
	Zoom FLOAT NULL default 1,
	CommandSideBarPinned bit not null default 1,
	ConversationSideBarPinned bit not null default 1,
	TimelineWidth int null default 1100
);
go

CREATE INDEX IX_PlatoConversationAppSettings_OwnerId
ON PlatoConversationAppSettings(OwnerId);
go

CREATE TABLE PlatoConversations (
	OwnerId uniqueidentifier NULL, -- Analyzer IDs or
	EntityOwnerId uniqueidentifier NULL,
    ConversationId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    TabId NVARCHAR(100) NOT NULL,
	Theme NVARCHAR(50) NOT NULL DEFAULT 'dark',
	Title NVARCHAR(200),
	DisplayOrder INT NULL,
    LastAccessedAt DATETIME2 NULL,
	CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
	IsOpen bit NOT NULL default 0,
	VectorStoreIds nvarchar(max) NULL
);
go

CREATE NONCLUSTERED INDEX IX_PlatoConversations_Owner
ON dbo.PlatoConversations
(
    OwnerId,
    ConversationId
)
INCLUDE
(
    TabId,
    Title
);
go

CREATE INDEX IX_Conversations_OwnerId ON PlatoConversations(OwnerId);
CREATE INDEX IX_Conversations_EntityOwnerId ON PlatoConversations(EntityOwnerId);
go

CREATE TABLE PlatoConversationSummaries
(
    ConversationId      nvarchar(100) NOT NULL PRIMARY KEY,
    SummaryText         nvarchar(max) NOT NULL,
    ThroughTurnId       nvarchar(100) NULL,
    ThroughCreatedAt    datetime2 NULL,
    UpdatedAt           datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
)
go
CREATE INDEX IX_ConversationSummaries_ConversationId ON PlatoConversationSummaries(ConversationId);
go


CREATE TABLE PlatoConversationTurns (
    TurnId NVARCHAR(100) NOT NULL PRIMARY KEY,
    ConversationId UNIQUEIDENTIFIER NOT NULL,
    TabId NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL,        -- user | assistant
    Markdown NVARCHAR(MAX) NULL,
    Model NVARCHAR(100) NULL,
	FileSearch bit NULL,
	WebSearch bit NULL,
    Reasoning NVARCHAR(50) NULL,
    Elapsed NVARCHAR(20) NULL,
    Finalized BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    ParentUserTurnId NVARCHAR(100) NULL,
	[Hidden] bit,
	IsWelcome bit,
	[Messages] nvarchar(max),
	PromptTokens int NULL
);
go

CREATE NONCLUSTERED INDEX IX_PlatoTurns_Conversation_Search
ON dbo.PlatoConversationTurns
(
    ConversationId,
    CreatedAt ASC,
    TurnId ASC
)
INCLUDE
(
    Role,
    Hidden
);
go

CREATE TABLE PlatoConversationArtifacts (
    ArtifactId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    ConversationId UNIQUEIDENTIFIER NOT NULL,
    TabId NVARCHAR(100) NOT NULL,
    TurnId NVARCHAR(100) NOT NULL,
    Path NVARCHAR(500) NOT NULL,
    Name NVARCHAR(255) NULL,
    SizeBytes BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL,
	Content varbinary(max),
	ContentType NVARCHAR(120) NULL
);
go

CREATE TABLE PlatoConversationInlineImages
(
    InlineImageId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_PlatoConversationInlineImages PRIMARY KEY,

    ConversationId NVARCHAR(128) NOT NULL,
    TabId NVARCHAR(128) NOT NULL,
    TurnId NVARCHAR(128) NOT NULL,

    SandboxPath NVARCHAR(1000) NOT NULL,
    ContentType NVARCHAR(100) NULL,

    Content VARBINARY(MAX) NOT NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_PlatoConversationInlineImages_CreatedAt
        DEFAULT SYSUTCDATETIME()
)
go

CREATE TABLE dbo.PlatoConversationFiles
(
    ConversationFileId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_PlatoConversationFiles_Id DEFAULT NEWID()
        PRIMARY KEY,

    ConversationId UNIQUEIDENTIFIER NOT NULL,
    Provider NVARCHAR(30) NOT NULL,
    ProviderFileId NVARCHAR(255) NOT NULL,
    FileName NVARCHAR(500) NOT NULL,
    SizeBytes BIGINT NULL,
    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_PlatoConversationFiles_CreatedAt
        DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_PlatoConversationFiles
        UNIQUE (ConversationId, Provider, ProviderFileId)
);
go

