/*
  SQL Server practice dataset for query-optimization interview exercises.
  Run AFTER applying the EF Core migration that creates the practice tables.
  Safe to re-run: Employees are topped up to 100k; other sections seed only
  when their target table is empty.
  Approximate volume: 100k Employees, 50k Customers, 20k Products,
  250k Orders and 500k OrderItems.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- Preserve existing employees and add only enough rows to reach 100,000.
DECLARE @EmployeesToInsert INT;

SELECT @EmployeesToInsert = CASE
    WHEN COUNT_BIG(*) >= 100000 THEN 0
    ELSE 100000 - CONVERT(INT, COUNT_BIG(*))
END
FROM dbo.Employees;

IF @EmployeesToInsert > 0
BEGIN
    ;WITH N AS
    (
        SELECT TOP (200000)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a CROSS JOIN sys.all_objects b
    )
    INSERT INTO dbo.Employees (Id, FirstName, LastName, NationalCode, BirthDate)
    SELECT TOP (@EmployeesToInsert)
        CONVERT(uniqueidentifier, HASHBYTES('MD5', CONCAT('employee-', n))),
        CASE WHEN n % 10 = 0 THEN 'Ali' ELSE CONCAT('Name', n % 1000) END,
        CONCAT('Family', n % 5000),
        RIGHT(CONCAT('0000000000', n), 10),
        DATEADD(day, -1 * (n % 18000), CONVERT(date, '2026-11-29'))
    FROM N
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Employees e
        WHERE e.NationalCode = RIGHT(CONCAT('0000000000', n), 10)
    )
    ORDER BY n;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    INSERT INTO dbo.Categories (Name)
    SELECT CONCAT('Category ', v.n)
    FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),
                 (11),(12),(13),(14),(15),(16),(17),(18),(19),(20)) v(n);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    ;WITH N AS
    (
        SELECT TOP (50000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a CROSS JOIN sys.all_objects b
    )
    INSERT INTO dbo.Customers (Name, Email)
    SELECT CASE WHEN n % 10 = 0 THEN CONCAT('Ali Customer ', n)
                ELSE CONCAT('Customer ', n) END,
           CONCAT('customer', n, '@example.test')
    FROM N;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    ;WITH N AS
    (
        SELECT TOP (20000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a CROSS JOIN sys.all_objects b
    )
    INSERT INTO dbo.Products (Name, CategoryId, Price, Stock)
    SELECT CONCAT('Product ', n),
           ((n - 1) % 20) + 1,
           CONVERT(decimal(18,2), 10 + (n % 5000) * 1.25),
           n % 250
    FROM N;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    ;WITH N AS
    (
        SELECT TOP (250000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a CROSS JOIN sys.all_objects b
    )
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, TotalAmount)
    SELECT ((n - 1) % 50000) + 1,
           DATEADD(minute, -(n % 1051200), CONVERT(datetime2(0), '2026-11-29')),
           CASE n % 4 WHEN 0 THEN 'Cancelled' WHEN 1 THEN 'Pending'
                     WHEN 2 THEN 'Paid' ELSE 'Shipped' END,
           CONVERT(decimal(18,2), 25 + (n % 20000) * 1.10)
    FROM N;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.OrderItems)
BEGIN
    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    SELECT o.Id,
           ((o.Id * v.LineNumber - 1) % 20000) + 1,
           (o.Id + v.LineNumber) % 5 + 1,
           CONVERT(decimal(18,2), 10 + (((o.Id * v.LineNumber) - 1) % 20000) % 5000 * 1.25)
    FROM dbo.Orders o
    CROSS JOIN (VALUES (1),(2)) v(LineNumber);
END;

COMMIT TRANSACTION;

SELECT 'Employees' AS TableName, COUNT_BIG(*) AS TotalRows FROM dbo.Employees
UNION ALL SELECT 'Customers', COUNT_BIG(*) FROM dbo.Customers
UNION ALL SELECT 'Categories', COUNT_BIG(*) FROM dbo.Categories
UNION ALL SELECT 'Products', COUNT_BIG(*) FROM dbo.Products
UNION ALL SELECT 'Orders', COUNT_BIG(*) FROM dbo.Orders
UNION ALL SELECT 'OrderItems', COUNT_BIG(*) FROM dbo.OrderItems;
