//using System.Linq.Expressions;
//using System.Reflection;

//namespace System.Linq
//{
//    public static class LinqExtensions
//    {
//        public static IEnumerable<T> OrderByExpesstion<T>(this IEnumerable<T> query, string sorts)
//        {
//            foreach(var sort in sorts.Split(","))
//            {
//                query = query.OrderBy(sort, true);
//            }

//            return query;
//        }        

//        public static IEnumerable<T> OrderBy<T>(this IEnumerable<T> query, string name, bool ascending)
//        {
//            //var propInfo = GetPropertyInfo(typeof(T), name);
//            var propInfo = GetPropertyInfo(typeof(T), name);
//            var expr = GetOrderExpression(typeof(T), propInfo);

//            var methodName = ascending ? "OrderBy" : "OrderByDescending";

//            var method = typeof(Enumerable).GetMethods().First(m => m.Name == methodName && m.GetParameters().Length == 2);
//            var genericMethod = method.MakeGenericMethod(typeof(T), propInfo.PropertyType);
//            return (IEnumerable<T>)genericMethod.Invoke(null, new object[] { query, expr.Compile() })!;
//        }

//        private static PropertyInfo GetPropertyInfo(Type objType, string name)
//        {
//            var properties = objType.GetProperties();
//            var matchedProperty = properties.FirstOrDefault(p => p.Name == name);
//            if (matchedProperty == null)
//                throw new ArgumentException("name");

//            return matchedProperty;
//        }

//        private static LambdaExpression GetOrderExpression(Type objType, PropertyInfo pi)
//        {
//            var paramExpr = Expression.Parameter(objType);
//            var propAccess = Expression.PropertyOrField(paramExpr, pi.Name);
//            var expr = Expression.Lambda(propAccess, paramExpr);
//            return expr;
//        }
//    }
//}
