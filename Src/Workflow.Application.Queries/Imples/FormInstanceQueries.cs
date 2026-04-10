using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries.Imples
{
    class FormInstanceQueries : IFormInstanceQueries
    {
        private readonly WorkflowQueryContext _context;

        public FormInstanceQueries(WorkflowQueryContext context)
        {
            _context = context;
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetWorkflowStageDataAsync(string formTemplateId, string brunchName, string userId, CancellationToken cancellationToken)
        {
            var paramters = new DynamicParameters();
            paramters.Add("FormTemplateId", formTemplateId);
            paramters.Add("BranchName", brunchName);
            paramters.Add("UserId", userId);

            var query = @"
DECLARE @BranchJson NVARCHAR(MAX) SET @BranchJson = '';

/* 取出指定分支的 BranchJson（依 BranchName） */
SELECT TOP(1) @BranchJson = B.[value]
FROM FormTemplate FT
CROSS APPLY OPENJSON(FT.WorkflowJson) AS B
WHERE FT.Id = @FormTemplateId
  AND LTRIM(RTRIM(JSON_VALUE(B.[value], '$.BranchName'))) = LTRIM(RTRIM(@BranchName));

/* 乾淨環境 */
IF OBJECT_ID('tempdb..#PARENT')     IS NOT NULL DROP TABLE #PARENT;
IF OBJECT_ID('tempdb..#SUB')        IS NOT NULL DROP TABLE #SUB;
IF OBJECT_ID('tempdb..#SUB_RULE')   IS NOT NULL DROP TABLE #SUB_RULE;
IF OBJECT_ID('tempdb..#SUB_EMP')    IS NOT NULL DROP TABLE #SUB_EMP;

/* =========================
   1) 主關卡（不配簽核人）
   ========================= */
SELECT
    CAST(JSON_VALUE(S.[value], '$.StageName') AS NVARCHAR(200))   AS StageName,
    TRY_CONVERT(INT, JSON_VALUE(S.[value], '$.StageOrder'))       AS StageOrder,
    JSON_VALUE(S.[value], '$.StageType')                          AS StageType,
    JSON_VALUE(S.[value], '$.ApprovalType')                       AS ApprovalType,
    JSON_VALUE(S.[value], '$.TargetStageType')                    AS TargetStageType,
    TRY_CONVERT(INT, JSON_VALUE(S.[value], '$.TargetStageOrder')) AS TargetStageOrder,
    S.[value]                                                     AS StageJson
INTO #PARENT
FROM OPENJSON(@BranchJson, '$.WorkflowStages') S
WHERE JSON_VALUE(S.[value], '$.StageName') IS NOT NULL;

CREATE UNIQUE CLUSTERED INDEX IX_PARENT ON #PARENT(StageOrder, StageName);

/* =========================
   2) 子關卡（展開 WorkflowSubStages）
      - 子層 FieldPermissions、通知、ActionNumber
      - 規則來源：Approver.*
   ========================= */
SELECT
    P.StageName  AS ParentStageName,
    P.StageOrder AS ParentStageOrder,
    CAST(JSON_VALUE(SS.[value], '$.SubStageName') AS NVARCHAR(200))  AS SubStageName,
    TRY_CONVERT(INT, JSON_VALUE(SS.[value], '$.ReviewLevel'))        AS ReviewLevel,
    TRY_CONVERT(bit, JSON_VALUE(SS.[value], '$.TeamPlusNotify'))     AS TeamPlusNotify,
    TRY_CONVERT(bit, JSON_VALUE(SS.[value], '$.EmailNotify'))        AS EmailNotify,
    TRY_CONVERT(INT, JSON_VALUE(SS.[value], '$.ActionNumber'))       AS ActionNumber,
    COALESCE(JSON_QUERY(SS.[value], '$.FieldPermissions'), '[]')     AS FieldPermissionsJson,
	COALESCE(JSON_QUERY(SS.[value], '$.ApprovalRules'), '[]')		 AS ApprovalRulesJson,
    JSON_VALUE(SS.[value], '$.Approver.DepartmentType')              AS DepartmentType,
    JSON_VALUE(SS.[value], '$.Approver.DepartmentId')                AS DepartmentId,
    TRY_CONVERT(INT, JSON_VALUE(SS.[value], '$.Approver.TreeLevel')) AS TreeLevel,
    JSON_QUERY(SS.[value], '$.Approver.PositionIds')                 AS PositionIdsJson,
    JSON_QUERY(SS.[value], '$.Approver.RoleIds')                     AS RoleIdsJson,
    JSON_QUERY(SS.[value], '$.Approver.EmployeeIds')                 AS EmployeeIdsJson
INTO #SUB
FROM #PARENT P
OUTER APPLY OPENJSON(P.StageJson, '$.WorkflowSubStages') SS;

CREATE UNIQUE CLUSTERED INDEX IX_SUB
ON #SUB(ParentStageOrder, ParentStageName, ReviewLevel, SubStageName);

/* =========================
   3) 規則視圖（語意清楚）
   ========================= */
SELECT
    ParentStageName,
    ParentStageOrder,
    SubStageName,
    ReviewLevel,
    TeamPlusNotify,
    EmailNotify,
    ActionNumber,
	ApprovalRulesJson,
    FieldPermissionsJson,
    DepartmentType,
    DepartmentId,
    TreeLevel,
    PositionIdsJson,
    RoleIdsJson,
    EmployeeIdsJson
INTO #SUB_RULE
FROM #SUB;

/* =========================
   4) 申請人、祖先、員工清單 + 子層規則配對
   ========================= */
;WITH APPLICANT_BASE AS (
    SELECT TOP (1) EmployeeId, DepartmentId AS ApplicantDeptId
    FROM DBO.EmployeeCompany
    WHERE EmployeeId = @UserId AND StatusId = 2 AND Active = 1
    ORDER BY Id DESC
),
ALL_ANCESTORS AS (
    SELECT OU.DepartmentId AS StartDeptId, OU.DepartmentId AS AncestorDeptId, 0 AS Lvl
    FROM OrgUnit OU
    UNION ALL
    SELECT A.StartDeptId, OU.DepartmentParentId, A.Lvl + 1
    FROM ALL_ANCESTORS A
    JOIN OrgUnit OU ON OU.DepartmentId = A.AncestorDeptId
    WHERE OU.DepartmentParentId IS NOT NULL AND A.Lvl < 10
),
EMPLOYEELIST AS (
    SELECT
        B.Id AS EmployeeId,
        C.Id AS PositionId,
        D.Id AS DepartmentId
    FROM DBO.EmployeeCompany AS A
    LEFT JOIN DBO.Employee         AS B ON A.EmployeeId         = B.Id
    LEFT JOIN DBO.EmployeePosition AS C ON A.EmployeePositionId = C.Id
    LEFT JOIN DBO.Department       AS D ON A.DepartmentId       = D.Id
    WHERE A.StatusId = 2 AND A.Active = 1
),
MATCHED AS (
    SELECT DISTINCT
        SR.ParentStageName,
        SR.ParentStageOrder,
        SR.SubStageName,
        SR.ReviewLevel,
        EL.EmployeeId
    FROM #SUB_RULE SR
    JOIN EMPLOYEELIST EL
      ON (
           /* 部門條件 */
           CASE
             WHEN SR.DepartmentType = N'指定部門'
               THEN CASE WHEN (SR.DepartmentId IS NULL OR SR.DepartmentId = ''
                               OR TRY_CONVERT(INT, SR.DepartmentId) = EL.DepartmentId) THEN 1 ELSE 0 END
             WHEN SR.DepartmentType = N'組織樹層級'
               THEN CASE WHEN EXISTS (
                        SELECT 1
                        FROM ALL_ANCESTORS AA
                        CROSS JOIN APPLICANT_BASE AB
                        WHERE AA.StartDeptId = AB.ApplicantDeptId
                          AND AA.Lvl = ISNULL(SR.TreeLevel, 0)
                          AND AA.AncestorDeptId = EL.DepartmentId
                    ) THEN 1 ELSE 0 END
             ELSE 1
           END = 1
         )
     AND (
           /* 職位條件：NULL 或 []=通配；否則需包含（INT 對 INT）*/
           SR.PositionIdsJson IS NULL
           OR NOT EXISTS (SELECT 1 FROM OPENJSON(SR.PositionIdsJson))
           OR EXISTS (SELECT 1 FROM OPENJSON(SR.PositionIdsJson) P
                      WHERE TRY_CONVERT(INT, P.[value]) = EL.PositionId)
         )
     AND (
           /* 角色條件：NULL 或 []=通配；否則需交集（INT 對 INT）*/
           SR.RoleIdsJson IS NULL
           OR NOT EXISTS (SELECT 1 FROM OPENJSON(SR.RoleIdsJson))
           OR EXISTS (
               SELECT 1
               FROM OPENJSON(SR.RoleIdsJson) R
               JOIN EmployeeRole ER
                 ON ER.RoleTypeId = TRY_CONVERT(bigint, R.[value])
                AND ER.EmployeeId = EL.EmployeeId
           )
         )
     AND (
           /* 指定員工：NULL 或 []=通配；否則需包含 */
           SR.EmployeeIdsJson IS NULL
           OR NOT EXISTS (SELECT 1 FROM OPENJSON(SR.EmployeeIdsJson))
           OR EXISTS (SELECT 1 FROM OPENJSON(SR.EmployeeIdsJson) EID
                      WHERE TRY_CONVERT(INT, EID.[value]) = EL.EmployeeId)
         )
)
SELECT
    M.ParentStageOrder,
    M.ParentStageName,
    M.SubStageName,
    M.ReviewLevel,
    EL.DepartmentId,
    D.DepartmentName,
    EL.PositionId,
    EP.PositionName,
    E.Id    AS EmployeeId,
    E.CName AS EmployeeName
INTO #SUB_EMP
FROM MATCHED M
LEFT JOIN EMPLOYEELIST          EL ON EL.EmployeeId = M.EmployeeId
LEFT JOIN DBO.Employee          E  ON E.Id          = EL.EmployeeId
LEFT JOIN DBO.Department        D  ON D.Id          = EL.DepartmentId
LEFT JOIN DBO.EmployeePosition  EP ON EP.Id         = EL.PositionId
OPTION (MAXRECURSION 100);

CREATE CLUSTERED INDEX IX_SUBEMP
ON #SUB_EMP(ParentStageOrder, ParentStageName, ReviewLevel, SubStageName, EmployeeId);

/* =========================
   5) 最終輸出：每筆主關卡 + WorkflowSubStagesJson(子關卡全集合)
   ========================= */
SELECT
    P.StageOrder,
    P.StageName,
    P.StageType,
    P.ApprovalType,
    P.TargetStageType,
    P.TargetStageOrder,

    /* 子關卡完整 JSON 陣列：包含原子關卡欄位、Approver、FieldPermissions、配對後 Employees[] */
    (
        SELECT
            SR.ReviewLevel,
            SR.SubStageName,
            SR.TeamPlusNotify,
            SR.EmailNotify,
            SR.ActionNumber,
            /* 子關卡自己的欄位權限 */
            JSON_QUERY(COALESCE(SR.FieldPermissionsJson, '[]')) AS FieldPermissions,
			JSON_QUERY(COALESCE(SR.ApprovalRulesJson, '[]')) AS ApprovalRules,
            /* 依子關卡規則配到的實際簽核人清單 */
            (
                SELECT DISTINCT
                       SE.EmployeeId,
                       SE.EmployeeName,
                       SE.DepartmentId,
                       SE.DepartmentName,
                       SE.PositionId,
                       SE.PositionName
                FROM #SUB_EMP SE
                WHERE SE.ParentStageOrder = SR.ParentStageOrder
                  AND SE.ParentStageName  = SR.ParentStageName
                  AND SE.ReviewLevel      = SR.ReviewLevel
                  AND SE.SubStageName     = SR.SubStageName
                ORDER BY SE.EmployeeId
                FOR JSON PATH
            ) AS Approvers
        FROM #SUB_RULE SR
        WHERE SR.ParentStageOrder = P.StageOrder AND SR.ParentStageName  = P.StageName
        ORDER BY SR.ReviewLevel, SR.SubStageName
        FOR JSON PATH
    ) AS WorkflowSubStagesJson
FROM #PARENT P
ORDER BY P.StageOrder, P.StageName;

/* 清理暫存表 */
DROP TABLE IF EXISTS #SUB_EMP, #SUB_RULE, #SUB, #PARENT;
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, paramters);

            return results
               .Cast<IDictionary<string, object>>()
               .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }

        public async ValueTask<IEnumerable<Dictionary<string, object>>> GetReviewDataAsync(string formName, string departmentId, string userId, CancellationToken cancellationToken)
        {
            var where = " 1 = 1";
            var paramters = new DynamicParameters();
            
            paramters.Add("UserId", userId);

            if (!string.IsNullOrEmpty(formName))
            {
                where += $" AND A.FormName LIKE @FormName";
                paramters.Add("FormName", formName);
            }

            if (!string.IsNullOrEmpty(departmentId))
            {
                where += $" AND A.DepartmentId LIKE @DepartmentId";
                paramters.Add("DepartmentId", departmentId);
            }

            var query = $@"
WITH AvailableSubStages AS
(
    SELECT 
        A.Id                   AS FormInstanceId,
        A.FormNo,
        A.FormName,
		A.[Version],
        A.StageOrder,
        A.Description,
		A.CRDate,
		B.StageName,
        B.Id                   AS WorkflowStageInstanceId,
        C.Id                   AS WorkflowSubStageInstanceId,
        C.SubStageName,
		C.ReviewStatus,
        J.EmployeeId           AS ApproverEmployeeId,
        J.EmployeeName         AS ApproverEmployeeName,
        D.ApproverId,                               -- 被代理人
        D.AgentId              AS AgentUserId,       -- 代理人 (= @UserId)
		E.DepartmentName
    FROM FormInstance AS A
    INNER JOIN WorkflowStageInstance AS B ON  A.Id = B.FormInstanceId AND A.StageOrder = B.StageOrder -- 同一關
    INNER JOIN WorkflowSubStageInstance AS C ON B.Id = C.WorkflowStageInstanceId 
		AND C.ReviewLevel = (
			SELECT MIN(C2.ReviewLevel) FROM WorkflowSubStageInstance AS C2
			WHERE C2.WorkflowStageInstanceId = B.Id AND C2.ReviewStatus = 0
		)
    CROSS APPLY OPENJSON(C.ApproversJson)
    WITH (
        EmployeeId   nvarchar(50)  '$.EmployeeId',
        EmployeeName nvarchar(100) '$.EmployeeName'
    ) AS J
    LEFT JOIN AgentSetting AS D
    ON  D.ApproverId   = J.EmployeeId           -- 被代理人 = JSON 中簽核人
    AND D.AgentId      = @UserId               -- 代理人 = 目前登入者
    AND ( GETDATE() BETWEEN D.StartDate AND ISNULL(D.EndDate, '9999-12-31') )
    AND D.Status = 1
    AND (
        D.FormTemplateIdsJson IS NULL           -- 沒設定 → 不限制表單樣板
        OR EXISTS (
            SELECT 1
            FROM OPENJSON(D.FormTemplateIdsJson) AS FT
            WHERE FT.[value] = CAST(A.FormTemplateId AS nvarchar(50))
        )
    )
	LEFT JOIN Department AS E ON A.DepartmentId = E.Id
    WHERE 
        
        -- 表單狀態：非草稿、未結案，依你實際定義調整
        A.IsFinished = 0
        AND A.StageOrder > 1
        AND A.StageOrder < 1000
        -- 本人是簽核人或為代理人
        AND ( J.EmployeeId = @UserId OR D.Id IS NOT NULL )
)

SELECT DISTINCT
    ROW_NUMBER() OVER(ORDER BY CRDate DESC) AS Sort,
    FormInstanceId,
    WorkflowSubStageInstanceId AS SubStageId,
	[Version],
    FormNo,
    FormName,
    StageOrder,
	ReviewStatus,
	DepartmentName,
	StageName,
	SubStageName,
	CRDate,
    Description
FROM AvailableSubStages
ORDER BY CRDate DESC;
";

            var connection = this._context.Database.GetDbConnection();
            var results = await connection.QueryAsync(query, paramters);

            return results
               .Cast<IDictionary<string, object>>()
               .Select(it => it.ToDictionary(it => it.Key, it => it.Value));
        }
    }
}
