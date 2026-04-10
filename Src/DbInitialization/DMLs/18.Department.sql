SET IDENTITY_INSERT [dbo].[Department] ON 

INSERT INTO Department(
	   [Id]
      ,[DepartmentCode]
	  ,[DepartmentNo]
      ,[DepartmentName]
	  ,[DepartmentParentId]
	  ,[Status]
)

SELECT 
	   [Department].[DepartmentSerial] AS [Id]
      ,RTRIM([Department].[DepartmentCode]) AS [DepartmentCode]
	  ,RTRIM([Department].[DepartmentNo]) AS [DepartmentNo]
      ,RTRIM([Department].[DepartmentName]) AS [DepartmentName]
	  ,[Department].[DepartmentParentSerial] AS [DepartmentParentId]
	  ,[Department].[Status] AS [Status]
FROM [TIASDB02].[tias].[dbo].[Department] AS [Department]


SET IDENTITY_INSERT [dbo].[Department] OFF


GO