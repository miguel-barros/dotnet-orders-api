-- Sample schema (SQL Server) for the orders API (mock data only).
CREATE TABLE dbo.Orders (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Customer NVARCHAR(200) NOT NULL,
    TotalCents INT NOT NULL CHECK (TotalCents >= 0),
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET()
);
-- Index for the most common lookup: one customer's orders, newest first.
CREATE INDEX IX_Orders_Customer_CreatedAt ON dbo.Orders (Customer, CreatedAt DESC);
