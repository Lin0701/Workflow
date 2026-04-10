INSERT INTO [User](
	   [Id]
      ,[Name]
      ,[Account]
)
SELECT 
	   [EmployeeSerial]      
      ,[Cname]
	  ,RTRIM([EmployeeID])
FROM TIASDB02.tias.dbo.Employee AS Employee
WHERE RTRIM([EmployeeID]) <> ''
UNION ALL
SELECT 
	   [EmployeeSerial]      
      ,[Cname]
	  ,'A' + RIGHT('00000'+ CAST(ROW_NUMBER() OVER (ORDER BY Employee.Id) AS VARCHAR(5)),5)
FROM TIASDB02.tias.dbo.Employee AS Employee
WHERE RTRIM([EmployeeID]) = ''

GO


