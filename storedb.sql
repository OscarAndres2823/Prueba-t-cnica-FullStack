CREATE DATABASE storedb;

-- Conéctate a la base de datos antes de ejecutar el resto
-- \c storedb

CREATE TABLE "Users" (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    IsActive BOOLEAN NOT NULL DEFAULT true
);

CREATE TABLE "Suppliers" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    ContactEmail VARCHAR(100),
    Phone VARCHAR(20)
);

CREATE TABLE "Categories" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT
);

CREATE TABLE "Products" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT,
    CategoryId INT REFERENCES "Categories"(Id),
    SupplierId INT REFERENCES "Suppliers"(Id),
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0
);

CREATE TABLE "Orders" (
    Id SERIAL PRIMARY KEY,
    UserId INT REFERENCES "Users"(Id),
    OrderDate TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE "OrderItems" (
    Id SERIAL PRIMARY KEY,
    OrderId INT REFERENCES "Orders"(Id),
    ProductId INT REFERENCES "Products"(Id),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);

-- Insertar datos de prueba
INSERT INTO "Users" (Username, PasswordHash, Email, IsActive) VALUES 
('admin', 'admin123', 'admin@store.com', true),
('user1', 'user123', 'user1@store.com', true);

INSERT INTO "Categories" (Name, Description) VALUES 
('Electrónicos', 'Productos electrónicos y gadgets'),
('Ropa', 'Vestimenta y accesorios'),
('Hogar', 'Artículos para el hogar');

INSERT INTO "Suppliers" (Name, ContactEmail, Phone) VALUES 
('TechCorp', 'contact@techcorp.com', '+1234567890'),
('FashionStyle', 'info@fashionstyle.com', '+0987654321'),
('HomeGoods', 'sales@homegoods.com', '+1122334455');

INSERT INTO "Products" (Name, Description, CategoryId, SupplierId, Price, Stock) VALUES 
('Laptop HP', 'Laptop HP Pavilion 15"', 1, 1, 899.99, 10),
('Smartphone Samsung', 'Samsung Galaxy S21', 1, 1, 699.99, 15),
('Camiseta Básica', 'Camiseta de algodón 100%', 2, 2, 19.99, 50),
('Sofá 3 Plazas', 'Sofá moderno y cómodo', 3, 3, 599.99, 5);

-- Crear procedimientos almacenados para operaciones comunes
CREATE OR REPLACE FUNCTION GetProductsByCategory(categoryId INT)
RETURNS TABLE (
    Id INT,
    Name VARCHAR(100),
    Description TEXT,
    Price DECIMAL(10,2),
    Stock INT,
    CategoryName VARCHAR(100),
    SupplierName VARCHAR(100)
) AS $$
BEGIN
    RETURN QUERY
    SELECT p.Id, p.Name, p.Description, p.Price, p.Stock, c.Name, s.Name
    FROM "Products" p
    JOIN "Categories" c ON p.CategoryId = c.Id
    JOIN "Suppliers" s ON p.SupplierId = s.Id
    WHERE p.CategoryId = categoryId;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION GetOrderWithItems(orderId INT)
RETURNS TABLE (
    OrderId INT,
    OrderDate TIMESTAMP,
    UserId INT,
    Username VARCHAR(50),
    ProductName VARCHAR(100),
    Quantity INT,
    UnitPrice DECIMAL(10,2),
    TotalPrice DECIMAL(10,2)
) AS $$
BEGIN
    RETURN QUERY
    SELECT o.Id, o.OrderDate, o.UserId, u.Username, p.Name, oi.Quantity, oi.UnitPrice, (oi.Quantity * oi.UnitPrice)
    FROM "Orders" o
    JOIN "Users" u ON o.UserId = u.Id
    JOIN "OrderItems" oi ON o.Id = oi.OrderId
    JOIN "Products" p ON oi.ProductId = p.Id
    WHERE o.Id = orderId;
END;
$$ LANGUAGE plpgsql;
