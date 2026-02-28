CREATE PROCEDURE [dbo].[AddSubject]
	@SubjectName NVARCHAR(100),
    @Department NVARCHAR(100),
    @Units INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Subjects
    (
        SubjectName,
        Department,
        Units
    )
    VALUES
    (
        @SubjectName,
        @Department,
        @Units
    );
END
GO