using System.Linq.Expressions;

namespace LightAppFire.Core.Specifications;

/// <summary>
/// Composable query criteria for repositories.
/// </summary>
/// <typeparam name="T">Entity type.</typeparam>
public interface ISpecification<T>
{
    /// <summary>Primary filter expression.</summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>Ascending sort key.</summary>
    Expression<Func<T, object>>? OrderBy { get; }

    /// <summary>Descending sort key.</summary>
    Expression<Func<T, object>>? OrderByDescending { get; }

    /// <summary>Number of rows to skip.</summary>
    int? Skip { get; }

    /// <summary>Maximum number of rows to take.</summary>
    int? Take { get; }
}
