// <copyright file="MainScreenViewTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.Reflection;
using System.Windows.Controls;

using NSubstitute;

using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.Framework.Mvvm.ViewModels;
using TProg.Framework.Mvvm.Views;
using TProg.Framework.Testing;
using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.ViewModels;

namespace TProg.StarWarsDan.Test.View.Views;

/// <summary>
/// Tests of the main screen in the main window, with the styles of the application.
/// </summary>
[TestFixture]
[Apartment(ApartmentState.STA)]
public class MainScreenViewTests
{
    /// <summary>
    /// The styles and views of the application.
    /// </summary>
    private IDisposable? styles;

    /// <summary>
    /// The data context of the window.
    /// </summary>
    private MainWindowContext? context;

    /// <summary>
    /// The shown window.
    /// </summary>
    private MainWindow? window;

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
            this.context?.Dispose();
        });
        this.styles?.Dispose();
    }

    /// <summary>
    /// The tab key stops only where the user sees the focus, and it reaches the list unless the list is still empty: WPF
    /// stops at the entries, not at the list itself.
    /// </summary>
    /// <param name="names">The names of the persons in the list.</param>
    /// <param name="listStops">How many stops the tab key makes in the list.</param>
    [TestCase(new[] { "Luke Skywalker", "Leia Organa" }, 1)]
    [TestCase(new string[0], 0)]
    [Category("LIS-15")]
    public void TestTabKeyShowsFocusEverywhere(string[] names, int listStops)
    {
        // Arrange
        MainWindow testObject = this.CreateMainWindow(names);

        // Act
        IReadOnlyList<TabKeyStop> stops = TabKeyTour.GoThrough(testObject);

        // Assert
        Assert.That(stops.Where(stop => !stop.ShowsFocus), Is.Empty);
        Assert.That(stops.Select(stop => stop.Element), Has.Exactly(listStops).InstanceOf<ListBoxItem>());
    }

    /// <summary>
    /// The list shows the name of each person, in the order of the provider.
    /// </summary>
    [Test]
    public void TestListShowsTheNames()
    {
        // Arrange
        string[] names = ["Luke Skywalker", "Darth Vader", "Leia Organa"];
        MainWindow testObject = this.CreateMainWindow(names);

        // Act
        TestApplication.WaitForIdle();

        // Assert
        string[] shownNames = TestApplication.Invoke(() => VisualTree.FindDescendants<ListBoxItem>(testObject)
            .SelectMany(VisualTree.FindDescendants<TextBlock>)
            .Select(text => text.Text)
            .ToArray());
        Assert.That(shownNames, Is.EqualTo(names));
    }

    /// <summary>
    /// Shows the main window with the main screen, as the bootstrapper does.
    /// </summary>
    /// <param name="names">The names of the persons in the list.</param>
    /// <returns>The shown window.</returns>
    private MainWindow CreateMainWindow(string[] names)
    {
        IPersonProvider mockPersonProvider = Substitute.For<IPersonProvider>();
        _ = mockPersonProvider.Persons
            .Returns([.. names.Select(name => new Person { Name = name, BirthYear = "19BBY" })]);

        return TestApplication.Invoke(() =>
        {
            PersonListViewModel personListViewModel = new(mockPersonProvider, Substitute.For<IDialogService>());
            this.context = new MainWindowContext(new MainScreenViewModel(personListViewModel), "StarWarsDan");
            this.window = new MainWindow { DataContext = this.context };
            this.window.Show();
            return this.window;
        });
    }
}
