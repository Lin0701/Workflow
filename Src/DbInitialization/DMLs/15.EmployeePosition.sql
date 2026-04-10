SET IDENTITY_INSERT [dbo].[EmployeePosition] ON 

INSERT INTO EmployeePosition(
	   [Id]
      ,[PositionName]
	  ,[EmployeePositionKindId]
	  ,[Code]
	  ,[Boss]
)

SELECT 
	   [EmployeePosition].[EmployeePositionSerial] AS [Id]
      ,[EmployeePosition].[PositionName]
	  ,[EmployeePosition].[EmployeePositionKindSerial]
	  ,RTRIM([EmployeePosition].[Code]) AS [Code]
	  ,[Boss]
FROM [TIASDB02].[tias].[dbo].[EmployeePosition] AS [EmployeePosition]

SET IDENTITY_INSERT [dbo].[EmployeePosition] OFF

GO