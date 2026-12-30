// <copyright file="EditPersonDialogViewTests.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using TProg.Framework.Mvvm.ViewModels;
using TProg.Framework.Mvvm.Views;
using TProg.Framework.Testing;
using TProg.StarWarsDan.Domain;
using TProg.StarWarsDan.Ui.ViewModels;

namespace TProg.StarWarsDan.Test.Ui;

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
        _ = Assembly.Load("TProg.StarWarsDan.Ui");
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
    /// The gender stands in light letters on a dark ground, in the field and in each entry of the open list.
    /// </summary>
    [Test]
    [Category("BEA-13")]
    public void TestGenderIsReadable()
    {
        // Arrange
        DialogWindow testObject = this.CreateDialogWindow();
        ComboBox comboBox = TestApplication.Invoke(() => GetDescendants(testObject).OfType<ComboBox>().Single());

        // Act
        TestApplication.Invoke(() => comboBox.IsDropDownOpen = true);
        TestApplication.WaitForIdle();

        // Assert
        TestApplication.Invoke(() =>
        {
            TextBlock field = GetDescendants(comboBox).OfType<TextBlock>().Single();
            TextBlock[] entries = [.. comboBox.Items.Cast<object>()
                .Select(comboBox.ItemContainerGenerator.ContainerFromItem)
                .SelectMany(GetDescendants)
                .OfType<TextBlock>()];

            Assert.That(entries.Select(entry => entry.Text), Is.EqualTo(new[] { "weiblich", "männlich" }));
            foreach (TextBlock text in entries.Prepend(field))
            {
                Assert.That(GetBrightness(text.Foreground), Is.GreaterThan(0.7), $"The letters of '{text.Text}' are dark.");
                Assert.That(GetBrightness(GetGround(text)), Is.LessThan(0.5), $"The ground of '{text.Text}' is light.");
            }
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
            EditedPerson = new Person { Name = "Luke Skywalker", BirthYear = "19BBY", Height = 172, Gender = Gender.Male }
        };
        this.window = new DialogWindow { DataContext = new DialogContext(this.viewModel) };
        this.window.Show();
        return this.window;
    });

    /// <summary>
    /// Gets all elements below an element in the visual tree.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns>The elements below it.</returns>
    private static IEnumerable<DependencyObject> GetDescendants(DependencyObject element) =>
        Enumerable.Range(0, VisualTreeHelper.GetChildrenCount(element))
            .Select(index => VisualTreeHelper.GetChild(element, index))
            .SelectMany(child => GetDescendants(child).Prepend(child));

    /// <summary>
    /// Gets the brush that the user sees behind a text: the nearest background above it that is not transparent.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The brush, or <see langword="null"/> if there is none.</returns>
    private static Brush? GetGround(TextBlock text)
    {
        for (DependencyObject? element = text; element != null; element = VisualTreeHelper.GetParent(element))
        {
            Brush? background = element switch
            {
                Border border => border.Background,
                Panel panel => panel.Background,
                Control control => control.Background,
                _ => null
            };

            if (background is SolidColorBrush { Color.A: > 0 })
            {
                return background;
            }
        }

        return null;
    }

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
