// <copyright file="IPersonListViewModel.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.Framework.Mvvm.Api;

namespace TProg.StarWarsDan.Api;

/// <summary>
/// Interface for the person list ViewModel.
/// </summary>
/// <seealso cref="IViewModelBase" />
public interface IPersonListViewModel : IViewModelBase
{
    /// <summary>
    /// Loads the persons the list shows.
    /// </summary>
    /// <returns>A task that completes when the persons are loaded.</returns>
    Task LoadAsync();
}
