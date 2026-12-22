using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Ecommerce.Infrastructure.Persistence.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyGlobalFilters<TInterface>(
        this ModelBuilder modelBuilder,
        Expression<Func<TInterface, bool>> expression)
    {
        var entities = modelBuilder.GetEntitiesFromBaseType<TInterface>();
        foreach (var entity in entities)
        {
            var newParam = Expression.Parameter(entity);
            var newBody = ReplacingExpressionVisitor.Replace(expression.Parameters.Single(), newParam, expression.Body);
            modelBuilder.Entity(entity).HasQueryFilter(Expression.Lambda(newBody, newParam));
        }
    }

    public static void ApplyGlobalDefaultSqlValue<TInterface, TProperty>(
        this ModelBuilder modelBuilder,
        Expression<Func<TInterface, TProperty>> expression,
        string sql)
    {
        var entities = modelBuilder.GetEntitiesFromBaseType<TInterface>();
        foreach (var entity in entities)
        {
            modelBuilder.Entity(entity)
                .Property(((MemberExpression)expression.Body).Member.Name)
                .HasDefaultValueSql(sql);
        }
    }

    private static IEnumerable<Type> GetEntitiesFromBaseType<TBase>(this ModelBuilder modelBuilder) =>
        modelBuilder.Model
            .GetEntityTypes()
            .Where(t => t.BaseType == null)
            .Select(t => t.ClrType)
            .Where(t => typeof(TBase).IsAssignableFrom(t));
}
