USE [master]
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DotnetPracticalInterviewAssessment')
BEGIN
    CREATE DATABASE [DotnetPracticalInterviewAssessment]
END
GO

USE [DotnetPracticalInterviewAssessment]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CustomerData' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[CustomerData](
        [CustomerId] [bigint] NOT NULL,
        [CustomerName] [varchar](100) NOT NULL,
        [CustomerType] [varchar](50) NOT NULL,
        [DateCreated] [datetime] NOT NULL,
     CONSTRAINT [PK_CustomerData] PRIMARY KEY CLUSTERED ([CustomerId] ASC)
    )
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AccountData' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[AccountData](
        [AccountId] [int] NOT NULL,
        [AccountNumber] [varchar](10) NOT NULL,
        [CustomerId] [bigint] NOT NULL,
        [AccountBalance] [decimal](18, 2) NOT NULL,
        [AccountOpenDate] [datetime] NOT NULL,
     CONSTRAINT [PK_AccountData] PRIMARY KEY CLUSTERED ([AccountId] ASC)
    )
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TransactionData' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[TransactionData](
        [TransactionId] [int] NOT NULL,
        [AccountNumber] [varchar](10) NOT NULL,
        [Amount] [decimal](18, 2) NOT NULL,
        [DiscountedAmount] [decimal](18, 2) NOT NULL,
        [Rate] [decimal](18, 2) NOT NULL,
        [TransactionDate] [datetime] NOT NULL,
     CONSTRAINT [PK_TransactionData] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
    )
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.foreign_keys WHERE name = 'FK_AccountData_CustomerData'
)
BEGIN
    ALTER TABLE [dbo].[AccountData]
    ADD CONSTRAINT [FK_AccountData_CustomerData]
    FOREIGN KEY([CustomerId]) REFERENCES [dbo].[CustomerData] ([CustomerId])
END
GO
