using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace LP.Storefront.Core
{
    public static class MyLinqExtensions
    {
        public static IEnumerable<T> CustomTake<T>(this IEnumerable<T> source, int count, Expression<Func<T, int>> expression)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (expression == null) throw new ArgumentNullException(nameof(expression));

            var lambda = expression as LambdaExpression;
            if (lambda == null) throw new ArgumentException("The expression must be a lambda expression.", nameof(expression));

            var memberExpression = lambda.Body as MemberExpression;
            if (memberExpression == null) throw new ArgumentException("The body of the lambda expression must be a member expression.", nameof(expression));

            var parameter = Expression.Parameter(typeof(T), "x");
            var nestedExpression = Expression.Lambda<Func<T, int>>(memberExpression, parameter);

            return (IEnumerable<T>)source.Select(nestedExpression.Compile()).Take(count);
        }
        //public static IQueryable<T> TakeByExpression<T, TKey>(this IEnumerable<T> source, Expression<Func<T, TKey>> keySelector, int count)
        //{
        //    // Create an ordering expression based on the keySelector
        //    var orderByExpression = Expression.Lambda<Func<T, TKey>>(keySelector.Body, keySelector.Parameters);

        //    // Create an ordering method call (OrderBy) based on the orderByExpression
        //    var orderByMethod = typeof(Queryable).GetMethods()
        //        .Single(method => method.Name == "OrderBy" && method.GetParameters().Length == 2)
        //        .MakeGenericMethod(typeof(T), typeof(TKey));

        //    // Apply the ordering using the orderByMethod
        //    var orderedQuery = (IOrderedQueryable<T>)orderByMethod.Invoke(null, new object[] { source, orderByExpression });

        //    // Take the desired number of elements from the ordered query
        //    return orderedQuery.Take(count);
        //}
        //   public static IEnumerable<T> TakeByConditionalExpression<T>(
        // this IEnumerable<T> source,
        //int channelId,
        // int countForApp, int countForWeb)
        //   {
        //       int count = channelId == 1 ? countForApp : countForWeb;
        //       return source
        //           .Take(count);
        //   }
        //public static IEnumerable<T> TakeByExpression<T, TValue>(this IEnumerable<T> source, Func<T, TValue> selector, int count)
        //{
        //    return source.OrderBy(selector).Take(count);
        //}
        //public static IEnumerable<T> Take<T>(this IEnumerable<T> source, Expression<Func<T, bool>> expression)
        //{
        //    // Extract property name and number from the expression
        //    var memberExpression = expression.Body as MemberExpression;
        //    if (memberExpression == null)
        //    {
        //        throw new ArgumentException("Invalid expression. Please provide an expression in the format 'main.syb.number'.");
        //    }

        //    var propertyName = memberExpression.Member.Name;
        //    var number = int.Parse(memberExpression.Expression.ToString());

        //    // Apply the 'Take' functionality based on the property name and number
        //    switch (propertyName.ToLower())
        //    {
        //        case "syb":
        //            return source.Take(number);
        //        // Add more cases for other properties if needed
        //        default:
        //            throw new ArgumentException("Invalid property name. Supported properties: 'syb'.");
        //    }
        //}
    }
}