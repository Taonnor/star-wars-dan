// <copyright file="PersonListViewModelTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

using NSubstitute;

using TProg.Framework.Core.Mef;
using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.ViewModels;

namespace TProg.StarWarsDan.Mvvm.Test.Mvvm.ViewModels;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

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
    /// The list holds the persons of the provider, also after the provider has reported new ones.
    /// </summary>
    [Test]
    public void TestPersons()
    {
        // Arrange
        this.ProvidePersons([new Person { Name = "Luke", BirthYear = "19BBY" }]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        this.ProvidePersons([new Person { Name = "Leia", BirthYear = "19BBY" }]);

        // Act
        this.mockPersonProvider.PersonsChanged += Raise.Event<Action>();

        // Assert
        Assert.That(testObject.Persons.Select(person => person.Name), Is.EqualTo(new[] { "Leia" }));
    }

    /// <summary>
    /// The names stand in the order in which the provider delivers the persons.
    /// </summary>
    [Test]
    [Category("LIS-02")]
    public void TestPersonsKeepTheOrderOfTheProvider()
    {
        // Arrange
        this.ProvidePersons(
        [
            new Person { Name = "Luke", BirthYear = "19BBY" },
            new Person { Name = "Vader", BirthYear = "41.9BBY" },
            new Person { Name = "Leia", BirthYear = "19BBY" }
        ]);

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        // Assert
        Assert.That(testObject.Persons.Select(person => person.Name), Is.EqualTo(new[] { "Luke", "Vader", "Leia" }));
    }

    /// <summary>
    /// The selected person is the one that was set.
    /// </summary>
    [Test]
    public void TestSelectedPerson()
    {
        // Arrange
        this.ProvidePersons(CreatePersons("19BBY", "23BBY"));
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        // Act
        testObject.SelectedPerson = testObject.Persons[1];

        // Assert
        Assert.That(testObject.SelectedPerson, Is.SameAs(testObject.Persons[1]));
    }

    /// <summary>
    /// The average height is the mean of all heights.
    /// </summary>
    [Test]
    [Category("LIS-04")]
    public void TestAveragePersonSizes()
    {
        // Arrange
        this.ProvidePersons(
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female }
        ]);

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "23BBY", Gender = Gender.Female }
        ]);

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(CreatePersons("41.9BBY", "19,1BBY"));

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(CreatePersons("41.9BBY", "19,1BBY"));

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(CreatePersons("19BBY", "23BBY", "abc", string.Empty));

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(CreatePersons("19BBY", "23BBY", "unknown"));

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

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
        this.ProvidePersons(CreatePersons("19BBY"));
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        this.ProvidePersons(CreatePersons("unknown", "unknown"));

        // Act
        this.mockPersonProvider.PersonsChanged += Raise.Event<Action>();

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
        this.ProvidePersons(CreatePersons("19BBY", "23BBY"));
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        List<string?> shownBirthYears = [];
        this.AnswerDialog(editDialog =>
        {
            shownBirthYears.Add(editDialog.BirthYear);
            editDialog.BirthYear = input;

            return DialogResult.Accepted;
        });

        // Act
        this.RunWithDialogService(() =>
        {
            testObject.ShowDialogCommand.Execute(null);

            // Selecting another person in between makes the dialog load its values again
            testObject.SelectedPerson = testObject.Persons[1];
            testObject.SelectedPerson = testObject.Persons[0];
            testObject.ShowDialogCommand.Execute(null);
        });

        // Assert
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(23));
        Assert.That(shownBirthYears, Is.EqualTo(new[] { "19BBY", input }));
    }

    /// <summary>
    /// "OK" takes over the height, calculates the average again, and the dialog shows the new height the next time.
    /// </summary>
    [Test]
    [Category("BEA-05")]
    public void TestShowDialogCommandAcceptedHeight()
    {
        // Arrange
        this.ProvidePersons(
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY" },
            new Person { Name = "Leia", Height = 150, BirthYear = "19BBY" }
        ]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        List<double?> shownHeights = [];
        this.AnswerDialog(editDialog =>
        {
            shownHeights.Add(editDialog.PersonHeight);
            editDialog.PersonHeight = 180;

            return DialogResult.Accepted;
        });
        double averageAfterFirstOk = 0;

        // Act
        this.RunWithDialogService(() =>
        {
            testObject.ShowDialogCommand.Execute(null);
            averageAfterFirstOk = testObject.AveragePersonSizes;

            // Selecting another person in between makes the dialog load its values again
            testObject.SelectedPerson = testObject.Persons[1];
            testObject.SelectedPerson = testObject.Persons[0];
            testObject.ShowDialogCommand.Execute(null);
        });

        // Assert
        Assert.That(averageAfterFirstOk, Is.EqualTo(165));
        Assert.That(shownHeights, Is.EqualTo(new double?[] { 172, 180 }));
    }

    /// <summary>
    /// "OK" takes over height, birth year and gender; name and mass stay as they are.
    /// </summary>
    [Test]
    [Category("BEA-06")]
    public void TestShowDialogCommandAcceptedValues()
    {
        // Arrange
        Person person = new() { Name = "Luke", Height = 172, Mass = 77, BirthYear = "19BBY", Gender = Gender.Male };
        this.ProvidePersons([person]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        this.AnswerDialog(editDialog =>
        {
            editDialog.PersonHeight = 180;
            editDialog.BirthYear = "41BBY";
            editDialog.Gender = Gender.Female;

            return DialogResult.Accepted;
        });

        // Act
        this.RunWithDialogService(() => testObject.ShowDialogCommand.Execute(null));

        // Assert
        Assert.That(person.Height, Is.EqualTo(180));
        Assert.That(person.BirthYear, Is.EqualTo("41BBY"));
        Assert.That(person.Gender, Is.EqualTo(Gender.Female));
        Assert.That(person.Name, Is.EqualTo("Luke"));
        Assert.That(person.Mass, Is.EqualTo(77));
    }

    /// <summary>
    /// "OK" with an emptied height gives the person the height 0.
    /// </summary>
    [Test]
    [Category("BEA-07")]
    public void TestShowDialogCommandAcceptedEmptyHeight()
    {
        // Arrange
        Person person = new() { Name = "Luke", Height = 172, BirthYear = "19BBY" };
        this.ProvidePersons([person]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        this.AnswerDialog(editDialog =>
        {
            editDialog.PersonHeight = null;

            return DialogResult.Accepted;
        });

        // Act
        this.RunWithDialogService(() => testObject.ShowDialogCommand.Execute(null));

        // Assert
        Assert.That(person.Height, Is.Zero);
    }

    /// <summary>
    /// "Abbrechen" leaves the person and the three key figures as they are.
    /// </summary>
    [Test]
    [Category("BEA-08")]
    public void TestShowDialogCommandDeclined()
    {
        // Arrange
        Person person = new() { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male };
        this.ProvidePersons([person, new Person { Name = "Leia", Height = 150, BirthYear = "23BBY", Gender = Gender.Female }]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        int shownDialogs = 0;
        this.AnswerDialog(editDialog =>
        {
            shownDialogs++;
            editDialog.PersonHeight = 200;
            editDialog.BirthYear = "99BBY";
            editDialog.Gender = Gender.Female;

            return DialogResult.Declined;
        });

        // Act
        this.RunWithDialogService(() => testObject.ShowDialogCommand.Execute(null));

        // Assert
        Assert.That(shownDialogs, Is.EqualTo(1));
        Assert.That(person.Height, Is.EqualTo(172));
        Assert.That(person.BirthYear, Is.EqualTo("19BBY"));
        Assert.That(person.Gender, Is.EqualTo(Gender.Male));
        Assert.That(testObject.AveragePersonSizes, Is.EqualTo(161));
        Assert.That(testObject.AveragePersonBirthYears, Is.EqualTo(21));
        Assert.That(testObject.MaleFemaleRatio, Is.EqualTo("1:1"));
    }

    /// <summary>
    /// Typed values appear again after "Abbrechen" if no other person was selected in between; the person does not
    /// have them.
    /// </summary>
    [Test]
    [Category("BEA-09")]
    public void TestShowDialogCommandAgainAfterDeclined()
    {
        // Arrange
        Person person = new() { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male };
        this.ProvidePersons([person]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        testObject.SelectedPerson = testObject.Persons[0];

        List<(double? Height, string? BirthYear, Gender Gender)> shownValues = [];
        this.AnswerDialog(editDialog =>
        {
            shownValues.Add((editDialog.PersonHeight, editDialog.BirthYear, editDialog.Gender));
            editDialog.PersonHeight = 180;
            editDialog.BirthYear = "41BBY";
            editDialog.Gender = Gender.Female;

            return DialogResult.Declined;
        });

        // Act
        this.RunWithDialogService(() =>
        {
            testObject.ShowDialogCommand.Execute(null);
            testObject.ShowDialogCommand.Execute(null);
        });

        // Assert
        Assert.That(shownValues, Is.EqualTo(new (double?, string?, Gender)[] { (172, "19BBY", Gender.Male), (180, "41BBY", Gender.Female) }));
        Assert.That(person.Height, Is.EqualTo(172));
        Assert.That(person.BirthYear, Is.EqualTo("19BBY"));
        Assert.That(person.Gender, Is.EqualTo(Gender.Male));
    }

    /// <summary>
    /// Without a selected person the dialog shows no name, no height, no mass and no birth year, and "OK" changes no
    /// person.
    /// </summary>
    [Test]
    [Category("BEA-11")]
    public void TestShowDialogCommandWithoutSelectedPerson()
    {
        // Arrange
        Person person = new() { Name = "Luke", Height = 172, Mass = 77, BirthYear = "19BBY", Gender = Gender.Male };
        this.ProvidePersons([person]);
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        List<(string? Name, double? Height, double? Mass, string? BirthYear)> shownValues = [];
        this.AnswerDialog(editDialog =>
        {
            shownValues.Add((editDialog.PersonName, editDialog.PersonHeight, editDialog.PersonMass, editDialog.BirthYear));
            editDialog.PersonHeight = 180;
            editDialog.BirthYear = "41BBY";
            editDialog.Gender = Gender.Female;

            return DialogResult.Accepted;
        });

        // Act
        this.RunWithDialogService(() => testObject.ShowDialogCommand.Execute(null));

        // Assert
        Assert.That(shownValues, Is.EqualTo(new (string?, double?, double?, string?)[] { (null, null, null, null) }));
        Assert.That(person.Height, Is.EqualTo(172));
        Assert.That(person.BirthYear, Is.EqualTo("19BBY"));
        Assert.That(person.Gender, Is.EqualTo(Gender.Male));
    }

    /// <summary>
    /// The ratio names female before male.
    /// </summary>
    [Test]
    [Category("LIS-11")]
    public void TestMaleFemaleRatio()
    {
        // Arrange
        this.ProvidePersons(
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 172, BirthYear = "19BBY", Gender = Gender.Female },
            new Person { Name = "Vader", Height = 172, BirthYear = "19BBY", Gender = Gender.Male }
        ]);

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        // Assert
        Assert.That(testObject.MaleFemaleRatio, Is.EqualTo("1:2"));
    }

    /// <summary>
    /// The ratio is a reduced fraction.
    /// </summary>
    [Test]
    [Category("LIS-12")]
    public void TestMaleFemaleRatioIsReduced()
    {
        // Arrange
        this.ProvidePersons(
        [
            new Person { Name = "Leia", BirthYear = "19BBY", Gender = Gender.Female },
            new Person { Name = "Padme", BirthYear = "46BBY", Gender = Gender.Female },
            new Person { Name = "Luke", BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Vader", BirthYear = "41.9BBY", Gender = Gender.Male },
            new Person { Name = "Han", BirthYear = "29BBY", Gender = Gender.Male },
            new Person { Name = "Lando", BirthYear = "31BBY", Gender = Gender.Male }
        ]);

        // Act
        using PersonListViewModel testObject = this.CreatePersonListViewModel();

        // Assert
        Assert.That(testObject.MaleFemaleRatio, Is.EqualTo("1:2"));
    }

    /// <summary>
    /// Each report of the provider reads its persons once, so the list and the key figures hold the same persons,
    /// also with a provider that delivers new objects on every enumeration.
    /// </summary>
    [Test]
    public void TestPersonsAreReadOncePerChange()
    {
        // Arrange
        int enumerations = 0;

        IEnumerable<Person> CreatePersonsOnEachEnumeration()
        {
            enumerations++;

            yield return new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male };
            yield return new Person { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female };
        }

        _ = this.mockPersonProvider!.Persons.Returns(CreatePersonsOnEachEnumeration());
        using PersonListViewModel testObject = this.CreatePersonListViewModel();
        enumerations = 0;
        this.AnswerDialog(editDialog =>
        {
            editDialog.PersonHeight = 180;

            return DialogResult.Accepted;
        });

        // Act
        this.mockPersonProvider.PersonsChanged += Raise.Event<Action>();
        testObject.SelectedPerson = testObject.Persons[0];
        this.RunWithDialogService(() => testObject.ShowDialogCommand.Execute(null));

        // Assert
        Assert.That(enumerations, Is.EqualTo(1));
        Assert.That(testObject.Persons[0].Person.Height, Is.EqualTo(180));
        Assert.That(testObject.AveragePersonSizes, Is.EqualTo(165));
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
    /// Lets the provider deliver these persons from now on.
    /// </summary>
    /// <param name="persons">The persons.</param>
    private void ProvidePersons(List<Person> persons) => _ = this.mockPersonProvider!.Persons.Returns(persons);

    /// <summary>
    /// Lets the dialog service answer each dialog as the user would.
    /// </summary>
    /// <param name="answer">Reads and changes the dialog and says how the user closes it.</param>
    private void AnswerDialog(Func<EditPersonDialogViewModel, DialogResult> answer)
        => _ = this.mockDialogService!
            .ShowModalDialog(Arg.Any<IDialogViewModel>(), Arg.Any<IDialogProperties?>())
            .Returns(call => Task.FromResult(answer((EditPersonDialogViewModel)call.Arg<IDialogViewModel>())));

    /// <summary>
    /// Runs an action while new commands get the dialog service, as the application composes them.
    /// </summary>
    /// <param name="action">The action that executes the dialog command.</param>
    private void RunWithDialogService(Action action)
    {
        using CompositionContainer container = new();
        container.ComposeExportedValue(this.mockDialogService!);
        void ComposePart(IPartImportsSatisfiedNotification part) => _ = container.SatisfyImportsOnce(part);
        PartComposing.Instance.SatisfyImports += ComposePart;

        try
        {
            action();
        }
        finally
        {
            PartComposing.Instance.SatisfyImports -= ComposePart;
        }
    }

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="PersonListViewModel"/>.</returns>
    private PersonListViewModel CreatePersonListViewModel() => new(this.mockPersonProvider!, this.mockDialogService!);
}

#pragma warning restore CS8602 // Dereference of a possibly null reference.
