// <copyright file="EditPersonDialogViewModelTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.ViewModels;

namespace TProg.StarWarsDan.Mvvm.Test.Mvvm.ViewModels;

/// <summary>
/// Tests for <see cref="EditPersonDialogViewModel"/>.
/// </summary>
[TestFixture]
public class EditPersonDialogViewModelTests
{
    /// <summary>
    /// The dialog title is what the user reads above the dialog, so it is German (rule 20).
    /// </summary>
    [Test]
    public void TestDialogTitle()
    {
        // Arrange
        EditPersonDialogViewModel testObject = CreateEditPersonDialogViewModel();

        // Act
        string title = testObject.DialogTitle;

        // Assert
        Assert.That(title, Is.EqualTo("Person bearbeiten"));
    }

    /// <summary>
    /// A new height is reported to the view.
    /// </summary>
    [Test]
    public void TestPersonHeightRaisesPropertyChanged()
    {
        // Arrange
        EditPersonDialogViewModel testObject = CreateEditPersonDialogViewModel();
        bool eventRaised = false;
        testObject.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(testObject.PersonHeight))
            {
                eventRaised = true;
            }
        };

        // Act
        testObject.PersonHeight = 190;

        // Assert
        Assert.That(eventRaised, Is.True);
    }

    /// <summary>
    /// A new birth year is reported to the view.
    /// </summary>
    [Test]
    public void TestBirthYearRaisesPropertyChanged()
    {
        // Arrange
        EditPersonDialogViewModel testObject = CreateEditPersonDialogViewModel();
        bool eventRaised = false;
        testObject.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(testObject.BirthYear))
            {
                eventRaised = true;
            }
        };

        // Act
        testObject.BirthYear = "20BBY";

        // Assert
        Assert.That(eventRaised, Is.True);
    }

    /// <summary>
    /// A new gender is reported to the view.
    /// </summary>
    [Test]
    public void TestGenderRaisesPropertyChanged()
    {
        // Arrange
        EditPersonDialogViewModel testObject = CreateEditPersonDialogViewModel();
        bool eventRaised = false;
        testObject.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(testObject.Gender))
            {
                eventRaised = true;
            }
        };

        // Act
        testObject.Gender = Gender.Male;

        // Assert
        Assert.That(eventRaised, Is.True);
    }

    /// <summary>
    /// The dialog takes over the values of the person to be edited.
    /// </summary>
    [Test]
    public void TestEditedPersonSetsTheValues()
    {
        // Arrange
        EditPersonDialogViewModel testObject = CreateEditPersonDialogViewModel();
        Person person = new()
        {
            Name = "Leia Organa",
            Height = 150,
            BirthYear = "19BBY",
            Gender = Gender.Female
        };

        // Act
        testObject.EditedPerson = person;

        // Assert
        Assert.That(testObject.PersonHeight, Is.EqualTo(person.Height));
        Assert.That(testObject.BirthYear, Is.EqualTo(person.BirthYear));
        Assert.That(testObject.Gender, Is.EqualTo(person.Gender));
    }

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="EditPersonDialogViewModel"/>.</returns>
    private static EditPersonDialogViewModel CreateEditPersonDialogViewModel() => new();
}
