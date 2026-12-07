// <copyright file="IPersonProvider.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Domain;

namespace TProg.StarWarsDan.Data.Api;

/// <summary>
/// Provides an interface for accessing and managing Person objects.
/// </summary>
public interface IPersonProvider : IDisposable
{
    /// <summary>
    /// Gets the collection of Person objects.
    /// </summary>
    IEnumerable<Person> Persons { get; }

    /// <summary>
    /// Occurs when the collection of Person objects changes.
    /// </summary>
    event Action PersonsChanged;

    /// <summary>
    /// Loads the Person objects and raises <see cref="PersonsChanged"/> when they differ from the current ones.
    /// </summary>
    /// <returns>A task that completes when the Person objects are loaded.</returns>
    Task LoadAsync();
}
