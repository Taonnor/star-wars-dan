// <copyright file="PersonKeyFigures.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Api;

namespace TProg.StarWarsDan.KeyFigures;

/// <summary>
/// Calculates the key figures of a collection of persons.
/// </summary>
/// <remarks>Every method requires at least one person.</remarks>
public static class PersonKeyFigures
{
    /// <summary>
    /// Calculates the average height of the persons.
    /// </summary>
    /// <param name="persons">The persons; at least one.</param>
    /// <returns>The average height in centimeters.</returns>
    public static double AverageHeight(IReadOnlyCollection<Person> persons) => persons.Average(p => p.Height);

    /// <summary>
    /// Calculates the average birth year of the persons whose birth year is known.
    /// </summary>
    /// <param name="persons">The persons; at least one.</param>
    /// <returns>The average in years before the Battle of Yavin (BBY), or <c>null</c> if no birth year is known.</returns>
    public static double? AverageBirthYearBeforeYavin(IReadOnlyCollection<Person> persons)
        => persons.Average(p => p.BirthYearBeforeYavin);

    /// <summary>
    /// Calculates the ratio of female to male persons as a reduced fraction.
    /// </summary>
    /// <param name="persons">The persons; at least one of them female or male.</param>
    /// <returns>The reduced numbers of female and male persons.</returns>
    public static (int Female, int Male) FemaleMaleRatio(IReadOnlyCollection<Person> persons)
    {
        int maleCount = persons.Count(p => p.Gender == Gender.Male);
        int femaleCount = persons.Count(p => p.Gender == Gender.Female);

        int gcd = GCD(maleCount, femaleCount);

        maleCount /= gcd;
        femaleCount /= gcd;

        return (femaleCount, maleCount);
    }

    /// <summary>
    /// Calculates the greatest common divisor of two numbers.
    /// </summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The greatest common divisor; the other number if one of them is 0.</returns>
    private static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }
}
