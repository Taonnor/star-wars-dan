// <copyright file="IPersonComponent.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

namespace TProg.StarWarsDan.Api;

/// <summary>
/// Represents an entry of the list of persons.
/// </summary>
internal interface IPersonComponent
{
    /// <summary>
    /// Gets the name of the person, shown by the view.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the person behind the entry, used by the ViewModel.
    /// </summary>
    Person Person { get; }
}
