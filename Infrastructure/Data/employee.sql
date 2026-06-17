
--Database

Create DATABASE Emp;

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

select * from Departments

CREATE TABLE Departments (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);

INSERT INTO Departments(Name, Description)
VALUES
('IT','Information Technology'),
('HR','Human Resources')
GO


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
---------------------------------------------

CREATE PROCEDURE sp_InsertEmployee
    @Name VARCHAR(100),
    @Email VARCHAR(100),
    @DepartmentId Int,
    @Salary DECIMAL (10,2),
    @JoinedDate Datetime
AS
BEGIN
    Insert Into Employees (Name,Email,DepartmentId,Salary,JoinedDate)
    values(@Name,@Email,@DepartmentId,@Salary,@JoinedDate)
END
Go
--------------------------------------------

CREATE PROCEDURE sp_UpdateEmployee

@Id int,
@Name VARCHAR(100),
@Email VARCHAR(100),
@DepartmentId int,
@Salary DECIMAL(10,2),
@JoinedDate DATETIME

AS BEGIN
UPDATE Employees SET Name = @Name, Email=@Email, DepartmentId= @DepartmentId, Salary= @Salary,JoinedDate= @JoinedDate
Where Id = @id;
END
GO
----------------------------------------

CREATE PROCEDURE sp_DeleteEmployee
    @Id INT
AS
BEGIN
    DELETE FROM Employees WHERE Id = @Id;
END;

--------------------------------------------
CREATE PROCEDURE sp_GetEmployeeById
    @Id INT
AS
BEGIN
    SELECT Id, Name, Email, DepartmentId, Salary FROM Employees WHERE Id = @Id;
END;

select * from Employees