select * from dbo.Course where Id = 3
select * from dbo.[Master] where Id = 2

select * from dbo.Course

select * from dbo.Student

select GETDATE()
select DATEADD(year,-20,getdate())

update dbo.Student
set BirthDate = DATEADD(year,-20,getdate())