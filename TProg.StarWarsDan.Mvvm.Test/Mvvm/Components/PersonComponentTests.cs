// <copyright file="PersonComponentTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.Components;

namespace TProg.StarWarsDan.Mvvm.Test.Mvvm.Components;

/// <summary>
/// Tests for <see cref="PersonComponent"/>.
/// </summary>
[TestFixture]
public class PersonComponentTests
{
    /// <summary>
    /// Name and person come from the given person.
    /// </summary>
    [Test]
    public void TestNameAndPersonComeFromThePerson()
    {
        // Arrange
        Person person = new() { Name = "Leia Organa", BirthYear = "19BBY" };

        // Act
        using PersonComponent testObject = new(person);

        // Assert
        Assert.That(testObject.Name, Is.EqualTo("Leia Organa"));
        Assert.That(testObject.Person, Is.SameAs(person));
    }
}
