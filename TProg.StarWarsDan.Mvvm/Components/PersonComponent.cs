// <copyright file="PersonComponent.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.Framework.Mvvm.Api;
using TProg.StarWarsDan.Api;

namespace TProg.StarWarsDan.Components;

/// <summary>
/// Represents an entry of the list of persons.
/// </summary>
/// <seealso cref="ViewModelBase" />
/// <seealso cref="IPersonComponent" />
internal sealed class PersonComponent : ViewModelBase, IPersonComponent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PersonComponent"/> class.
    /// </summary>
    /// <param name="person">The person behind the entry.</param>
    public PersonComponent(Person person) => this.Person = person;

    /// <inheritdoc cref="IPersonComponent.Name"/>
    public string Name => this.Person.Name;

    /// <inheritdoc cref="IPersonComponent.Person"/>
    public Person Person { get; }
}
