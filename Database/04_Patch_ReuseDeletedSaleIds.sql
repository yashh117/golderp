USE [GoldERP]
GO
/*
    Reuse deleted Sale numbers (Branch A and Branch B)
    --------------------------------------------------
    Sales are soft-deleted (IsDeleted = 1) but the row keeps its SaleId.
    Because SaleId carried a plain UNIQUE constraint, a deleted number could
    never be handed out again, so the counter kept climbing past the last
    live sale (live max G-SAL-0073 but next id came back as G-SAL-0075).

    G_BuyRecords already uses a filtered unique index for exactly this reason
    (UQ_G_BuyRecords_RecordId_Active). This script brings G_SaleRecords in line
    and makes sp_G_Sale_GetNextId ignore soft-deleted rows.

    Safe to re-run.
*/

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- required to create a filtered index
SET ANSI_NULLS ON;
GO

/* 1. Replace the plain UNIQUE constraint with one that only covers live rows. */
DECLARE @uq sysname =
(
    SELECT TOP 1 i.name
    FROM sys.indexes i
    WHERE i.object_id = OBJECT_ID('dbo.G_SaleRecords')
      AND i.is_unique_constraint = 1
      AND EXISTS (SELECT 1
                  FROM sys.index_columns ic
                  JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                  WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND c.name = 'SaleId')
);

IF @uq IS NOT NULL
    EXEC('ALTER TABLE dbo.G_SaleRecords DROP CONSTRAINT [' + @uq + ']');
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.G_SaleRecords')
                 AND name = 'UQ_G_SaleRecords_SaleId_Active')
    CREATE UNIQUE NONCLUSTERED INDEX UQ_G_SaleRecords_SaleId_Active
        ON dbo.G_SaleRecords (SaleId)
        WHERE IsDeleted = 0;
GO

/* 2. Next id = highest LIVE sale + 1, so a deleted number is offered again. */
CREATE OR ALTER PROCEDURE [dbo].[sp_G_Sale_GetNextId]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Count INT;
    SELECT @Count = ISNULL(MAX(TRY_CAST(RIGHT(SaleId, 4) AS INT)), 0)
    FROM dbo.G_SaleRecords
    WHERE SaleId LIKE 'G-SAL-%'
      AND IsDeleted = 0;          -- soft-deleted numbers are free to reuse

    SELECT 'G-SAL-' + RIGHT('0000' + CAST(@Count + 1 AS NVARCHAR), 4) AS NextId;
END
GO
