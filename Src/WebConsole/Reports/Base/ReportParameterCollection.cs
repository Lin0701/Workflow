using GrapeCity.ActiveReports.Blazor.Viewer;
using static GrapeCity.Enterprise.Data.DataEngine.DataProcessing.DataProcessor;

namespace WebConsole.Reports
{
    public class ReportParameterCollection
    {
        private Dictionary<string, string> _paramters = new Dictionary<string, string>();

        public ReportParameterCollection() 
        { 
        }

        public ReportParameterCollection(GrapeCity.ActiveReports.SectionReportModel.ParameterCollection collection)
        {            
            foreach (GrapeCity.ActiveReports.SectionReportModel.Parameter parameter in collection)
            {
                this._paramters.Add(parameter.Key, parameter.Value);
            }
        }

        public Parameter[] ToViewerParameters()
        {
            var paramters = new List<Parameter>();

            foreach (var item in this._paramters)
            {
                var parameter = new Parameter()
                {
                    Name = item.Key,
                    Values = new string[] { Serialize(item.Value) }
                };

                paramters.Add(parameter);
            }

            return paramters.ToArray();
        }

        public void Add(string name, object? value)
        {
            var serialized = Serialize(value);
            this._paramters.Add(name, serialized);
        }

        public T GetValue<T>(string name)
        {
            var value = this._paramters[name];
            return Deserialize<T>(value);
        }

        private string Serialize(object? value)
        {
            string result = @"\null\";

            if (value != null)
            {
                switch (value)
                {
                    case short _:
                    case int _:
                    case long _:
                    case float _:
                    case double _:
                    case decimal _:
                    case bool _:
                    case byte _:
                    case string _:
                        result = value.ToString()!;
                        break;                    
                    case DateTime dateTime:
                        result = dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffffff");
                        break;
                    default:
                        throw new NotSupportedException("value type not supported");
                }
            }

            return string.IsNullOrEmpty(result) ? " " : result;
        }

        private T Deserialize<T>(string value)
        {            
            var result = default(T);            

            if (value != @"\null\")
            {
                var type = typeof(T);

                if (
                    type == typeof(short) ||
                    type == typeof(short?) ||
                    type == typeof(int) ||
                    type == typeof(int?) ||
                    type == typeof(long) ||
                    type == typeof(long?) ||
                    type == typeof(float) ||
                    type == typeof(float?) ||
                    type == typeof(double) ||
                    type == typeof(double?) ||
                    type == typeof(decimal) ||
                    type == typeof(decimal?) ||
                    type == typeof(bool) ||
                    type == typeof(bool?) ||
                    type == typeof(byte) ||
                    type == typeof(byte?) ||
                    type == typeof(DateTime) ||
                    type == typeof(DateTime?) ||
                    type == typeof(string)
                    )
                {
                    value = value.Trim();
                    var t = Nullable.GetUnderlyingType(type) ?? type;
                    result = (T)Convert.ChangeType(value, t);
                }
                else
                {
                    throw new NotSupportedException("value type not supported");
                }
            }

            return result!;
        }
    }
}
