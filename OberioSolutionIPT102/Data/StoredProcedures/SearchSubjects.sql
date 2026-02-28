CREATE PROCEDURE [dbo].[SearchSubjects]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Id,
        SubjectName,
        Department,
        Units
    FROM Subjects
    WHERE 
        SubjectName LIKE '%' + @Keyword + '%'
        OR Department LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC;
END
GO