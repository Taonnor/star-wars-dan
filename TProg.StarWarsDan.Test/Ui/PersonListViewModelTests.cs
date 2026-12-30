// <copyright file="PersonListViewModelTests.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

using Moq;

using TProg.Framework.Core.Mef;
using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.StarWarsDan.Data.Api;
using TProg.StarWarsDan.Domain;
using TProg.StarWarsDan.Ui.ViewModels;

namespace TProg.StarWarsDan.Test.Ui;

[TestFixture]
public class PersonListViewModelTests
{
    private Mock<IPersonProvider> mockPersonProvider;
    private Mock<IDialogService> mockDialogService;
    private PersonListViewModel viewModel;

    [SetUp]
    public void SetUp()
    {
        this.mockPersonProvider = new Mock<IPersonProvider>();
        this.mockDialogService = new Mock<IDialogService>();
        this.viewModel = new PersonListViewModel(this.mockPersonProvider.Object, this.mockDialogService.Object);
    }

    [TearDown]
    public void TearDown() => this.viewModel.Dispose();

    [Test]
    public void Persons_SetAndGet_ReturnsCorrectValue()
    {
        List<Person> persons = [new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male }];
        this.viewModel.Persons = persons;
        Assert.That(this.viewModel.Persons, Is.EqualTo(persons));
    }

    [Test]
    public void SelectedPerson_SetAndGet_ReturnsCorrectValue()
    {
        Person person = new()
        { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female };
        this.viewModel.SelectedPerson = person;
        Assert.That(this.viewModel.SelectedPerson, Is.EqualTo(person));
    }

    [Test]
    public void AveragePersonSizes_CalculatesCorrectly()
    {
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "19BBY", Gender = Gender.Female }
        ];
        this.viewModel.Persons = persons;
        Assert.That(this.viewModel.AveragePersonSizes, Is.EqualTo(161));
    }

    [Test]
    public void AveragePersonBirthYears_CalculatesCorrectly()
    {
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 150, BirthYear = "23BBY", Gender = Gender.Female }
        ];
        this.viewModel.Persons = persons;
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(21));
    }

    /// <summary>
    /// A decimal birth year counts with its value, written with a point or a comma, with German regional settings.
    /// </summary>
    [Test]
    [Category("LIS-08")]
    [SetCulture("de-DE")]
    public void AveragePersonBirthYears_DecimalYearsInGermanCulture_CountWithTheirValue()
    {
        // Arrange
        List<Person> persons = CreatePersons("41.9BBY", "19,1BBY");

        // Act
        this.viewModel.Persons = persons;

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(30.5).Within(1e-9));
    }

    /// <summary>
    /// A decimal birth year counts with its value, written with a point or a comma, with English regional settings.
    /// </summary>
    [Test]
    [Category("LIS-08")]
    [SetCulture("en-US")]
    public void AveragePersonBirthYears_DecimalYearsInEnglishCulture_CountWithTheirValue()
    {
        // Arrange
        List<Person> persons = CreatePersons("41.9BBY", "19,1BBY");

        // Act
        this.viewModel.Persons = persons;

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(30.5).Within(1e-9));
    }

    /// <summary>
    /// A missing or unreadable birth year does not count.
    /// </summary>
    [Test]
    [Category("LIS-09")]
    public void AveragePersonBirthYears_MissingOrUnreadableYears_DoNotCount()
    {
        // Arrange
        List<Person> persons = CreatePersons("19BBY", "23BBY", "abc", string.Empty);

        // Act
        this.viewModel.Persons = persons;

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(21).Within(1e-9));
    }

    /// <summary>
    /// The birth year "unknown" does not count.
    /// </summary>
    [Test]
    [Category("LIS-07")]
    public void AveragePersonBirthYears_UnknownYear_DoesNotCount()
    {
        // Arrange
        List<Person> persons = CreatePersons("19BBY", "23BBY", "unknown");

        // Act
        this.viewModel.Persons = persons;

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(21).Within(1e-9));
    }

    /// <summary>
    /// Without any known birth year the average is 0, also after a known one was shown before.
    /// </summary>
    [Test]
    [Category("LIS-10")]
    public void AveragePersonBirthYears_OnlyUnknownYears_IsZero()
    {
        // Arrange
        this.viewModel.Persons = CreatePersons("19BBY");

        // Act
        this.viewModel.Persons = CreatePersons("unknown", "unknown");

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.Zero);
    }

    /// <summary>
    /// "OK" with a birth year that is not a number keeps the text and leaves the person out of the average.
    /// </summary>
    /// <param name="input">The text the user types as birth year.</param>
    [TestCase("abc")]
    [TestCase("19ABY")]
    [TestCase("")]
    [Category("BEA-10")]
    public void ShowDialogCommand_AcceptedWithUnreadableBirthYear_DoesNotCount(string input)
    {
        // Arrange
        List<Person> persons = CreatePersons("19BBY", "23BBY");
        Person first = persons[0];
        Person second = persons[1];
        this.viewModel.Persons = persons;
        this.viewModel.SelectedPerson = first;

        List<string?> shownBirthYears = [];
        _ = this.mockDialogService
            .Setup(d => d.ShowModalDialog(It.IsAny<IDialogViewModel>(), It.IsAny<IDialogProperties?>()))
            .Callback<IDialogViewModel, IDialogProperties?>((dialog, _) =>
            {
                EditPersonDialogViewModel editDialog = (EditPersonDialogViewModel)dialog;
                shownBirthYears.Add(editDialog.BirthYear);
                editDialog.BirthYear = input;
            })
            .ReturnsAsync(DialogResult.Accepted);

        using CompositionContainer container = new();
        container.ComposeExportedValue(this.mockDialogService.Object);
        void ComposePart(IPartImportsSatisfiedNotification part) => _ = container.SatisfyImportsOnce(part);
        PartComposing.Instance.SatisfyImports += ComposePart;

        try
        {
            // Act
            this.viewModel.ShowDialogCommand.Execute(null);

            // Selecting another person in between makes the dialog load its values again
            this.viewModel.SelectedPerson = second;
            this.viewModel.SelectedPerson = first;
            this.viewModel.ShowDialogCommand.Execute(null);
        }
        finally
        {
            PartComposing.Instance.SatisfyImports -= ComposePart;
        }

        // Assert
        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(23));
        Assert.That(shownBirthYears, Is.EqualTo(new[] { "19BBY", input }));
    }

    [Test]
    public void MaleFemaleRatio_CalculatesCorrectly()
    {
        List<Person> persons =
        [
            new Person { Name = "Luke", Height = 172, BirthYear = "19BBY", Gender = Gender.Male },
            new Person { Name = "Leia", Height = 172, BirthYear = "19BBY", Gender = Gender.Female },
            new Person { Name = "Vader", Height = 172, BirthYear = "19BBY", Gender = Gender.Male }
        ];
        this.viewModel.Persons = persons;
        Assert.That(this.viewModel.MaleFemaleRatio, Is.EqualTo("1:2"));
    }

    [Test]
    public async Task LoadAsync_LoadsThroughProvider()
    {
        _ = this.mockPersonProvider.Setup(p => p.LoadAsync()).Returns(Task.CompletedTask);

        await this.viewModel.LoadAsync();

        this.mockPersonProvider.Verify(p => p.LoadAsync(), Times.Once);
    }

    /// <summary>
    /// Creates one person per birth year; nothing else about them matters.
    /// </summary>
    /// <param name="birthYears">The birth years as text.</param>
    /// <returns>The persons.</returns>
    private static List<Person> CreatePersons(params string[] birthYears)
        => [.. birthYears.Select(birthYear => new Person { Name = "Luke", BirthYear = birthYear, Gender = Gender.Male })];
}
