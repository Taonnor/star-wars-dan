// <copyright file="MainScreenViewModel.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;

using TProg.Framework.Mvvm.Api;
using TProg.StarWarsDan.Api;

namespace TProg.StarWarsDan.ViewModels;

/// <summary>
/// Represents the view model for the main screen.
/// </summary>
/// <seealso cref="ViewModelBase" />
/// <remarks>
/// Initializes a new instance of the <see cref="MainScreenViewModel" /> class.
/// </remarks>
/// <param name="personListViewModel">The person list view model.</param>
[Export(typeof(MainScreenViewModel))]
[method: ImportingConstructor]
internal sealed class MainScreenViewModel(IPersonListViewModel personListViewModel) : ViewModelBase
{
    /// <summary>
    /// The disposed flag.
    /// </summary>
    private bool disposed;

    /// <summary>
    /// Gets the person list view model.
    /// </summary>
    public IPersonListViewModel PersonListViewModel { get; } = personListViewModel;

    /// <summary>
    /// Loads the data the main screen shows.
    /// </summary>
    /// <returns>A task that completes when the data is loaded.</returns>
    public Task LoadAsync() => this.PersonListViewModel.LoadAsync();

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
    /// unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.PersonListViewModel.Dispose();
            }

            this.disposed = true;
            base.Dispose(disposing);
        }
    }
}
