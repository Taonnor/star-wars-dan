// <copyright file="Person.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using System.Globalization;

namespace TProg.StarWarsDan.Domain;

/// <summary>
/// Represents a person in the Star Wars universe.
/// </summary>
public class Person
{
    /// <summary>
    /// Gets the name of the person.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets or sets the height of the person in centimeters.
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Gets or sets the mass of the person in kilograms.
    /// </summary>
    public double Mass { get; set; }

    /// <summary>
    /// Gets or sets the birth year of the person.
    /// </summary>
    public required string BirthYear { get; set; }

    /// <summary>
    /// Gets the birth year in years before the Battle of Yavin (BBY), or <c>null</c> if <see cref="BirthYear"/> is no such number.
    /// </summary>
    /// <remarks>
    /// Point and comma both count as the decimal separator, regardless of the current culture: the data source
    /// writes a point, and the user types a comma.
    /// </remarks>
    public double? BirthYearBeforeYavin
    {
        get
        {
            string number = this.BirthYear.Replace("BBY", string.Empty).Replace(',', '.');
            NumberStyles styles = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint;

            // "NaN" and "Infinity" parse successfully but are no birth year
            return double.TryParse(number, styles, CultureInfo.InvariantCulture, out double years) && double.IsFinite(years)
                ? years
                : null;
        }
    }

    /// <summary>
    /// Gets or sets the gender of the person.
    /// </summary>
    public Gender Gender { get; set; }
}
