// <copyright file="MainScreenViewModelTests.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using NSubstitute;

using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.ViewModels;

namespace TProg.StarWarsDan.Mvvm.Test.Mvvm.ViewModels;

#pragma warning disable CS8602 // Dereferenzierung eines möglichen Nullverweises.

/// <summary>
/// Tests for <see cref="MainScreenViewModel"/>.
/// </summary>
[TestFixture]
public class MainScreenViewModelTests
{
    /// <summary>
    /// The view model of the person list.
    /// </summary>
    private IPersonListViewModel? mockPersonListViewModel;

    /// <summary>
    /// Creates the test doubles.
    /// </summary>
    [SetUp]
    public void TestInitialize() => this.mockPersonListViewModel = Substitute.For<IPersonListViewModel>();

    /// <summary>
    /// Disposes the test doubles.
    /// </summary>
    [TearDown]
    public void TestTeardown() => this.mockPersonListViewModel?.Dispose();

    /// <summary>
    /// The main screen shows the person list it was given.
    /// </summary>
    [Test]
    public void TestPersonListViewModel()
    {
        // Arrange
        using MainScreenViewModel testObject = this.CreateMainScreenViewModel();

        // Act
        IPersonListViewModel result = testObject.PersonListViewModel;

        // Assert
        Assert.That(result, Is.EqualTo(this.mockPersonListViewModel));
    }

    /// <summary>
    /// Disposing the main screen disposes the person list.
    /// </summary>
    [Test]
    public void TestDispose()
    {
        // Arrange
        MainScreenViewModel testObject = this.CreateMainScreenViewModel();

        // Act
        testObject.Dispose();

        // Assert
        this.mockPersonListViewModel.Received(1).Dispose();
    }

    /// <summary>
    /// Loading the main screen loads the person list.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Test]
    public async Task TestLoadAsync()
    {
        // Arrange
        using MainScreenViewModel testObject = this.CreateMainScreenViewModel();

        // Act
        await testObject.LoadAsync();

        // Assert
        await this.mockPersonListViewModel.Received(1).LoadAsync();
    }

    /// <summary>
    /// Creates the object under test.
    /// </summary>
    /// <returns>A new <see cref="MainScreenViewModel"/>.</returns>
    private MainScreenViewModel CreateMainScreenViewModel() => new(this.mockPersonListViewModel!);
}

#pragma warning restore CS8602 // Dereferenzierung eines möglichen Nullverweises.
