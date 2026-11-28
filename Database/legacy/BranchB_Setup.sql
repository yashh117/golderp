-- ==========================================================
-- Branch B Setup for shared hosting: GoldERP
-- Make sure 'GoldERP' is selected in the database dropdown
-- ==========================================================

IF NOT EXISTS (SELECT 1 FROM dbo.G_Branches WHERE BranchCode = 'BR002')
BEGIN
    INSERT INTO dbo.G_Branches (BranchCode, BranchName, City, State, Address, Phone, IsActive)
    VALUES (
        'BR002',
        'Branch B - Sohna Road',
        'Gurugram',
        'Haryana',
        'Unit 7, Sample Market, Sohna Road, Sector 56, Gurugram - 122011 (Hr.)',
        NULL,
        1
    );
    PRINT 'Branch B inserted successfully into GoldERP.';
END
ELSE
BEGIN
    PRINT 'Branch B (BR002) already exists.';
END
GO

-- Verify all branches
SELECT BranchId, BranchCode, BranchName, Address, IsActive 
FROM dbo.G_Branches;
GO
