// <copyright file="PersonTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Api;

namespace TProg.StarWarsDan.Mvvm.Test.Core.Api;

/// <summary>
/// Tests for <see cref="Person"/>.
/// </summary>
[TestFixture]
public class PersonTests
{
    /// <summary>
    /// A number is read with or without the suffix, with a point or a comma; everything else is no birth year.
    /// </summary>
    /// <param name="birthYear">The birth year as text.</param>
    /// <param name="expected">The number that is read, or <c>null</c>.</param>
    [TestCase("19BBY", 19d)]
    [TestCase("19 BBY", 19d)]
    [TestCase("19", 19d)]
    [TestCase("41.9BBY", 41.9)]
    [TestCase("41,9BBY", 41.9)]
    [TestCase("1.234,5BBY", null)]
    [TestCase("-19BBY", null)]
    [TestCase("19 ABY", null)]
    [TestCase("NaN", null)]
    [TestCase("Infinity", null)]
    [TestCase("unknown", null)]
    [TestCase("", null)]
    public void TestBirthYearBeforeYavin(string birthYear, double? expected)
    {
        // Arrange
        Person testObject = CreatePerson(birthYear);

        // Act
        double? result = testObject.BirthYearBeforeYavin;

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <param name="birthYear">The birth year as text.</param>
    /// <returns>A new <see cref="Person"/>.</returns>
    private static Person CreatePerson(string birthYear) => new() { Name = "Luke", BirthYear = birthYear };
}
