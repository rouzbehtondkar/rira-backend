# SQL Server Query Practice Lab

This lab adds an online-store dataset beside the original Rira employee CRUD service. It is for local interview practice and does not change the gRPC contract.

## Dataset

| Table | Approximate rows | Practice purpose |
|---|---:|---|
| Employees | 100,000 | Unique NationalCode lookup; FirstName prefix search |
| Customers | 50,000 | EXISTS, JOIN and N+1 |
| Categories | 20 | Product grouping |
| Products | 20,000 | Filtering and category indexes |
| Orders | 250,000 | Date ranges, latest-per-customer, pagination |
| OrderItems | 500,000 | JOINs and projection |

The seed script skips a table when it already contains rows. It is deterministic and intended for a local practice database only.

## The ten interview exercises

1. Unique lookup: find an employee by NationalCode; inspect the existing unique index on NationalCode.
2. Prefix search: find employees whose FirstName starts with Ali; compare LIKE 'Ali%' with LIKE '%Ali%' and inspect the FirstName index.
3. Filter and index: filter products by CategoryId; compare the plan with and without the CategoryId index.
4. SARGable date filtering: find 2026 orders using a half-open date range instead of YEAR(OrderDate) = 2026.
5. Latest row per customer: compare MAX(OrderDate) GROUP BY CustomerId with ROW_NUMBER() when the complete latest order row is required.
6. Deep pagination: compare OFFSET/FETCH with keyset pagination on Orders.
7. EXISTS: find customers who have at least one order using EXISTS.
8. JOIN optimization: join Customers, Orders and OrderItems; select only required columns and inspect indexes on join keys.
9. N+1: load a page of customers and then their orders; compare the query count with Include or a projection.
10. Execution plan: inspect Table Scan, Index Seek, Index Scan and Key Lookup; compare before and after a suitable index.

SQL Server chooses plans based on statistics, selectivity, table size and estimated cost. An index does not guarantee that every query will use it. Use actual execution plans and SET STATISTICS IO, TIME ON.

## Local setup

Run from the repository root in PowerShell:

~~~powershell
dotnet restore
dotnet build
dotnet ef migrations add AddSqlQueryPracticeLab --project src/ViraTask.Server --startup-project src/ViraTask.Server
dotnet ef database update --project src/ViraTask.Server --startup-project src/ViraTask.Server
~~~

Then execute scripts/seed-query-practice.sql against the database configured by the server's DefaultConnection User Secret. Use SQL Server Management Studio (SSMS) or Azure Data Studio.

Keep the server running in one terminal:

~~~powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/ViraTask.Server
~~~

## Starter queries

~~~sql
-- Q1: unique lookup
SELECT Id, FirstName, LastName
FROM dbo.Employees
WHERE NationalCode = '0000000123';

-- Q2: prefix search
SELECT Id, FirstName, LastName
FROM dbo.Employees
WHERE FirstName LIKE 'Ali%';

-- Q3: category filter
SELECT Id, Name, Price
FROM dbo.Products
WHERE CategoryId = 5;

-- Q4: SARGable date range
SELECT Id, CustomerId, OrderDate, TotalAmount
FROM dbo.Orders
WHERE OrderDate >= '20260101' AND OrderDate < '20270101';

-- Q5: latest complete order row per customer
WITH RankedOrders AS
(
    SELECT *,
           ROW_NUMBER() OVER
           (PARTITION BY CustomerId ORDER BY OrderDate DESC, Id DESC) AS rn
    FROM dbo.Orders
)
SELECT Id, CustomerId, OrderDate, TotalAmount
FROM RankedOrders
WHERE rn = 1;

-- Q6: keyset page (replace 5000 with the last seen OrderId)
SELECT TOP (20) Id, CustomerId, OrderDate, TotalAmount
FROM dbo.Orders
WHERE Id > 5000
ORDER BY Id;

-- Q7: customers with at least one order
SELECT c.Id, c.Name
FROM dbo.Customers c
WHERE EXISTS
(
    SELECT 1 FROM dbo.Orders o WHERE o.CustomerId = c.Id
);

-- Q8: join with projection
SELECT c.Name, o.Id AS OrderId, oi.ProductId, oi.Quantity
FROM dbo.Customers c
JOIN dbo.Orders o ON o.CustomerId = c.Id
JOIN dbo.OrderItems oi ON oi.OrderId = o.Id
WHERE o.Id BETWEEN 1000 AND 1100;

-- Q10: inspect actual plan and IO/time
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
SELECT Id, CustomerId, OrderDate
FROM dbo.Orders
WHERE CustomerId = 10;
SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
~~~

For Q9, use EF Core in a temporary console/test method and enable EF Core SQL logging. Compare one query per customer (N+1) with Include or a DTO projection. For multiple collections or large result sets, inspect generated SQL and consider AsSplitQuery().
