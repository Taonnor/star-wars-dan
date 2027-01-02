// <copyright file="EditPersonDialogViewTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.Reflection;
using System.Windows.Controls;
using System.Windows.Media;

using TProg.Framework.Mvvm.ViewModels;
using TProg.Framework.Mvvm.Views;
using TProg.Framework.Testing;
using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.ViewModels;

namespace TProg.StarWarsDan.Test.View.Views;

/// <summary>
/// Tests of the edit dialog in the dialog window, with the styles of the application.
/// </summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class EditPersonDialogViewTests
{
    /// <summary>
    /// The styles and views of the application.
    /// </summary>
    private IDisposable? styles;

    /// <summary>
    /// The view model of the dialog.
    /// </summary>
    private EditPersonDialogViewModel? viewModel;

    /// <summary>
    /// The shown window.
    /// </summary>
    private DialogWindow? window;

    /// <summary>
    /// Loads the styles and views.
    /// </summary>
    [SetUp]
    public void TestInitialize()
    {
        // The styles and views are taken only from assemblies that are already loaded
        _ = Assembly.Load("TProg.StarWarsDan.Mvvm");
        _ = Assembly.Load("TProg.StarWarsDan.View");
        this.styles = TestApplication.LoadStyles("TProg");
    }

    /// <summary>
    /// Closes the window and takes the styles out again.
    /// </summary>
    [TearDown]
    public void TestTeardown()
    {
        TestApplication.Invoke(() =>
        {
            this.window?.Close();
            this.viewModel?.Dispose();
        });
        this.styles?.Dispose();
    }

    /// <summary>
    /// The dialog shows the name and the mass of the person.
    /// </summary>
    [Test]
    public void TestNameAndMassAreShown()
    {
        // Arrange
        DialogWindow testObject = this.CreateDialogWindow();

        // Act
        TestApplication.WaitForIdle();

        // Assert
        string[] shownTexts = TestApplication.Invoke(() => VisualTree.FindDescendants<TextBlock>(testObject)
            .Select(text => text.Text)
            .ToArray());
        Assert.That(shownTexts, Does.Contain("Luke Skywalker").And.Contain("77"));
    }

    /// <summary>
    /// The gender stands in light letters on a dark ground, in the field and in each entry of the open list.
    /// </summary>
    [Test]
    [Category("BEA-13")]
    public void TestGenderIsReadable()
    {
        // Arrange
        DialogWindow testObject = this.CreateDialogWindow();
        ComboBox comboBox = TestApplication.Invoke(() => VisualTree.FindDescendants<ComboBox>(testObject).Single());

        // Act
        TestApplication.Invoke(() => comboBox.IsDropDownOpen = true);
        TestApplication.WaitForIdle();

        // Assert
        TestApplication.Invoke(() =>
        {
            TextBlock field = VisualTree.FindDescendants<TextBlock>(comboBox).Single();
            TextBlock[] entries = [.. comboBox.Items.Cast<object>()
                .Select(comboBox.ItemContainerGenerator.ContainerFromItem)
                .SelectMany(VisualTree.FindDescendants<TextBlock>)];

            Assert.That(entries.Select(entry => entry.Text), Is.EqualTo(new[] { "weiblich", "männlich" }));
            foreach (TextBlock text in entries.Prepend(field))
            {
                Assert.That(GetBrightness(text.Foreground), Is.GreaterThan(0.7), $"The letters of '{text.Text}' are dark.");
                Assert.That(GetBrightness(VisualTree.GetBackgroundBehind(text)), Is.LessThan(0.5), $"The ground behind '{text.Text}' is light.");
            }

            // The template paints the field next to the text, not around it, so GetBackgroundBehind does not see it
            Assert.That(GetBrightness(comboBox.Background), Is.LessThan(0.5), "The ground of the field is light.");
        });
    }

    /// <summary>
    /// The tab key stops only where the user sees the focus, and it reaches the fields of the dialog.
    /// </summary>
    [Test]
    [Category("BEA-14")]
    public void TestTabKeyShowsFocusEverywhere()
    {
        // Arrange
        DialogWindow testObject = this.CreateDialogWindow();

        // Act
        IReadOnlyList<TabKeyStop> stops = TabKeyTour.GoThrough(testObject);

        // Assert
        Assert.That(stops.Where(stop => !stop.ShowsFocus), Is.Empty);
        Assert.That(stops.Select(stop => stop.Element), Has.Exactly(2).InstanceOf<TextBox>());
        Assert.That(stops.Select(stop => stop.Element), Has.Exactly(1).InstanceOf<ComboBox>());
    }

    /// <summary>
    /// Shows the dialog for a person, as the dialog service does.
    /// </summary>
    /// <returns>The shown window.</returns>
    private DialogWindow CreateDialogWindow() => TestApplication.Invoke(() =>
    {
        this.viewModel = new EditPersonDialogViewModel
        {
            EditedPerson = new Person { Name = "Luke Skywalker", BirthYear = "19BBY", Height = 172, Mass = 77, Gender = Gender.Male }
        };
        this.window = new DialogWindow { DataContext = new DialogContext(this.viewModel) };
        this.window.Show();
        return this.window;
    });

    /// <summary>
    /// Gets the brightness of a brush, from 0 for black to 1 for white.
    /// </summary>
    /// <param name="brush">The brush.</param>
    /// <returns>The brightness.</returns>
    private static double GetBrightness(Brush? brush)
    {
        Assert.That(brush, Is.InstanceOf<SolidColorBrush>());
        Color color = ((SolidColorBrush)brush!).Color;
        return (color.R + color.G + color.B) / (3.0 * byte.MaxValue);
    }
}
