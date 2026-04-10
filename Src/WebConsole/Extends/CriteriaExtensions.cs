namespace GraphQL.EntityFramework.Client
{
    public static class CriteriaExtensions
    {
        public static void AddOrderByExpression<T>(this ICriteria<T> criteria, string expression, bool ascending = true)
             where T : class
        {
            foreach(var e in expression.Split(","))
            {
                criteria.AddOrderBy(e, ascending);
            }
        }
    }
}
