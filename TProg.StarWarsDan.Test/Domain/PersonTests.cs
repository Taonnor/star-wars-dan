// <copyright file="PersonTests.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Domain;

namespace TProg.StarWarsDan.Test.Domain;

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
    /// <returns>The number that was read, or <c>null</c>.</returns>
    [TestCase("19BBY", ExpectedResult = 19)]
    [TestCase("19 BBY", ExpectedResult = 19)]
    [TestCase("19", ExpectedResult = 19)]
    [TestCase("41.9BBY", ExpectedResult = 41.9)]
    [TestCase("41,9BBY", ExpectedResult = 41.9)]
    [TestCase("1.234,5BBY", ExpectedResult = null)]
    [TestCase("-19BBY", ExpectedResult = null)]
    [TestCase("19 ABY", ExpectedResult = null)]
    [TestCase("NaN", ExpectedResult = null)]
    [TestCase("Infinity", ExpectedResult = null)]
    [TestCase("unknown", ExpectedResult = null)]
    [TestCase("", ExpectedResult = null)]
    public double? BirthYearBeforeYavin_Text_ReadsNumberOrNull(string birthYear)
    {
        // Arrange
        Person testObject = new() { Name = "Luke", BirthYear = birthYear };

        // Act
        double? result = testObject.BirthYearBeforeYavin;

        // Assert: against ExpectedResult
        return result;
    }
}
