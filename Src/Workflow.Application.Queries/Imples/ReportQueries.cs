using Dapper;
using Microsoft.Data.SqlClient.Server;
using Microsoft.EntityFrameworkCore;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries.Imples
{
    public class ReportQueries : IReportQueries
    {
        private readonly IWorkflowContext _context;

        public ReportQueries(IWorkflowContext context)
        {
            _context = context;
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetHeadAsync(string formId)
        {
            var query = @"
SELECT
	A.Name,
    CASE WHEN B.HasOption = 1 
         THEN COALESCE(S.DisplayText, A.Value)
         ELSE A.Value
    END AS Value
FROM [FormDetail] AS A
JOIN [FieldType] AS B ON A.FieldTypeId = B.Id
OUTER APPLY(
	-- 靜態來源（FormDetailOption）
	SELECT TOP (1) C.Name AS DisplayText FROM FormDetailOption AS C
	WHERE B.OptionSourceType <> 2 AND C.FormDetailId = A.Id AND C.Value = A.Value
	UNION ALL
	-- 動態來源：SystemParameter
    SELECT TOP (1) D.Text AS DisplayText
    FROM SystemParameter D
    WHERE B.OptionSourceType = 2
      AND B.SourceName = 'SystemParameter'
      AND D.ParentId  = B.SourceType
      AND D.Value = A.Value
) S
WHERE A.FormId = @FormId AND A.Type = 1";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, new { FormId = formId });

            return results
                .Cast<IDictionary<string, object>>()
                .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetBodyAsync(string formId)
        {
            var query = $@"
DECLARE @Columns NVARCHAR(MAX), @Query NVARCHAR(MAX);

-- 動態生成 Name 欄位名稱
SELECT @Columns = STRING_AGG(QUOTENAME(Name), ', ')
FROM (
    SELECT DISTINCT Name
    FROM FormDetail
    WHERE FormId = @FormId AND Type = 2 AND Row = 1
) AS DistinctNames; 

-- 動態 PIVOT 查詢
SET @Query = '
WITH SplitValues AS (
    SELECT
        [Name],
        [Row],
        [FormId],
        [FormDetailId],
        STRING_AGG([Value], '','') AS [Value]
    FROM (
        SELECT 
            A.FormId,
            A.[Name],
            A.[Row],
            A.[FormDetailId],
            CASE WHEN B.Id IS NOT NULL THEN B.Name ELSE A.[SingleValue] END AS [Value]
        FROM (
            SELECT
                A.Id AS [FormDetailId],
                A.[FormId],
                A.[Row],
                A.[Name],
                value_split.[Value] AS [SingleValue]
            FROM [FormDetail] AS A
            CROSS APPLY STRING_SPLIT(Value, '';'') AS value_split
            WHERE A.Type = 2 AND FormId = @FormId
        ) AS A
        LEFT JOIN [FormDetailOption] AS B ON A.[FormDetailId] = B.[FormDetailId] AND A.[SingleValue] = B.[Value]
    ) AS F
    GROUP BY F.[FormId], F.[FormDetailId], F.[Row], F.[Name]
)
SELECT *
FROM (
    SELECT
        [Row] AS 項次,
		[Name],
		[Value]
    FROM [SplitValues]
) AS SourceTable
PIVOT (
    MAX(Value)
    FOR Name IN (' + @Columns + ')
) AS PivotTable;';

EXEC sp_executesql @Query;";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, new { FormId = formId });

            return results
                .Cast<IDictionary<string, object>>()
                .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetReviewDataAsync(string formInstanceId)
        {
            var query = @"
SELECT 
    A.StageName,
    A.ActionName,
    B.Comment,
    B.CRDate AS SignDate,
	C.[Cname] AS [ApproverName],
    D.[DepartmentName],
    E.[PositionName],
    '' AS Sign
FROM (
    SELECT DISTINCT StageName, ActionName
    FROM WorkflowStageHistory
    WHERE FormInstanceId = @FormInstanceId
) AS A
CROSS APPLY (
    SELECT TOP 1 Id, CRDate, Comment, ApproverJson
    FROM WorkflowStageHistory AS H
    WHERE H.FormInstanceId = @FormInstanceId
      AND H.StageName = A.StageName
      AND H.ActionName = A.ActionName
    ORDER BY CRDate DESC
) AS B
OUTER APPLY (
    SELECT
        EmployeeId   = TRY_CAST(CASE WHEN ISJSON(B.ApproverJson)=1 THEN JSON_VALUE(B.ApproverJson,'$.EmployeeId')   END AS int),
        DepartmentId = TRY_CAST(CASE WHEN ISJSON(B.ApproverJson)=1 THEN JSON_VALUE(B.ApproverJson,'$.DepartmentId') END AS int),
        PositionId   = TRY_CAST(CASE WHEN ISJSON(B.ApproverJson)=1 THEN JSON_VALUE(B.ApproverJson,'$.PositionId')   END AS int)
) J
LEFT JOIN Employee         C ON J.EmployeeId   = C.Id
LEFT JOIN Department       D ON J.DepartmentId = D.Id
LEFT JOIN EmployeePosition E ON J.PositionId   = E.Id
WHERE C.[Cname] IS NOT NULL AND D.[DepartmentName] IS NOT NULL AND E.[PositionName] IS NOT NULL
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, new { FormInstanceId = formInstanceId });

            return results
                .Cast<IDictionary<string, object>>()
                .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetFieldDataAsync(string formInstanceId, int groupSort)
        {
            var query = @"
SELECT 
    A.Id,
    A.FormInstanceId,
    A.Label,
    A.Name,
	FT.Id AS FieldTypeId,
	CAST(JSON_VALUE(A.FieldSettingJson, '$.Sort') AS int) AS Sort,
    CAST(JSON_VALUE(A.FieldSettingJson, '$.Row')  AS int) AS [Row],
    ISNULL(Opt.OptionValue, A.Value) AS Value
FROM FieldInstance AS A
OUTER APPLY (
    SELECT OptionValue
    FROM OPENJSON(A.FieldSettingJson, '$.FieldOptions')
    WITH (
        OptionKey   nvarchar(200) '$.Key',
        OptionValue nvarchar(200) '$.Value'
    ) O
    WHERE O.OptionKey = A.Value
) AS Opt
JOIN FieldType AS FT ON FT.Id = CAST(JSON_VALUE(A.FieldSettingJson, '$.FieldType.Id') AS bigint)
WHERE A.FormInstanceId = @FormInstanceId 
AND CAST(JSON_VALUE(A.FieldSettingJson, '$.GroupSort') AS int) = @GroupSort;
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, new 
            { 
                FormInstanceId = formInstanceId,
                GroupSort = groupSort
            });

            return results
                .Cast<IDictionary<string, object>>()
                .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetTableDataAsync(string formInstanceId, int groupSort)
        {
            var query = $@"
DECLARE @Columns NVARCHAR(MAX);
DECLARE @Query   NVARCHAR(MAX);

-- 先算出要 PIVOT 的欄位清單
SELECT @Columns = STRING_AGG(QUOTENAME(Name), ', ')
FROM (
    SELECT A.Name
    FROM FieldInstance AS A
    JOIN FieldType AS B ON B.Id = CAST(JSON_VALUE(A.FieldSettingJson, '$.FieldType.Id') AS bigint)
    WHERE A.FormInstanceId = @FormInstanceId
        AND CAST(JSON_VALUE(A.FieldSettingJson, '$.GroupSort') AS int) = @GroupSort
        AND CAST(JSON_VALUE(A.FieldSettingJson, '$.Row') AS int) = 1
) AS DistinctNames;

-- 整個 CTE + PIVOT 都丟進動態字串
SET @Query = N'
;WITH SplitValues AS (
    SELECT 
        A.Id,
        A.FormInstanceId,
        A.Label,
        A.Name,
        FT.Id       AS FieldTypeId,
        FT.ParentId,
        CAST(JSON_VALUE(A.FieldSettingJson, ''$.Sort'') AS int) AS Sort,
        CAST(JSON_VALUE(A.FieldSettingJson, ''$.Row'')  AS int) AS [Row],
        ISNULL(Opt.OptionValue, A.Value) AS Value
    FROM FieldInstance AS A
    OUTER APPLY (
        SELECT OptionValue
        FROM OPENJSON(A.FieldSettingJson, ''$.FieldOptions'')
        WITH (
            OptionKey   nvarchar(200) ''$.Key'',
            OptionValue nvarchar(200) ''$.Value''
        ) O
        WHERE O.OptionKey = A.Value
    ) AS Opt
    JOIN FieldType AS FT 
        ON FT.Id = CAST(JSON_VALUE(A.FieldSettingJson, ''$.FieldType.Id'') AS bigint)
    WHERE A.FormInstanceId = @FormInstanceId
      AND CAST(JSON_VALUE(A.FieldSettingJson, ''$.GroupSort'') AS int) = @GroupSort
)
SELECT *
FROM (
    SELECT [Row], [Name] AS [FieldName], [Value]
    FROM SplitValues
) AS SourceTable
PIVOT (
    MAX(Value)
    FOR FieldName IN (' + @Columns + N')
) AS PivotTable;
';

EXEC sp_executesql
    @Query,
    N'@FormInstanceId bigint, @GroupSort int',
    @FormInstanceId = @FormInstanceId,
    @GroupSort      = @GroupSort;
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, new 
            { 
                FormInstanceId = formInstanceId, 
                GroupSort = groupSort 
            });

            return results
                .Cast<IDictionary<string, object>>()
                .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }
    }
}
