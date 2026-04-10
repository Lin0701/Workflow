SET IDENTITY_INSERT [dbo].[EmployeeCompany] ON 

INSERT INTO EmployeeCompany(
	   [Id]
      ,[EmployeeId]
      ,[CompanyId]
      ,[DepartmentId]
      ,[EmployeePositionId]
      ,[Active]
	  ,[StatusId]
	  ,[TakeOffice]
	  ,[LeaveOffice]
	  ,[Pause1]
	  ,[Resume1]
	  ,[Pause2]
	  ,[Resume2]
	  ) 
SELECT 
	   [EmployeeCompany].[EmployeeCompanySerial] AS [Id]
      ,[EmployeeCompany].[EmployeeSerial] AS [EmployeeId]
      ,[EmployeeCompany].[CompanySerial] AS [CompanyId]
      ,[EmployeeCompany].[DepartmentSerial] AS [DepartmentId]
	  ,ISNULL([EmployeePosition].[Id], 67) AS [EmployeePositionId]
      ,[EmployeeCompany].[Active]
	  ,[EmployeeCompany].[Status]
	  ,[EmployeeCompany].[TakeOffice]
	  ,[EmployeeCompany].[LeaveOffice]
	  ,[Pause1]
	  ,[Resume1]
	  ,[Pause2]
	  ,[Resume2]
FROM [TIASDB02].[tias].[dbo].[EmployeeCompany] AS [EmployeeCompany]
JOIN [Employee] ON [Employee].[Id]=[EmployeeCompany].[EmployeeSerial]
LEFT JOIN [EmployeePosition] ON [EmployeePosition].[Id]=[EmployeeCompany].[EmployeePositionSerial]

SET IDENTITY_INSERT [dbo].[EmployeeCompany] OFF

GO