// <copyright file="SwapiPersonProvider.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;
using System.Globalization;
using System.Text.Json;

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.Data.Swapi.Api;

namespace TProg.StarWarsDan.Data.Swapi;

/// <summary>
/// Provides a provider for accessing Star Wars API person data.
/// </summary>
/// <seealso cref="IPersonProvider" />
[Export(typeof(IPersonProvider))]
internal sealed class SwapiPersonProvider : IPersonProvider
{
    /// <summary>
    /// The connection to the Star Wars API.
    /// </summary>
    private readonly ISwapiClient swApiConnection;

    /// <summary>
    /// The persons that were loaded last.
    /// </summary>
    private IEnumerable<Person> persons = [];

    /// <summary>
    /// The disposed flag.
    /// </summary>
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwapiPersonProvider"/> class.
    /// </summary>
    [ImportingConstructor]
    public SwapiPersonProvider() : this(new SwapiClient())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwapiPersonProvider"/> class with a specified <see cref="ISwapiClient"/>.
    /// This constructor is intended for use in unit tests. Nothing is loaded yet; see <see cref="LoadAsync"/>.
    /// </summary>
    /// <param name="swapiClient">The <see cref="ISwapiClient"/> to use for API calls.</param>
    internal SwapiPersonProvider(ISwapiClient swapiClient) => this.swApiConnection = swapiClient;

    /// <inheritdoc cref="IPersonProvider.PersonsChanged"/>
    public event Action? PersonsChanged;

    /// <inheritdoc cref="IPersonProvider.Persons"/>
    public IEnumerable<Person> Persons
    {
        get => this.persons;
        private set
        {
            if (this.persons != value)
            {
                this.persons = value;
                this.PersonsChanged?.Invoke();
            }
        }
    }

    /// <summary>
    /// Finalizes an instance of the <see cref="SwapiPersonProvider"/> class.
    /// </summary>
    ~SwapiPersonProvider()
    {
        this.Dispose(false);
    }

    /// <inheritdoc cref="IDisposable.Dispose"/>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in the "Dispose(bool disposing)" method.
        this.Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc cref="IPersonProvider.LoadAsync"/>
    public async Task LoadAsync() => this.Persons = await this.GetAllPersons();

    /// <summary>
    /// Requests the persons from the Star Wars API.
    /// </summary>
    /// <returns>The persons of the first page.</returns>
    internal async Task<IEnumerable<Person>> GetAllPersons()
    {
        using HttpResponseMessage response = await this.swApiConnection.GetAsync("people/");
        _ = response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        JsonResponseMessage? deserializedList = JsonSerializer.Deserialize<JsonResponseMessage>(json);

        return this.ConvertIntoPersonList(deserializedList);
    }

    /// <summary>
    /// Reads a number as the Star Wars API writes it, regardless of the current culture: a point separates the decimals, a
    /// comma the thousands.
    /// </summary>
    /// <param name="text">The text of the API.</param>
    /// <returns>The number; 0 if the text is missing or no finite number.</returns>
    private static double ReadNumber(string? text)
    {
        NumberStyles styles = NumberStyles.Float | NumberStyles.AllowThousands;

        // "NaN" and "Infinity" parse successfully but are no height and no mass
        return double.TryParse(text, styles, CultureInfo.InvariantCulture, out double number) && double.IsFinite(number)
            ? number
            : 0;
    }

    /// <summary>
    /// Converts the answer of the Star Wars API into persons.
    /// </summary>
    /// <param name="responseMessage">The answer, or <c>null</c> if there is none.</param>
    /// <returns>The persons; empty if the answer holds none.</returns>
    private IEnumerable<Person> ConvertIntoPersonList(JsonResponseMessage? responseMessage)
    {
        if (responseMessage is null || responseMessage.results is null)
        {
            yield break;
        }

        foreach (JsonResponsePerson person in responseMessage.results)
        {
            _ = Enum.TryParse(person.gender, true, out Gender gender);

            yield return new Person
            {
                Name = person.name ?? string.Empty,
                Height = ReadNumber(person.height),
                Mass = ReadNumber(person.mass),
                BirthYear = person.birth_year ?? string.Empty,
                Gender = gender,
            };
        }
    }

    /// <summary>
    /// Releases the connection to the Star Wars API.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release managed resources as well; <c>false</c> when the finalizer calls.</param>
    private void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.swApiConnection.Dispose();
            }

            this.disposed = true;
        }
    }
}
