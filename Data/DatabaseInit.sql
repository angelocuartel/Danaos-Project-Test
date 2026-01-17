-- SQL script to create database and tables and insert sample data
-- Run this in SQL Server (e.g. LocalDB or Express)

IF DB_ID('DanaosTestDb') IS NULL
BEGIN
    CREATE DATABASE DanaosTestDb;
END
GO

USE DanaosTestDb;
GO

IF OBJECT_ID('dbo.Student', 'U') IS NOT NULL
    DROP TABLE dbo.Student;
IF OBJECT_ID('dbo.Grades', 'U') IS NOT NULL
    DROP TABLE dbo.Grades;
GO

CREATE TABLE dbo.Student (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL
);
GO

CREATE TABLE dbo.Grades (
    Student_Id INT NOT NULL,
    Course_Id INT NOT NULL,
    Course_Name NVARCHAR(200) NOT NULL,
    Grade FLOAT NOT NULL,
    CONSTRAINT PK_Grades PRIMARY KEY (Student_Id, Course_Id),
    CONSTRAINT FK_Grades_Student FOREIGN KEY (Student_Id) REFERENCES dbo.Student(Id)
);
GO

INSERT INTO dbo.Student (Name) VALUES
('Alice'),
('Bob'),
('Charlie');

INSERT INTO dbo.Grades (Student_Id, Course_Id, Course_Name, Grade) VALUES
(1, 1, 'Math', 85),
(1, 2, 'History', 90),
(1, 3, 'Physics', 78),
(2, 1, 'Math', 70),
(2, 2, 'History', 75),
(2, 3, 'Physics', 80),
(3, 1, 'Math', 95),
(3, 2, 'History', 88),
(3, 3, 'Physics', 92);
GO
