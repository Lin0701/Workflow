using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System.Data;
using System.Linq.Dynamic.Core;
using System.Reflection;

namespace System.Collections.Generic
{
    public static class DictionaryListExtensions
    {
        public static HSSFWorkbook ToWorkbook(this ICollection<IDictionary<string, object>> list)
        {
            var workbook = new HSSFWorkbook();

            var sheet = workbook.CreateSheet("Sheet1");

            if (list.Count > 0)
            {
                // 寫入標題行
                IRow headerRow = sheet.CreateRow(0);
                int cellIndex = 0;
                foreach (var key in list.First().Keys)
                {
                    headerRow.CreateCell(cellIndex).SetCellValue(key);
                    cellIndex++;
                }

                // 寫入資料行
                int rowIndex = 1;
                foreach (var item in list)
                {
                    IRow dataRow = sheet.CreateRow(rowIndex);
                    cellIndex = 0;
                    foreach (var key in item.Keys)
                    {
                        dataRow.CreateCell(cellIndex).SetCellValue(item[key].ToString());
                        cellIndex++;
                    }
                    rowIndex++;
                }
            }

            return workbook;
        }

        public static Stream ToWorkbookStream(this ICollection<IDictionary<string, object>> list)
        {
            var workbook = list.ToWorkbook();
            return workbook.ToStream();
        }

        public static List<object> ToAnonymousObjList(this ICollection<IDictionary<string, object>> list)
        {
            var results = new List<object>();

            if (list.Count > 0)
            {
                foreach (var dict in list)
                {
                    var types = new Type[dict.Count];
                    for (int i = 0; i < types.Length; i++)
                    {
                        types[i] = typeof(object);
                    }

                    var properties = new List<DynamicProperty>();
                    foreach (var key in dict.Keys)
                    {
                        properties.Add(new DynamicProperty(key, typeof(object)));
                    }
                    var type = DynamicClassFactory.CreateType(properties);

                    var values = Array.ConvertAll(dict.ToArray(), x => x.Value);
                    object obj = type.GetConstructor(types)!.Invoke(values);

                    results.Add(obj);
                }
            }

            return results;
        }

        public static List<T> ToAnonymousObjList<T>(this ICollection<IDictionary<string, object>> list, T sample)
            where T : class
        {
            var results = new List<T>();
            var type = typeof(T);
            var properties = type.GetProperties();
            foreach (var dict in list)
            {
                var objValuesIndex = 0;
                var objValues = new object[properties.Length];
                foreach (var property in properties)
                {
                    objValues[objValuesIndex++] = dict[property.Name];
                }

                results.Add((T)Activator.CreateInstance(type, objValues)!);
            }
            return results;
        }

        public static DataTable ToDataTable(this ICollection<IDictionary<string, object>> list)
        {
            var table = new DataTable();

            //excuse the meaningless variable names
            var c = list.FirstOrDefault(x => x.Values.OfType<IEnumerable<IDictionary<string, object>>>().Any());
            var p = c ?? list.FirstOrDefault();
            if (p == null)
                return table;

            var headers = p
                .Where(x => x.Value is string)
                .Select(x => x.Key)
                .Concat(c == null ?
                    Enumerable.Empty<string>() : c.Values.OfType<IEnumerable<IDictionary<string, object>>>().First().SelectMany(x => x.Keys)
                )
                .Select(x => new DataColumn(x))
                .ToArray();

            table.Columns.AddRange(headers);
            foreach (var parent in list)
            {
                var children = parent.Values
                    .OfType<IEnumerable<IDictionary<string, object>>>()
                    .ToArray();

                var length = children.Any() ? children.Length : 1;

                var parentEntries = parent
                    .Where(x => x.Value is string)
                    .Repeat(length)
                    .ToLookup(x => x.Key, x => x.Value);

                var childEntries = children
                    .SelectMany(x => x.First())
                    .ToLookup(x => x.Key, x => x.Value);

                var allEntries = parentEntries
                    .Concat(childEntries)
                    .ToDictionary(x => x.Key, x => x.ToArray());

                var addedRows = Enumerable.Range(0, length)
                    .Select(x => new
                    {
                        relativeIndex = x,
                        actualIndex = table.Rows.IndexOf(table.Rows.Add())
                    })
                    .ToArray();

                foreach (DataColumn col in table.Columns)
                {
                    object[]? columnRows;
                    if (!allEntries.TryGetValue(col.ColumnName, out columnRows))
                        continue;

                    foreach (var row in addedRows)
                        table.Rows[row.actualIndex][col] = columnRows[row.relativeIndex];
                }
            }

            return table;
        }

        private static IEnumerable<T> Repeat<T>(this IEnumerable<T> source, int times)
        {
            source = source.ToArray();
            return Enumerable.Range(0, times).SelectMany(_ => source);
        }
    }


}
