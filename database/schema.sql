USE [LMD_Tracker]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Alert]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Alert](
	[AlertId] [int] IDENTITY(1,1) NOT NULL,
	[DeliveryId] [int] NULL,
	[RecipientEmail] [varchar](100) NULL,
	[RecipientPhone] [varchar](20) NULL,
	[AlertType] [varchar](50) NULL,
	[Message] [nvarchar](500) NULL,
	[SentDate] [datetime2](7) NULL,
	[Status] [varchar](20) NULL,
	[Channel] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[AlertId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChangeRequest]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChangeRequest](
	[RequestId] [int] IDENTITY(1,1) NOT NULL,
	[DeliveryId] [int] NULL,
	[OldValue] [nvarchar](500) NULL,
	[NewValue] [nvarchar](500) NULL,
	[RequestedDate] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[RequestId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Courier]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Courier](
	[CourierId] [int] IDENTITY(1,1) NOT NULL,
	[MerchantId] [int] NULL,
	[FirstName] [varchar](50) NULL,
	[LastName] [varchar](50) NULL,
	[Phone] [varchar](20) NULL,
	[PasswordHash] [varchar](255) NULL,
	[CurrentLatitude] [decimal](10, 8) NULL,
	[CurrentLongitude] [decimal](11, 8) NULL,
	[LastLocationUpdatedAt] [datetime2](7) NULL,
	[IsOnDuty] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[CourierId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Customer]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customer](
	[CustomerId] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [varchar](50) NULL,
	[LastName] [varchar](50) NULL,
	[Phone] [varchar](20) NULL,
	[Email] [varchar](100) NULL,
	[PasswordHash] [varchar](255) NULL,
	[DeliveryStreet] [varchar](100) NULL,
	[DeliverySurburb] [varchar](50) NULL,
	[DeliveryCity] [varchar](50) NULL,
	[DeliveryPostalCode] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Delivery]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Delivery](
	[DeliveryId] [int] IDENTITY(1,1) NOT NULL,
	[TrackingNumber] [varchar](50) NULL,
	[DeliveryItemCategory] [varchar](50) NULL,
	[MerchantId] [int] NULL,
	[CustomerId] [int] NULL,
	[AssignedCourierId] [int] NULL,
	[RecipientNames] [varchar](100) NULL,
	[RecipientPhone] [varchar](20) NULL,
	[RecipientEmail] [varchar](100) NULL,
	[DropOffStreet] [varchar](100) NULL,
	[DropOffSurburb] [varchar](50) NULL,
	[DropOffCity] [varchar](50) NULL,
	[DropOffPostalCode] [varchar](20) NULL,
	[DropOffLatitude] [decimal](10, 8) NULL,
	[DropOffLongitude] [decimal](11, 8) NULL,
	[SpecialInstructions] [nvarchar](500) NULL,
	[RequestedDate] [date] NULL,
	[RequestedWindow] [varchar](20) NULL,
	[JourneyStatus] [varchar](20) NULL,
	[OrderPlacedDate] [datetime2](7) NULL,
	[CollectedDate] [datetime2](7) NULL,
	[DepartedDate] [datetime2](7) NULL,
	[CompletedDate] [datetime2](7) NULL,
	[ETA] [datetime2](7) NULL,
	[ApproachingNotified] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[DeliveryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Merchant]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Merchant](
	[MerchantId] [int] IDENTITY(1,1) NOT NULL,
	[BusinessName] [varchar](100) NULL,
	[Email] [varchar](100) NULL,
	[Phone] [varchar](20) NULL,
	[PasswordHash] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MerchantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StatusLog]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StatusLog](
	[LogId] [int] IDENTITY(1,1) NOT NULL,
	[DeliveryId] [int] NULL,
	[PreviousStatus] [varchar](20) NULL,
	[NewStatus] [varchar](20) NULL,
	[ChangedBy] [varchar](50) NULL,
	[ChangedDate] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[LogId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TrackingHistory]    Script Date: 09/10/2026 11:46:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TrackingHistory](
	[TrackId] [int] IDENTITY(1,1) NOT NULL,
	[CourierId] [int] NULL,
	[DeliveryId] [int] NULL,
	[Latitude] [decimal](10, 8) NULL,
	[Longitude] [decimal](11, 8) NULL,
	[RecordedDate] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[TrackId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
