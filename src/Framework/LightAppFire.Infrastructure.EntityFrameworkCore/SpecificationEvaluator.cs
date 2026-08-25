using LightAppFire.Abstractions;
using LightAppFire.Core.Specifications;
using Microsoft.EntityFrameworkCore;

namespace LightAppFire.Infrastructure.EntityFrameworkCore;

/// <summary>
/// Applies specifications to EF Core queries.
/// </summary>
public static class SpecificationEvaluator
{
    /// <summary>Builds a query from a specification.</summary>
    public static IQueryable<T> Apply<T>(IQueryable<T> query, ISpecification<T> specification)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(specification);

        if (specification.Criteria is not null)
            query = query.Where(specification.Criteria);

        if (specification.OrderBy is not null)
            query = query.OrderBy(specification.OrderBy);
        else if (specification.OrderByDescending is not null)
            query = query.OrderByDescending(specification.OrderByDescending);

        if (specification.Skip is not null)
            query = query.Skip(specification.Skip.Value);

        if (specification.Take is not null)
            query = query.Take(specification.Take.Value);

        return query;
    }
}
