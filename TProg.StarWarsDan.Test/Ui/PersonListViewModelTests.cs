// <copyright file="PersonListViewModelTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

using NSubstitute;

using TProg.Framework.Core.Mef;
using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.StarWarsDan.Data.Api;
using TProg.StarWarsDan.Domain;
using TProg.StarWarsDan.Ui.ViewModels;

namespace TProg.StarWarsDan.Test.Ui;

#pragma warning disable CS8602 // Dereferenzierung eines möglichen Nullverweises.

/// <summary>
/// Tests for <see cref="PersonListViewModel"/>.
/// </summary>
[TestFixture]
public class PersonListViewModelTests
{
    /// <summary>
    /// The provider of the persons.
    /// </summary>
    private IPersonProvider? mockPersonProvider;

    /// <summary>
    /// The service that shows the dialogs.
    /// </summary>
    private IDialogService? mockDialogService;

    /// <summary>
    /// Creates the test doubles; the provider has no persons yet.
    /// </summary>
    [SetUp]
    public void TestInitialize()
    {
        this.mockPersonProvider = Substitute.For<IPersonProvider>();
        _ = this.mockPersonProvider.Persons.Returns([]);
        this.mockDialogService = Substitute.For<IDialogService>();
    }

    /// <summary>
    /// Disposes the test doubles.
    /// </summary>
    [TearDown]
    public void TestTeardown()
    {
        this.mockPersonProvider?.Dispose();
        this.mockDialogService?.Dispose();
    }

    /// <summary>
    /// The list holds the persons that were set.
    /// </summary>
    [Test]
    public void TestPersons()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = [new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male }];

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.Persons, Is.EqualTo(persons));
    }

    /// <summary>
    /// The selected person is the one that was set.
    /// </summary>
    [Test]
    public void TestSelectedPerson()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        Person person = new()
        { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female };

        // Act
        testObject.SelectedPerson = person;

        // Assert
        Assert.That(testObject.SelectedPerson, Is.EqualTo(person));
    }

    /// <summary>
    /// The average height is the mean of all heights.
    /// </summary>
    [Test]
    [Category("LIS-04")]
    public void TestAveragePersonSizes()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female }
        ];

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonSizes, Is.EqualTo(161));
    }

    /// <summary>
    /// The average birth year counts the years without the suffix.
    /// </summary>
    [Test]
    [Category("LIS-06")]
    public void TestAveragePersonBirthYears()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "23BBY", Gender = Gender.Female }
        ];

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(21));
    }

    /// <summary>
    /// A decimal birth year counts with its value, written with a point or a comma, with German regional settings.
    /// </summary>
    [Test]
    [Category("LIS-08")]
    [SetCulture("de-DE")]
    public void TestAveragePersonBirthYearsWithDecimalYearsInGermanCulture()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = CreatePersons("41.9BBY", "19,1BBY");

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(30.5).Within(1e-9));
    }

    /// <summary>
    /// A decimal birth year counts with its value, written with a point or a comma, with English regional settings.
    /// </summary>
    [Test]
    [Category("LIS-08")]
    [SetCulture("en-US")]
    public void TestAveragePersonBirthYearsWithDecimalYearsInEnglishCulture()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = CreatePersons("41.9BBY", "19,1BBY");

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(30.5).Within(1e-9));
    }

    /// <summary>
    /// A missing or unreadable birth year does not count.
    /// </summary>
    [Test]
    [Category("LIS-09")]
    public void TestAveragePersonBirthYearsWithMissingOrUnreadableYears()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = CreatePersons("19BBY", "23BBY", "abc", string.Empty);

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(21).Within(1e-9));
    }

    /// <summary>
    /// The birth year "unknown" does not count.
    /// </summary>
    [Test]
    [Category("LIS-07")]
    public void TestAveragePersonBirthYearsWithUnknownYear()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = CreatePersons("19BBY", "23BBY", "unknown");

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(21).Within(1e-9));
    }

    /// <summary>
    /// Without any known birth year the average is 0, also after a known one was shown before.
    /// </summary>
    [Test]
    [Category("LIS-10")]
    public void TestAveragePersonBirthYearsWithOnlyUnknownYears()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.Persons = CreatePersons("19BBY");

        // Act
        testObject.Persons = CreatePersons("unknown", "unknown");

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.Zero);
    }

    /// <summary>
    /// "OK" with a birth year that is not a number keeps the text and leaves the person out of the average.
    /// </summary>
    /// <param name="input">The text the user types as birth year.</param>
    [TestCase("abc")]
    [TestCase("19ABY")]
    [TestCase("")]
    [Category("BEA-10")]
    public void TestShowDialogCommandWithUnreadableBirthYear(string input)
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons = CreatePersons("19BBY", "23BBY");
        Person first = persons[0];
        Person second = persons[1];
        testObject.Persons = persons;
        testObject.SelectedPerson = first;

        List<string?> shownBirthYears = [];
        _ = this.mockDialogService
            .ShowModalDialog(Arg.Any<IDialogViewModel>(), Arg.Any<IDialogProperties?>())
            .Returns(call =>
            {
                EditPersonDialogViewModel editDialog = (EditPersonDialogViewModel)call.Arg<IDialogViewModel>();
                shownBirthYears.Add(editDialog.BirthYear);
                editDialog.BirthYear = input;

                return Task.FromResult(DialogResult.Accepted);
            });

        using CompositionContainer container = new();
        container.ComposeExportedValue(this.mockDialogService!);
        void ComposePart(IPartImportsSatisfiedNotification part) => _ = container.SatisfyImportsOnce(part);
        PartComposing.Instance.SatisfyImports += ComposePart;

        try
        {
            // Act
            testObject.ShowDialogCommand.Execute(null);

            // Selecting another person in between makes the dialog load its values again
            testObject.SelectedPerson = second;
            testObject.SelectedPerson = first;
            testObject.ShowDialogCommand.Execute(null);
        }
        finally
        {
            PartComposing.Instance.SatisfyImports -= ComposePart;
        }

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(23));
        Assert.That(shownBirthYears, Is.EqualTo(new[] { "19BBY", input }));
    }

    /// <summary>
    /// The ratio names female before male.
    /// </summary>
    [Test]
    [Category("LIS-11")]
    public void TestMaleFemaleRatio()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 172, BirthYear = "19BBY", Gender = Gender.Female },
            new Person { Name = "Vader", Height = 172, BirthYear = "19BBY", Gender = Gender.Male }
        ];

        // Act
        testObject.Persons = persons;

        // Assert
        Assert.That(testObject.MaleFemaleRatio, Is.EqualTo("1:2"));
    }

    /// <summary>
    /// Loading the list loads through the provider.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    public async Task TestLoadAsync()
    {
        // Arrange
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        // Act
        await testObject.LoadAsync();

        // Assert
        await this.mockPersonProvider.Received(1).LoadAsync();
    }

    /// <summary>
    /// Creates one person per birth year; nothing else about them matters.
    /// </summary>
    /// <param name="birthYears">The birth years as text.</param>
    /// <returns>The persons.</returns>
    private static List<Person> CreatePersons(params string[] birthYears)
        => [.. birthYears.Select(birthYear => new Person { Name = "Luke", BirthYear = birthYear, Gender = Gender.Male })];

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="PersonListViewModel"/>.</returns>
    private PersonListViewModel CreatePersonListViewModel() => new(this.mockPersonProvider!, this.mockDialogService!);
}

#pragma warning restore CS8602 // Dereferenzierung eines möglichen Nullverweises.
