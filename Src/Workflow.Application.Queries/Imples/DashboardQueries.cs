using Dapper;
using Microsoft.EntityFrameworkCore;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries.Imples
{
    public class DashboardQueries : IDashboardQueries
    {
        private readonly WorkflowQueryContext _context;

        public DashboardQueries(WorkflowQueryContext context)
        {
            _context = context;
        }

        public async ValueTask<Dictionary<string, object>> GetAverageTimeDataAsync(CancellationToken cancellationToken)
        {
            var query = @"
WITH MonthData AS (
    SELECT 
        DATEDIFF(MONTH, A.CRDate, GETDATE()) AS DiffMonth,
        COUNT(A.Id) AS TotalCase,
        ISNULL(AVG(DATEDIFF(MINUTE, A.CRDate, B.FinalProcessDate) / 60.0), 0) AS AvgHours
    FROM [db_Workflow].[dbo].[FormInstance] AS A
    INNER JOIN (
        SELECT FormInstanceId, MAX(CRDate) AS FinalProcessDate
        FROM [WorkflowStageHistory]
        GROUP BY FormInstanceId 
    ) AS B ON A.Id = B.FormInstanceId
    WHERE A.StageOrder = 1000 
      AND A.IsFinished = 1
      AND DATEDIFF(MONTH, A.CRDate, GETDATE()) IN (0, 1) -- 本月與上月
      AND DATEDIFF(YEAR, A.CRDate, GETDATE()) <= 1
    GROUP BY DATEDIFF(MONTH, A.CRDate, GETDATE())
)
SELECT 
    -- 本月基本資訊
    FORMAT(GETDATE(), 'yyyy/MM') AS MonthTag,
    ISNULL(Curr.TotalCase, 0) AS TotalCase,
    ISNULL(Curr.AvgHours, 0) AS AvgHours,

    -- 計算平均時間增長率 (Percent Change)
    CASE 
        WHEN ISNULL(Prev.AvgHours, 0) = 0 AND ISNULL(Curr.AvgHours, 0) = 0  THEN 0 
        ELSE ((ISNULL(Curr.AvgHours, 0) - ISNULL(Prev.AvgHours, 0)) / Prev.AvgHours) * 100 
    END AS TrendPercent
FROM (SELECT 1 AS Dummy) D -- 確保即使沒資料也回傳一列
LEFT JOIN MonthData Curr ON Curr.DiffMonth = 0
LEFT JOIN MonthData Prev ON Prev.DiffMonth = 1;
";
            var connection = this._context.Database.GetDbConnection();
            var result = await connection.QueryFirstAsync(query);

            return new Dictionary<string, object>
            {
                { "MonthTag", result.MonthTag },
                { "TotalCase", result.TotalCase },
                { "AvgHours", result.AvgHours },
                { "TrendPercent", result.TrendPercent }
            };
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetAvgDataAsync(DateTime date, CancellationToken cancellationToken)
        {
            var query = @"
-- 1. 產生 1 到 12 的月份數列
WITH Months AS (
    SELECT 1 AS MonthNum
    UNION ALL
    SELECT MonthNum + 1 FROM Months WHERE MonthNum < 12
),
-- 2. 先計算每一張表單的處理總時數
FormDuration AS (
    SELECT 
        F.Id,
        MONTH(F.CRDate) AS [Month],
        YEAR(F.CRDate) AS [Year],
        -- 計算單張表單的時間差
        DATEDIFF(HOUR, MIN(H.CRDate), MAX(H.CRDate)) AS FormHour
    FROM [db_Workflow].[dbo].[FormInstance] AS F
    INNER JOIN [db_Workflow].[dbo].[WorkflowStageHistory] AS H ON F.Id = H.FormInstanceId
    WHERE F.StageOrder = 1000 
      AND F.IsFinished = 1
      AND YEAR(F.CRDate) = YEAR(@Date)
    GROUP BY F.Id, MONTH(F.CRDate), YEAR(F.CRDate)
)
-- 3. 最後再與月份表關聯並加總
SELECT 
    RIGHT('0' + CAST(M.MonthNum AS VARCHAR(2)), 2) AS [Month],
    ISNULL(SUM(D.FormHour), 0) AS TotalHour
FROM Months M
LEFT JOIN FormDuration D ON M.MonthNum = D.[Month]
GROUP BY M.MonthNum
ORDER BY M.MonthNum;
";

            var paramters = new DynamicParameters();
            paramters.Add("Date", date);

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, paramters);

            return results
               .Cast<IDictionary<string, object>>()
               .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetDeptCaseDataAsync(DateTime date, CancellationToken cancellationToken)
        {
            var query = @"
SELECT TOP 5  A.DepartmentName, COUNT(1) AS TotalCase
FROM Department AS A
INNER JOIN FormInstance AS B ON A.Id = B.DepartmentId
WHERE StageOrder = 1000 AND DATEDIFF(YEAR, B.CRDate, @Date) = 0
GROUP BY A.DepartmentName
";

            var paramters = new DynamicParameters();
            paramters.Add("Date", date);

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, paramters);

            return results
               .Cast<IDictionary<string, object>>()
               .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<string> GetPendingReviewDataAsync(CancellationToken cancellationToken)
        {
            var query = @"
SELECT COUNT(1) AS PendingCount 
FROM FormInstance 
WHERE StageOrder > 1      -- 排除申請者草稿/發起階段
    AND StageOrder < 1000 -- 排除已結案階段
    AND IsFinished = 0    -- 0 表示尚未結案（待簽核）
";

            var connection = this._context.Database.GetDbConnection();
            var result = await connection.QueryFirstAsync<int>(query);

            return result.ToString();
        }

        public async ValueTask<string> GetSavePaperDataAsync(CancellationToken cancellationToken)
        {
            var query = @"
SELECT COUNT(1) AS SavePaperCount FROM FormInstance 
WHERE StageOrder = 1000 AND IsFinished = 1
";

            var connection = this._context.Database.GetDbConnection();
            var result = await connection.QueryFirstAsync<int>(query);

            return result.ToString();

            throw new NotImplementedException();
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetStayCaseDataAsync(CancellationToken cancellationToken)
        {
            var query = @"
SELECT
	A.FormNo,
	A.FormName,
	C.Name AS Applicant,
	D.StageName AS StageName,
	DATEDIFF(MINUTE, B.FinalProcessDate, GETDATE()) / 60.0 AS StagnantHours
FROM FormInstance AS A
INNER JOIN (
    SELECT FormInstanceId, MAX(CRDate) AS FinalProcessDate
    FROM [WorkflowStageHistory]
    GROUP BY FormInstanceId 
) AS B ON A.Id = B.FormInstanceId
INNER JOIN [User] AS C ON A.CRUserId = C.Id 
INNER JOIN WorkflowStageInstance AS D ON A.Id = D.FormInstanceId AND A.StageOrder = D.StageOrder
WHERE A.StageOrder > 1 AND A.StageOrder < 1000 AND DATEDIFF(HOUR, B.FinalProcessDate, GETDATE()) >= 48
ORDER BY StagnantHours DESC
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query);

            return results
               .Cast<IDictionary<string, object>>()
               .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }


    }
}
