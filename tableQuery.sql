CREATE DATABASE EmployeeDb;
GO

USE EmployeeDb;
GO

CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100),
    Department NVARCHAR(100),
    Email NVARCHAR(100),
    Salary DECIMAL(18,2),
    DateOfJoining DATETIME
);
