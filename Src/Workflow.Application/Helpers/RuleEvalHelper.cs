using System.Globalization;
using Workflow.Application.Commands;
using Workflow.Domain.Model;

namespace Workflow.Application.Helpers
{
    public static class RuleEvalHelper
    {
        public static bool EvaluateAll(List<ApprovalRuleDTO> rules, List<FieldInstance> fieldInstances)
        {
            bool result = true;
            string pendingOp = "AND";

            foreach (var item in rules)
            {
                bool itemResult = RuleEvalHelper.EvaluateSingle(item, fieldInstances);
                result = (pendingOp?.ToUpperInvariant()) switch
                {
                    "OR" => result || itemResult,
                    _ => result && itemResult, // 預設 AND
                };
                pendingOp = item.LogicalOperator;
            }

            return result;
        }


        public static bool EvaluateSingle(ApprovalRuleDTO rule, List<FieldInstance> fieldInstances)
        {
            // 空集合直接 false（無可判斷對象）
            if (fieldInstances is null || fieldInstances.Count == 0) return false;

            // 解析運算子
            if (!OperatorHelper.TryParse(rule.Operator, out var op)) return false;

            // 預先整理右值（避免每筆 item 都重複轉型）
            var rightRaw = rule.Value?.Trim();

            var rightParsed = new RightValueCache(
                raw: rightRaw,
                isNumber: TryNumber(rightRaw, out var rn), number: rn,
                isDate: TryDate(rightRaw, out var rd), date: rd,
                isBool: bool.TryParse(rightRaw, out var rb), boolean: rb
            );

            // 逐筆檢查（ANY）
            foreach (var item in fieldInstances.Where(x => x.Name == rule.FieldName))
            {
                var leftRaw = item?.Value?.Trim();

                // 數字比較
                if (TryNumber(leftRaw, out var ln) && rightParsed.IsNumber)
                {
                    if (CompareNumber(ln, rightParsed.Number, op)) return true;
                    continue;
                }

                // 日期比較
                if (TryDate(leftRaw, out var ld) && rightParsed.IsDate)
                {
                    if (CompareDate(ld, rightParsed.Date, op)) return true;
                    continue;
                }

                // 布林比較
                if (bool.TryParse(leftRaw, out var lb) && rightParsed.IsBool)
                {
                    if (CompareBool(lb, rightParsed.Boolean, op)) return true;
                    continue;
                }

                // 字串比較（不分大小寫）
                if (CompareString(leftRaw ?? string.Empty, rightRaw ?? string.Empty, op, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            // 全部都沒命中
            return false;
        }

        private readonly struct RightValueCache
        {
            public RightValueCache(string? raw, bool isNumber, double number, bool isDate, DateTime date, bool isBool, bool boolean)
            {
                Raw = raw;
                IsNumber = isNumber; Number = number;
                IsDate = isDate; Date = date;
                IsBool = isBool; Boolean = boolean;
            }
            public string? Raw { get; }
            public bool IsNumber { get; }
            public double Number { get; }
            public bool IsDate { get; }
            public DateTime Date { get; }
            public bool IsBool { get; }
            public bool Boolean { get; }
        }

        private static bool CompareString(string l, string r, Operator op, StringComparison cmp) => op switch
        {
            Operator.Equal => string.Equals(l, r, cmp),
            Operator.NotEqual => !string.Equals(l, r, cmp),
            Operator.Contains => l.IndexOf(r, cmp) >= 0,
            Operator.NotContains => l.IndexOf(r, cmp) < 0,
            Operator.GreaterThan => string.Compare(l, r, cmp) > 0,
            Operator.GreaterThanOrEqual => string.Compare(l, r, cmp) >= 0,
            Operator.LessThan => string.Compare(l, r, cmp) < 0,
            Operator.LessThanOrEqual => string.Compare(l, r, cmp) <= 0,
            _ => false
        };

        private static bool CompareNumber(double l, double r, Operator op) => op switch
        {
            Operator.Equal => l == r,
            Operator.NotEqual => l != r,
            Operator.GreaterThan => l > r,
            Operator.GreaterThanOrEqual => l >= r,
            Operator.LessThan => l < r,
            Operator.LessThanOrEqual => l <= r,
            Operator.Contains => false,     // 數字不支援包含語意
            Operator.NotContains => false,
            _ => false
        };

        private static bool CompareDate(DateTime l, DateTime r, Operator op) => op switch
        {
            Operator.Equal => l == r,
            Operator.NotEqual => l != r,
            Operator.GreaterThan => l > r,
            Operator.GreaterThanOrEqual => l >= r,
            Operator.LessThan => l < r,
            Operator.LessThanOrEqual => l <= r,
            Operator.Contains => false,     // 日期不支援包含語意
            Operator.NotContains => false,
            _ => false
        };

        private static bool CompareBool(bool l, bool r, Operator op) => op switch
        {
            Operator.Equal => l == r,
            Operator.NotEqual => l != r,
            _ => false // 其餘不適用
        };

        private static bool TryNumber(string? s, out double n) =>
        double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out n)
        || double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out n);

        private static bool TryDate(string? s, out DateTime d)
        {
            var styles = DateTimeStyles.AssumeLocal | DateTimeStyles.AllowWhiteSpaces;
            return DateTime.TryParse(s, CultureInfo.InvariantCulture, styles, out d)
                || DateTime.TryParse(s, CultureInfo.CurrentCulture, styles, out d);
        }
    }
}
