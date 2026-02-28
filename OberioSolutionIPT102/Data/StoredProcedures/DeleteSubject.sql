CREATE PROCEDURE [dbo].[DeleteSubject]
	@Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Subjects
    WHERE Id = @Id;
END
GO
