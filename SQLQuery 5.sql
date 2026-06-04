CREATE DATABASE HyperMaxPhonesDB;

USE HyperMaxPhonesDB;


CREATE TABLE Customer (
    CustomerID INT PRIMARY KEY NOT NULL,

    FirstName VARCHAR(50) NOT NULL,

    LastName VARCHAR(50) NOT NULL,

    PhoneNumber VARCHAR(15),

    Email VARCHAR(100) NOT NULL,

    District VARCHAR(50),

    City VARCHAR(50),

    Country VARCHAR(50),

    CONSTRAINT CHK_Customer_Email
    CHECK (Email LIKE '%@%')
);


CREATE TABLE Supplier (
    SupplierID INT PRIMARY KEY,

    SupplierName VARCHAR(100) NOT NULL,

    SupplierPhone VARCHAR(15)
);


CREATE TABLE Category (
    CategoryID INT PRIMARY KEY,

    CategoryName VARCHAR(50) UNIQUE NOT NULL
);


CREATE TABLE Product (
    ProductID INT PRIMARY KEY,

    ProductName VARCHAR(100) NOT NULL,

    Brand VARCHAR(50),

    Model VARCHAR(50),

    Price DECIMAL(10,2)
    CHECK (Price > 0),

    Description VARCHAR(255),

    CategoryID INT,

    SupplierID INT,

    FOREIGN KEY (CategoryID)
    REFERENCES Category(CategoryID),

    FOREIGN KEY (SupplierID)
    REFERENCES Supplier(SupplierID)
);


CREATE TABLE Inventory (
    InventoryID INT PRIMARY KEY,

    ProductID INT UNIQUE,

    StockQuantity INT
    CHECK (StockQuantity >= 0),

    FOREIGN KEY (ProductID)
    REFERENCES Product(ProductID)
);



CREATE TABLE Orders (
    OrderID INT PRIMARY KEY,

    CustomerID INT,

    ProductID INT,

    Quantity INT
    CHECK (Quantity > 0),

    UnitPrice DECIMAL(10,2)
    CHECK (UnitPrice > 0),

    OrderDate DATE,

    FOREIGN KEY (CustomerID)
    REFERENCES Customer(CustomerID),

    FOREIGN KEY (ProductID)
    REFERENCES Product(ProductID)
);


SELECT * FROM Customer;
SELECT * FROM Supplier;
SELECT * FROM Category;
SELECT * FROM Product;
SELECT * FROM Inventory;
SELECT * FROM Orders;

SELECT * FROM Product
WHERE Price >= 500;

SELECT
Customer.FirstName,
Customer.LastName,
Product.ProductName,
Orders.Quantity,
Orders.UnitPrice,
Orders.OrderDate
FROM Orders

JOIN Customer ON Orders.CustomerID = Customer.CustomerID
JOIN Product ON Orders.ProductID = Product.ProductID;

DELETE FROM Orders
WHERE OrderID = 103;

SELECT
Product.ProductID,
Product.ProductName,
Category.CategoryName,
Inventory.StockQuantity,
Product.Price

FROM Inventory

JOIN Product ON Inventory.ProductID = Product.ProductID

JOIN Category ON Product.CategoryID = Category.CategoryID;


SELECT
Orders.OrderID,
Customer.FirstName,
Customer.LastName,
Product.ProductName,
Orders.Quantity,
(Orders.Quantity * Orders.UnitPrice) AS TotalPrice,
Orders.OrderDate

FROM Orders

JOIN Customer ON Orders.CustomerID = Customer.CustomerID
JOIN Product ON Orders.ProductID = Product.ProductID;

GO
CREATE TRIGGER trg_UpdateUnitPrice 
ON Product 
AFTER UPDATE 
AS BEGIN

    UPDATE Orders
    SET UnitPrice = inserted.Price

    FROM Orders

    JOIN inserted ON Orders.ProductID = inserted.ProductID;

END;

UPDATE Product
SET Price = 850
WHERE ProductID = 2;


UPDATE Product
SET Price = 880
WHERE ProductID = 1;

SELECT * FROM Product;
SELECT * FROM Orders;

ALTER TABLE Customer
ADD CONSTRAINT UQ_Customer_Email UNIQUE (Email);

ALTER TABLE Customer
ADD CONSTRAINT CHK_Customer_Phone
CHECK (PhoneNumber NOT LIKE '%[^0-9]%');