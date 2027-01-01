// <copyright file="SwapiPersonProviderTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.Net;

using NSubstitute;

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.Data.Swapi;
using TProg.StarWarsDan.Data.Swapi.Api;

namespace TProg.StarWarsDan.Data.Swapi.Test;

#pragma warning disable CS8602 // Dereferenzierung eines möglichen Nullverweises.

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
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="SwapiPersonProvider"/>.</returns>
    private SwapiPersonProvider CreateSwapiPersonProvider() => new(this.mockSwapiClient!);
}

#pragma warning restore CS8602 // Dereferenzierung eines möglichen Nullverweises.
