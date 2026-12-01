-- CRUD => create(insert) update delete read
-- TSQL 

-- Student

SELECT * FROM dbo.Student

UPDATE dbo.Student SET IsDeleted = 0

SELECT [Name],LastName FROM dbo.Student
SELECT [Name],LastName FROM dbo.Student WHERE Id = 1
SELECT [Name],LastName FROM dbo.Student WHERE Id = 1 AND NationalCode = '0020500000'
SELECT [Name],LastName FROM dbo.Student WHERE Id = 1 OR NationalCode = '0020500000'
SELECT [Name] AS FirstName,LastName FROM dbo.Student WHERE Id = 1 OR NationalCode = '0020500000'
SELECT TOP 1 * FROM dbo.Student
SELECT * FROM dbo.Student ORDER BY Id DESC

SELECT * FROM dbo.Student ORDER BY id OFFSET 1 ROWS FETCH NEXT 10 ROWS ONLY;

INSERT INTO dbo.Student([Name],LastName,MobileNumber,NationalCode,BirthDate,LastDocument)
VALUES (N'نرگس',N'انوشه','09129564207','0020500003',null,2)

--update dbo.Student SET MobileNumebr = '09129564206' WHERE Id = 1
--update dbo.Student SET [Name] = N'لیلا', LastName = N'مضطربی' WHERE Id = 1
--update dbo.Student SET [Name] = N'مریم', LastName = N'احمدی' WHERE Id = 3

--DELETE dbo.Student WHERE Id = 2

-- Master

SELECT * FROM dbo.[Master]

--INSERT INTO [dbo].[Master]
--           ([Name]
--           ,[LastName]
--           ,[MobileNumber]
--           ,[NationalCode]
--           ,[BirthDate]
--           ,[Card])
--     VALUES
--           (N'ساناز'
--           ,N'عباس زاده'
--           ,N'09129564203'
--           ,N'0020500002'
--           ,null
--           ,'6219861900000001')
--GO
--DELETE dbo.[Master] WHERE Id = 2
--DELETE dbo.[Master] WHERE Id = 3

--Course

SELECT * FROM dbo.[Course]

--INSERT INTO [dbo].[Course]
--           ([Name]
--           ,[Description]
--           ,[Link]
--           ,[MasterId])
--     VALUES
--           (N'پایگاه داده'
--           ,N'تو این دوره خیلی چیزا قراره یاد بگیریم'
--           ,'https://sematec-co.com/course/sql-server-2025-database-implementation/'
--           ,4)
--GO

--Term

SELECT * FROM dbo.Term

--INSERT INTO [dbo].[Term]
--           ([Code]
--           ,[Price]
--           ,[CourseId])
--     VALUES
--           ('0509-Database'
--           ,14900000
--           ,3)
--GO

--لطفا بفرمایید هر استاد چه دوره هایی برگزار میکند و هر دوره چه ترم هایی دارد؟

SELECT * FROM dbo.[Master] M INNER JOIN dbo.Course C ON M.Id = C.MasterId

SELECT * FROM dbo.[Master] M
    INNER JOIN dbo.Course C ON M.Id = C.MasterId
    INNER JOIN dbo.Term T ON C.Id = T.CourseId

--Functions
SELECT GETDATE()

SELECT * FROM [dbo].[StudentTerm]

SELECT * FROM [dbo].[StudentTerm] ST INNER JOIN dbo.Student s ON ST.StudentId = s.Id

--INSERT INTO [dbo].[StudentTerm]
--           ([RegistrationStatus]
--           ,[PaidAmount]
--           ,[StudentId]
--           ,[TermId])
--     VALUES
--           (2
--           ,9000000
--           ,3
--           ,3)
--GO