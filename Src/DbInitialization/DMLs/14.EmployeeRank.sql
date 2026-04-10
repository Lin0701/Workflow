SET IDENTITY_INSERT [dbo].[EmployeeRank] ON 

INSERT INTO EmployeeRank(
	   [Id]
      ,[RankName]
)

SELECT 
	   [EmployeeRank].[EmployeeRankSerial] AS [Id]
      ,[EmployeeRank].[RankName]
FROM [TIASDB02].[tias].[dbo].[EmployeeRank] AS [EmployeeRank]

SET IDENTITY_INSERT [dbo].[EmployeeRank] OFF

GO