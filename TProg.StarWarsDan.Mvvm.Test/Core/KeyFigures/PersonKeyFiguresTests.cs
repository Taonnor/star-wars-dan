// <copyright file="PersonKeyFiguresTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.KeyFigures;

namespace TProg.StarWarsDan.Mvvm.Test.Core.KeyFigures;

/// <summary>
/// Tests for <see cref="PersonKeyFigures"/>.
/// </summary>
[TestFixture]
public class PersonKeyFiguresTests
{
    /// <summary>
    /// The average height is the mean of all heights.
    /// </summary>
    [Test]
    public void TestAverageHeight()
    {
        // Arrange
        List<Person> persons = [CreatePerson(height: 172), CreatePerson(height: 150)];

        // Act
        double result = PersonKeyFigures.AverageHeight(persons);

        // Assert
        Assert.That(result, Is.EqualTo(161));
    }

    /// <summary>
    /// An unknown birth year does not count into the average.
    /// </summary>
    [Test]
    public void TestAverageBirthYearBeforeYavinWithUnknownYear()
    {
        // Arrange
        List<Person> persons = [CreatePerson(birthYear: "19BBY"), CreatePerson(birthYear: "23BBY"), CreatePerson(birthYear: "unknown")];

        // Act
        double? result = PersonKeyFigures.AverageBirthYearBeforeYavin(persons);

        // Assert
        Assert.That(result, Is.EqualTo(21));
    }

    /// <summary>
    /// Without any known birth year there is no average.
    /// </summary>
    [Test]
    public void TestAverageBirthYearBeforeYavinWithOnlyUnknownYears()
    {
        // Arrange
        List<Person> persons = [CreatePerson(birthYear: "unknown"), CreatePerson(birthYear: "unknown")];

        // Act
        double? result = PersonKeyFigures.AverageBirthYearBeforeYavin(persons);

        // Assert
        Assert.That(result, Is.Null);
    }

    /// <summary>
    /// The ratio is reduced, female first.
    /// </summary>
    /// <param name="femaleCount">The number of female persons.</param>
    /// <param name="maleCount">The number of male persons.</param>
    /// <param name="expectedFemale">The reduced number of female persons.</param>
    /// <param name="expectedMale">The reduced number of male persons.</param>
    [TestCase(2, 4, 1, 2)]
    [TestCase(0, 3, 0, 1)]
    [TestCase(3, 0, 1, 0)]
    public void TestFemaleMaleRatio(int femaleCount, int maleCount, int expectedFemale, int expectedMale)
    {
        // Arrange
        List<Person> persons =
        [
            .. Enumerable.Range(0, femaleCount).Select(_ => CreatePerson(gender: Gender.Female)),
            .. Enumerable.Range(0, maleCount).Select(_ => CreatePerson(gender: Gender.Male))
        ];

        // Act
        (int Female, int Male) result = PersonKeyFigures.FemaleMaleRatio(persons);

        // Assert
        Assert.That(result, Is.EqualTo((expectedFemale, expectedMale)));
    }

    /// <summary>
    /// Creates a person with the values a test needs.
    /// </summary>
    /// <param name="height">The height in centimeters.</param>
    /// <param name="birthYear">The birth year as text.</param>
    /// <param name="gender">The gender.</param>
    /// <returns>A new <see cref="Person"/>.</returns>
    private static Person CreatePerson(double height = 0, string birthYear = "", Gender gender = default)
        => new() { Name = "Luke", Height = height, BirthYear = birthYear, Gender = gender };
}
