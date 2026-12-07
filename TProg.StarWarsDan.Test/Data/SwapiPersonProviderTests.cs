// <copyright file="SwapiPersonProviderTests.cs" company="TProg">
//       2026 All rights reserved.
// </copyright>

using System.Net;

using Moq;

using TProg.StarWarsDan.Data.Swapi;
using TProg.StarWarsDan.Data.Swapi.Api;
using TProg.StarWarsDan.Domain;

namespace TProg.StarWarsDan.Test.Data;

[TestFixture]
public class SwapiPersonProviderTests
{
    [Test]
    public async Task GetAllPersons_ReturnsPersons()
    {
        // Arrange
        Mock<ISwapiClient> mockSwapiClient = new();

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

        _ = mockSwapiClient.Setup(client => client.GetAsync("people/"))
            .ReturnsAsync(() =>
            {
                return new()
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonResponse))
                };
            });

        SwapiPersonProvider swapiPersonProvider = new(mockSwapiClient.Object);

        // Act
        IEnumerable<Person> persons = await swapiPersonProvider.GetAllPersons();

        // Assert
        List<Person> personsList = [.. persons];
        Assert.That(personsList, Is.Not.Null);
        Assert.That(personsList.Count, Is.EqualTo(1));
        Assert.That(personsList[0].Name, Is.EqualTo("Luke Skywalker"));
        Assert.That(personsList[0].Height, Is.EqualTo(172d));
        Assert.That(personsList[0].Mass, Is.EqualTo(77d));
        Assert.That(personsList[0].BirthYear, Is.EqualTo("19BBY"));
        Assert.That(personsList[0].Gender, Is.EqualTo(Gender.Male));

        swapiPersonProvider.Dispose();
    }

    [Test]
    public void Constructor_DoesNotLoad()
    {
        // Arrange
        Mock<ISwapiClient> mockSwapiClient = new();

        // Act
        using SwapiPersonProvider swapiPersonProvider = new(mockSwapiClient.Object);

        // Assert
        mockSwapiClient.Verify(client => client.GetAsync(It.IsAny<string>()), Times.Never);
        Assert.That(swapiPersonProvider.Persons, Is.Empty);
    }

    [Test]
    public async Task LoadAsync_SetsPersonsAndRaisesPersonsChanged()
    {
        // Arrange
        Mock<ISwapiClient> mockSwapiClient = new();

        JsonResponseMessage jsonResponse = new()
        {
            results =
            [
                new JsonResponsePerson { name = "Leia Organa", height = "150", mass = "49", birth_year = "19BBY", gender = "female" }
            ]
        };

        _ = mockSwapiClient.Setup(client => client.GetAsync("people/"))
            .ReturnsAsync(() => new()
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonResponse))
            });

        using SwapiPersonProvider swapiPersonProvider = new(mockSwapiClient.Object);
        int changedCount = 0;
        swapiPersonProvider.PersonsChanged += () => changedCount++;

        // Act
        await swapiPersonProvider.LoadAsync();

        // Assert
        Assert.That(changedCount, Is.EqualTo(1));
        Assert.That(swapiPersonProvider.Persons.Select(p => p.Name), Is.EqualTo(new[] { "Leia Organa" }));
    }
}
