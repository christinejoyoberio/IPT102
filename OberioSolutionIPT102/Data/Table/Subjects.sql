CREATE TABLE [dbo].[Subjects]
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    SubjectName NVARCHAR(100) NOT NULL,
    Department NVARCHAR(100) NOT NULL,
    Units INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO