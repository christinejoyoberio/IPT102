CREATE PROCEDURE [dbo].[UpdateSubject]
	@Id INT,
    @SubjectName NVARCHAR(100),
    @Department NVARCHAR(100),
    @Units INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Subjects
    SET 
        SubjectName = @SubjectName,
        Department = @Department,
        Units = @Units
    WHERE Id = @Id;
END
GO
