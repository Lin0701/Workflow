using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace WebConsole.Infrastructure.Codes
{
    [Flags]
    public enum ActionType
    {
        [Display(Name = "核准", Description = "核准至下一關")]
        [Icon("fas fa-arrow-circle-right", Color = "success")]
        Submit = 1,
        [Display(Name = "退回", Description = "退回上一關或承辦人")]
        [Icon("fas fa-level-down-alt fa-rotate-90", Color = "warning")]
        Return = 2,
        [Display(Name = "駁回", Description = "拒絕申請，結束流程")]
        [Icon("fas fa-times-circle", Color = "danger")]
        Reject = 4
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
    public sealed class IconAttribute : Attribute
    {
        /// <summary>圖示名稱（例如 "mdi-send"、"fa-solid fa-save"）</summary>
        public string Name { get; }

        /// <summary>圖示顏色（可放 "#FF0000"、"red"、"var(--my-color)"、"rgba(...)" 等），可省略</summary>
        public string? Color { get; set; }

        public IconAttribute(string name) => Name = name;
    }

    public static class ActionTypeExtensions
    {
        private static MemberInfo GetMember(this ActionType value)
        => value.GetType().GetMember(value.ToString()).First();

        public static DisplayAttribute? GetDisplay(this ActionType value)
            => value.GetMember().GetCustomAttribute<DisplayAttribute>(inherit: true);

        public static string GetTitle(this ActionType value)
            => value.GetDisplay()?.Name ?? value.ToString();

        public static string? GetDescription(this ActionType value)
            => value.GetDisplay()?.Description;

        public static (string? Icon, string? Color) GetIconInfo(this ActionType value)
        {
            var attr = value.GetMember().GetCustomAttribute<IconAttribute>(inherit: true);
            return (attr?.Name, attr?.Color);
        }

        public static IEnumerable<(int Value, string Title, string? Description, string? Icon, string? Color)> GetDatas(int number)
         => Enum.GetValues(typeof(ActionType))
                .Cast<ActionType>()
                .Where(x => ((int)x & number) != 0)
                .Select(v =>
                {
                    var (icon, color) = v.GetIconInfo();
                    return ((int)v, v.GetTitle(), v.GetDescription(), icon, color);
                });

        public static IEnumerable<(ActionType Value, string Title, string? Description, string? Icon, string? Color)> ListAll()
            => Enum.GetValues(typeof(ActionType))
                   .Cast<ActionType>()
                   .Select(v =>
                   {
                       var (icon, color) = v.GetIconInfo();
                       return (v, v.GetTitle(), v.GetDescription(), icon, color);
                   });
    }
}
