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
    /// A decimal birth year counts with its value on every machine, written with a point or a comma.
    /// </summary>
    [Test]
    [SetCulture("de-DE")]
    public void AveragePersonBirthYears_DecimalYearsInGermanCulture_CountWithTheirValue()
        => this.AssertAverageBirthYear(30.5, "41.9BBY", "19,1BBY");

    /// <inheritdoc cref="AveragePersonBirthYears_DecimalYearsInGermanCulture_CountWithTheirValue"/>
    [Test]
    [SetCulture("en-US")]
    public void AveragePersonBirthYears_DecimalYearsInEnglishCulture_CountWithTheirValue()
        => this.AssertAverageBirthYear(30.5, "41.9BBY", "19,1BBY");

    /// <summary>
    /// A missing or unreadable birth year does not count.
    /// </summary>
    [Test]
    public void AveragePersonBirthYears_MissingOrUnreadableYears_DoNotCount()
        => this.AssertAverageBirthYear(21, "19BBY", "23BBY", "abc", string.Empty);

    /// <summary>
    /// The birth year "unknown" does not count.
    /// </summary>
    [Test]
    public void AveragePersonBirthYears_UnknownYear_DoesNotCount()
        => this.AssertAverageBirthYear(21, "19BBY", "23BBY", "unknown");

    /// <summary>
    /// Without any known birth year the average is 0, also after a known one was shown before.
    /// </summary>
    [Test]
    public void AveragePersonBirthYears_OnlyUnknownYears_IsZero()
    {
        this.AssertAverageBirthYear(19, "19BBY");
        this.AssertAverageBirthYear(0, "unknown", "unknown");
    }

    /// <summary>
    /// "OK" with a birth year that is not a number keeps the text and leaves the person out of the average.
    /// </summary>
    /// <param name="input">The text the user types as birth year.</param>
    [TestCase("abc")]
    [TestCase("19ABY")]
    [TestCase("")]
    public void ShowDialogCommand_AcceptedWithUnreadableBirthYear_DoesNotCount(string input)
    {
        // Arrange
        Person first = CreatePerson("19BBY");
        Person second = CreatePerson("23BBY");
        this.viewModel.Persons = [first, second];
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
        void ComposePart(IPartImportsSatisfiedNotification part) => container.SatisfyImportsOnce(part);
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
    /// Creates a person of whom only the birth year matters.
    /// </summary>
    /// <param name="birthYear">The birth year as text.</param>
    /// <returns>The person.</returns>
    private static Person CreatePerson(string birthYear) => new() { Name = "Luke", BirthYear = birthYear, Gender = Gender.Male };

    /// <summary>
    /// Sets persons with the given birth years and checks the average birth year.
    /// </summary>
    /// <param name="expected">The expected average.</param>
    /// <param name="birthYears">The birth years as text.</param>
    private void AssertAverageBirthYear(double expected, params string[] birthYears)
    {
        this.viewModel.Persons = [.. birthYears.Select(CreatePerson)];

        Assert.That(this.viewModel.AveragePersonBirthYears, Is.EqualTo(expected).Within(1e-9));
    }
}
