create database BasicsPractice_AMTPL
use BasicsPractice_AMTPL
create table Products (
    ProductID INT PRIMARY KEY,
    ProductName NVARCHAR(100),
    Category NVARCHAR(50),
    Price DECIMAL(10, 2),
    Quantity INT,
    Supplier NVARCHAR(100)
);

INSERT INTO Products (ProductID, ProductName, Category, Price, Quantity, Supplier) VALUES
(1, 'Laptop', 'Electronics', 1200.00, 50, 'TechSupplier Inc.'),
(2, 'Smartphone', 'Electronics', 800.00, 200, 'GadgetWorld'),
(3, 'Tablet', 'Electronics', 400.00, 150, 'TechSupplier Inc.'),
(4, 'Desk Chair', 'Furniture', 150.00, 100, 'HomeFurnishings Co.'),
(5, 'Dining Table', 'Furniture', 500.00, 20, 'HomeFurnishings Co.'),
(6, 'Headphones', 'Accessories', 100.00, 300, 'GadgetWorld'),
(7, 'Mouse', 'Accessories', 50.00, 500, 'TechSupplier Inc.'),
(8, 'Keyboard', 'Accessories', 70.00, 400, 'TechSupplier Inc.'),
(9, 'Monitor', 'Electronics', 250.00, 80, 'DisplayTech'),
(10, 'Bookshelf', 'Furniture', 120.00, 60, 'HomeFurnishings Co.');
select * from Products

select ProductName, Price from Products;

select ProductName, Price from Products
Order By Price ASC;

select ProductName, Quantity from Products
Order By Quantity DESC;


select TOP 3 ProductName, Price from Products
Order By Price DESC;

select DISTINCT Category from Products;

select ProductName, Category from Products
WHERE Category = 'Electronics';

select ProductName, Price from Products
WHERE Price BETWEEN 100.00 AND 500.00;

--GROUP  BY
SELECT Category, SUM(Quantity) AS TotalQuantity
FROM Products
GROUP BY Category;

--HAVING CLAUSE
SELECT Category, SUM(Quantity) AS TotalQuantity
FROM Products
GROUP BY Category
HAVING SUM(Quantity) > 300;

SELECT Supplier, COUNT(DISTINCT ProductName) AS ProductCount
FROM Products
GROUP BY Supplier
HAVING COUNT(DISTINCT ProductName) > 2;


