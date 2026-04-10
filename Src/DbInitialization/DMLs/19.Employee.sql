SET IDENTITY_INSERT [dbo].[Employee] ON 

INSERT INTO Employee
(
	[Id]
	,[EmployeeID]
	,[Cname]
	,[SexId]
	,[IDNumber]
	,[CardCode]
	,[BirthDay]
	,[PauseDay]
	,[Email]
) 
SELECT 
	   [Employee].[EmployeeSerial] AS [Id]
	   ,RTRIM([Employee].[EmployeeID]) AS [EmployeeID]
      ,[Employee].[Cname]
      ,ISNULL([Employee].[Sex], 1) AS [SexId]
	  ,RTRIM([Employee].[ID]) AS [IDNumber]
	  ,RTRIM([Employee].[CardCode]) AS [CardCode]
	  ,[BirthDay]
	  ,[PauseDay]
	  ,CASE WHEN [Email] IS NULL THEN '' ELSE [Email] END AS Email
FROM [TIASDB02].[tias].[dbo].[Employee] AS [Employee]

SET IDENTITY_INSERT [dbo].[Employee] OFF

GO