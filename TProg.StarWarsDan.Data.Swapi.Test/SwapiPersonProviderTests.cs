// <copyright file="SwapiPersonProviderTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.Net;

using NSubstitute;

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.Data.Swapi;
using TProg.StarWarsDan.Data.Swapi.Api;

namespace TProg.StarWarsDan.Data.Swapi.Test;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

/// <summary>
/// Tests for <see cref="SwapiPersonProvider"/>.
/// </summary>
[TestFixture]
public class SwapiPersonProviderTests
{
    /// <summary>
    /// The connection to the Star Wars API.
    /// </summary>
    private ISwapiClient? mockSwapiClient;

    /// <summary>
    /// Creates the test doubles.
    /// </summary>
    [SetUp]
    public void TestInitialize() => this.mockSwapiClient = Substitute.For<ISwapiClient>();

    /// <summary>
    /// Disposes the test doubles.
    /// </summary>
    [TearDown]
    public void TestTeardown() => this.mockSwapiClient?.Dispose();

    /// <summary>
    /// The answer of the API is turned into persons with all their values.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    public async Task TestGetAllPersons()
    {
        // Arrange
        JsonResponseMessage jsonResponse = new()
        {
            results =
            [
                new JsonResponsePerson
                {
                    name = "Luke Skywalker",
                    height = "172",
                    mass = "77",
                    birth_year = "19BBY",
                    gender = "male"
                }
            ]
        };

        _ = this.mockSwapiClient.GetAsync("people/")
            .Returns(_ => Task.FromResult(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonResponse))
            }));

        using SwapiPersonProvider testObject = this.CreateSwapiPersonProvider();

        // Act
        IEnumerable<Person> persons = await testObject.GetAllPersons();

        // Assert
        List<Person> personsList = [.. persons];
        Assert.That(personsList, Is.Not.Null);
        Assert.That(personsList.Count, Is.EqualTo(1));
        Assert.That(personsList[0].Name, Is.EqualTo("Luke Skywalker"));
        Assert.That(personsList[0].Height, Is.EqualTo(172d));
        Assert.That(personsList[0].Mass, Is.EqualTo(77d));
        Assert.That(personsList[0].BirthYear, Is.EqualTo("19BBY"));
        Assert.That(personsList[0].Gender, Is.EqualTo(Gender.Male));
    }

    /// <summary>
    /// Height and mass are read as the API writes them, with German regional settings.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    [SetCulture("de-DE")]
    [Category("LIS-16")]
    public async Task TestGetAllPersonsReadsNumbersWithGermanSettings() => await this.CheckHeightAndMassAsync("172.5", "1,358", 172.5, 1358);

    /// <summary>
    /// Height and mass are read as the API writes them, with English regional settings.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    [SetCulture("en-US")]
    [Category("LIS-16")]
    public async Task TestGetAllPersonsReadsNumbersWithEnglishSettings() => await this.CheckHeightAndMassAsync("172.5", "1,358", 172.5, 1358);

    /// <summary>
    /// A height or mass that is missing or no finite number counts as 0. With German settings, because the symbol for
    /// infinity differs from the text there.
    /// </summary>
    /// <param name="text">The text the API delivers.</param>
    /// <returns>A task that completes when the test is done.</returns>
    [TestCase("unknown")]
    [TestCase("NaN")]
    [TestCase("Infinity")]
    [TestCase(null)]
    [SetCulture("de-DE")]
    public async Task TestGetAllPersonsReadsNoNumberAsZero(string? text) => await this.CheckHeightAndMassAsync(text, text, 0, 0);

    /// <summary>
    /// Creating the provider loads nothing yet.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    public async Task TestConstructorDoesNotLoad()
    {
        // Arrange
        // Nothing to prepare beyond the test doubles

        // Act
        using SwapiPersonProvider testObject = this.CreateSwapiPersonProvider();

        // Assert
        await this.mockSwapiClient.DidNotReceive().GetAsync(Arg.Any<string>());
        Assert.That(testObject.Persons, Is.Empty);
    }

    /// <summary>
    /// Loading sets the persons and reports the change once.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    public async Task TestLoadAsync()
    {
        // Arrange
        JsonResponseMessage jsonResponse = new()
        {
            results =
            [
                new JsonResponsePerson { name = "Leia Organa", height = "150", mass = "49", birth_year = "19BBY", gender = "female" }
            ]
        };

        _ = this.mockSwapiClient.GetAsync("people/")
            .Returns(_ => Task.FromResult(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonResponse))
            }));

        using SwapiPersonProvider testObject = this.CreateSwapiPersonProvider();
        int changedCount = 0;
        testObject.PersonsChanged += () => changedCount++;

        // Act
        await testObject.LoadAsync();

        // Assert
        Assert.That(changedCount, Is.EqualTo(1));
        Assert.That(testObject.Persons.Select(p => p.Name), Is.EqualTo(new[] { "Leia Organa" }));
    }

    /// <summary>
    /// Lets the API deliver one person and checks the height and mass the provider makes of it.
    /// </summary>
    /// <param name="height">The height as the API writes it.</param>
    /// <param name="mass">The mass as the API writes it.</param>
    /// <param name="expectedHeight">The expected height.</param>
    /// <param name="expectedMass">The expected mass.</param>
    /// <returns>A task that completes when the check is done.</returns>
    private async Task CheckHeightAndMassAsync(string? height, string? mass, double expectedHeight, double expectedMass)
    {
        // Arrange
        JsonResponseMessage jsonResponse = new()
        {
            results = [new JsonResponsePerson { name = "Luke Skywalker", height = height, mass = mass }]
        };

        _ = this.mockSwapiClient.GetAsync("people/")
            .Returns(_ => Task.FromResult(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonResponse))
            }));

        using SwapiPersonProvider testObject = this.CreateSwapiPersonProvider();

        // Act
        List<Person> persons = [.. await testObject.GetAllPersons()];

        // Assert
        Assert.That(persons, Has.Count.EqualTo(1));
        Assert.That(persons[0].Height, Is.EqualTo(expectedHeight));
        Assert.That(persons[0].Mass, Is.EqualTo(expectedMass));
    }

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="SwapiPersonProvider"/>.</returns>
    private SwapiPersonProvider CreateSwapiPersonProvider() => new(this.mockSwapiClient!);
}

#pragma warning restore CS8602 // Dereference of a possibly null reference.
