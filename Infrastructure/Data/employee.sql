
--Database

Create DATABASE Emp;;

--Table Createtions
CREATE TABLE Employees (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100)  NOT NULL,
    Email        NVARCHAR(100)  NOT NULL UNIQUE,
    DepartmentId INT            NOT NULL,
    Salary       DECIMAL(10,2)  NOT NULL,
    JoinedDate   DATE           NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);

CREATE TABLE Departments (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);


--Stored Procedure

CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        e.Id,
        e.Name,
        e.Email,
        e.DepartmentId,
        d.Name AS DepartmentName,
        e.Salary,
        e.JoinedDate
    FROM Employees e
    INNER JOIN Departments d ON e.DepartmentId = d.Id
    ORDER BY e.Id DESC;
END
GO
