
SET IDENTITY_INSERT [dbo].[Company] ON 

INSERT INTO Company(
	   [Id]
      ,[CmpName]
      ,[CmpShort]
)

SELECT 
	   [Company].[CompanySerial] AS [Id]
      ,RTRIM([Company].[CmpName]) AS [CmpName]
      ,RTRIM([Company].[CmpShort]) AS [CmpShort]
FROM [TIASDB02].[tias].[dbo].[Company] AS [Company]

SET IDENTITY_INSERT [dbo].[Company] OFF

GO



