CREATE DATABASE storedb;

-- Conéctate a la base de datos antes de ejecutar el resto
-- \c storedb

CREATE TABLE "User" (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE "Supplier" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    ContactEmail VARCHAR(100),
    Phone VARCHAR(20)
);

CREATE TABLE "Category" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT
);

CREATE TABLE "Product" (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT,
    CategoryId INT REFERENCES "Category"(Id),
    SupplierId INT REFERENCES "Supplier"(Id),
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0
);

CREATE TABLE "Order" (
    Id SERIAL PRIMARY KEY,
    UserId INT REFERENCES "User"(Id),
    OrderDate TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE "OrderItem" (
    Id SERIAL PRIMARY KEY,
    OrderId INT REFERENCES "Order"(Id),
    ProductId INT REFERENCES "Product"(Id),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL
);
