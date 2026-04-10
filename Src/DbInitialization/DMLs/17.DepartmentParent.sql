SET IDENTITY_INSERT [dbo].[DepartmentParent] ON 

INSERT INTO DepartmentParent(
	   [Id]
      ,[Name]
)

SELECT 
	   [DepartmentParent].[DepartmentParentSerial] AS [Id]
      ,RTRIM([DepartmentParent].[Name]) AS [Name]
FROM [TIASDB02].[tias].[dbo].[DepartmentParent] AS [DepartmentParent]


SET IDENTITY_INSERT [dbo].[DepartmentParent] OFF


GO