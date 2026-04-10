using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workflow.Application.Helpers
{
    public enum Operator
    {
        Equal,                  // 等於
        NotEqual,               // 不等於
        GreaterThan,            // 大於
        LessThan,               // 小於
        GreaterThanOrEqual,     // 大於等於
        LessThanOrEqual,        // 小於等於
        Contains,               // 包含
        NotContains             // 不包含
    }

    public static class OperatorHelper
    {
        public static bool TryParse(string? text, out Operator op)
        {
            switch ((text ?? string.Empty).Trim())
            {
                case "等於": op = Operator.Equal; return true;
                case "不等於": op = Operator.NotEqual; return true;
                case "大於": op = Operator.GreaterThan; return true;
                case "小於": op = Operator.LessThan; return true;
                case "大於等於": op = Operator.GreaterThanOrEqual; return true;
                case "小於等於": op = Operator.LessThanOrEqual; return true;
                case "包含": op = Operator.Contains; return true;
                case "不包含": op = Operator.NotContains; return true;

                // 若你也會用英文內碼（可選）
                case "==": op = Operator.Equal; return true;
                case "!=": op = Operator.NotEqual; return true;
                case ">": op = Operator.GreaterThan; return true;
                case "<": op = Operator.LessThan; return true;
                case ">=": op = Operator.GreaterThanOrEqual; return true;
                case "<=": op = Operator.LessThanOrEqual; return true;
                default:
                    op = default;
                    return false;
            }
        }
    }
}
