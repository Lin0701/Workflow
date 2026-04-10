using System.ComponentModel;
using System.Reflection;

namespace WebConsole.Extends
{
    public static class DescriptionExtensions
    {
        /// <summary>
        /// 從「常數類別」（例如 StatusType）中，依傳入的值找出相同常數欄位並回傳其 Description。
        /// 若找不到 Description，回傳 value.ToString()。
        /// 用法：DescriptionExtensions.GetDescriptionText<StatusType>(item.Status)
        /// </summary>
        public static string GetDescriptionText<TConstants>(object? value)
            where TConstants : class
        {
            if (value is null) return string.Empty;

            var type = typeof(TConstants);

            // 只找 public static 欄位（含 const）
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            foreach (var field in fields)
            {
                var fieldValue = field.GetValue(null);

                if (ValuesEqual(fieldValue, value))
                {
                    var attr = field.GetCustomAttribute<DescriptionAttribute>(inherit: false);
                    return attr?.Description ?? value.ToString()!;
                }
            }

            // 沒找到對應欄位或無 Description
            return value.ToString()!;
        }

        /// <summary>
        /// 寬鬆比較：支援數值類型彼此比較（例如 int 與 long/short/byte），其餘用 Equals。
        /// </summary>
        private static bool ValuesEqual(object? a, object? b)
        {
            if (a is null || b is null) return a is null && b is null;

            // 若兩者型別相同，直接 Equals
            if (a.GetType() == b.GetType()) return Equals(a, b);

            // 嘗試以整數/小數作寬鬆比較
            if (IsNumericType(a) && IsNumericType(b))
            {
                // 優先用 decimal 比較避免溢位（可保留更多精度）
                try
                {
                    var da = Convert.ToDecimal(a);
                    var db = Convert.ToDecimal(b);
                    return da == db;
                }
                catch
                {
                    // 若轉換失敗，再退回 ToString 比對
                }
            }

            // 最後退回字串比對（保底）
            return string.Equals(a.ToString(), b.ToString(), StringComparison.Ordinal);
        }

        private static bool IsNumericType(object o)
        {
            switch (Type.GetTypeCode(o.GetType()))
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return true;
                default:
                    return false;
            }
        }
    }
}
