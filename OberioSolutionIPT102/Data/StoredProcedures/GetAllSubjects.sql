CREATE PROCEDURE [dbo].[GetAllSubjects]
	AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Id,
        SubjectName,
        Department,
        Units
    FROM Subjects
    ORDER BY Id DESC;
END
GO