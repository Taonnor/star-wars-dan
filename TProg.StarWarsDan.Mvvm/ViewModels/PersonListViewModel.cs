// <copyright file="PersonListViewModel.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using System.ComponentModel.Composition;

using TProg.Framework.Mvvm.Api;
using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.Framework.Mvvm.Commands;
using TProg.StarWarsDan.Api;
using TProg.StarWarsDan.Components;
using TProg.StarWarsDan.KeyFigures;

namespace TProg.StarWarsDan.ViewModels;

/// <summary>
/// Represents the ViewModel for the list of persons.
/// </summary>
/// <seealso cref="ViewModelBase" />
/// <seealso cref="IPersonListViewModel" />
[Export(typeof(IPersonListViewModel))]
internal sealed class PersonListViewModel : ViewModelBase, IPersonListViewModel
{
    /// <summary>
    /// The source of the persons.
    /// </summary>
    private readonly IPersonProvider personProvider;

    /// <summary>
    /// The service for dialogs.
    /// </summary>
    private readonly IDialogService dialogService;

    /// <summary>
    /// The disposed flag.
    /// </summary>
    private bool disposed;

    /// <summary>
    /// The person selected in the list.
    /// </summary>
    private IPersonComponent? selectedPerson;

    /// <summary>
    /// The average height of the persons.
    /// </summary>
    private double averagePersonSizes;

    /// <summary>
    /// The average birth year of the persons.
    /// </summary>
    private double averagePersonBirthYears;

    /// <summary>
    /// The ratio of female to male persons.
    /// </summary>
    private string? maleFemaleRatio;

    /// <summary>
    /// The persons shown in the list.
    /// </summary>
    private IReadOnlyList<IPersonComponent> persons = [];

    /// <summary>
    /// The view model of the dialog that edits the selected person.
    /// </summary>
    private readonly EditPersonDialogViewModel editPersonDialogViewModel = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="PersonListViewModel"/> class.
    /// </summary>
    /// <param name="personProvider">The provider for person data.</param>
    /// <param name="dialogService">The service for dialogs.</param>
    [ImportingConstructor]
    public PersonListViewModel(IPersonProvider personProvider, IDialogService dialogService)
    {
        this.personProvider = personProvider;
        this.personProvider.PersonsChanged += this.PersonProvider_PersonsChanged;
        this.PersonProvider_PersonsChanged();

        this.dialogService = dialogService;
    }

    /// <summary>
    /// Gets the command to show the edit person dialog.
    /// </summary>
    public ShowModalDialogUiCommand ShowDialogCommand => new(this.editPersonDialogViewModel, this.OnDialogResult);

    /// <summary>
    /// Gets the list of persons.
    /// </summary>
    public IReadOnlyList<IPersonComponent> Persons
    {
        get => this.persons;
        private set
        {
            if (value != this.persons)
            {
                this.persons = value;
                this.OnPropertyChanged();

                this.UpdatePersonCalculations();
            }
        }
    }

    /// <summary>
    /// Gets or sets the selected person.
    /// </summary>
    public IPersonComponent? SelectedPerson
    {
        get => this.selectedPerson;
        set
        {
            if (this.selectedPerson != value)
            {
                this.selectedPerson = value;
                this.editPersonDialogViewModel.EditedPerson = this.selectedPerson?.Person;

                this.OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets the average height of the persons.
    /// </summary>
    public double AveragePersonSizes
    {
        get => this.averagePersonSizes;
        private set
        {
            if (this.averagePersonSizes != value)
            {
                this.averagePersonSizes = value;
                this.OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets the average birth year of the persons.
    /// </summary>
    public double AveragePersonBirthYears
    {
        get => this.averagePersonBirthYears;
        private set
        {
            if (this.averagePersonBirthYears != value)
            {
                this.averagePersonBirthYears = value;
                this.OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets the ratio of female to male persons.
    /// </summary>
    public string? MaleFemaleRatio
    {
        get => this.maleFemaleRatio;
        private set
        {
            if (this.maleFemaleRatio != value)
            {
                this.maleFemaleRatio = value;
                this.OnPropertyChanged();
            }
        }
    }

    /// <inheritdoc cref="IPersonListViewModel.LoadAsync"/>
    /// <remarks>The list is updated through <see cref="IPersonProvider.PersonsChanged"/>.</remarks>
    public Task LoadAsync() => this.personProvider.LoadAsync();

    /// <summary>
    /// Releases the resources used by the <see cref="PersonListViewModel"/> class.
    /// </summary>
    /// <param name="disposing">A value indicating whether managed resources should be released.</param>
    protected override void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.personProvider.PersonsChanged -= this.PersonProvider_PersonsChanged;
                this.editPersonDialogViewModel.Dispose();
            }

            this.disposed = true;
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Writes the values of the dialog into the selected person if the user accepted them.
    /// </summary>
    /// <param name="dialogResult">How the user closed the dialog.</param>
    private void OnDialogResult(DialogResult dialogResult)
    {
        if (this.SelectedPerson == null)
        {
            return;
        }

        if (dialogResult == DialogResult.Accepted)
        {
            this.SelectedPerson.Person.Height = this.editPersonDialogViewModel.PersonHeight ?? 0;
            this.SelectedPerson.Person.BirthYear = this.editPersonDialogViewModel.BirthYear ?? string.Empty;
            this.SelectedPerson.Person.Gender = this.editPersonDialogViewModel.Gender;

            this.UpdatePersonCalculations();
        }
    }

    /// <summary>
    /// Calculates the key figures of the list; without persons they stay as they are.
    /// </summary>
    private void UpdatePersonCalculations()
    {
        if (this.Persons.Count != 0)
        {
            List<Person> shownPersons = [.. this.Persons.Select(component => component.Person)];

            this.AveragePersonSizes = PersonKeyFigures.AverageHeight(shownPersons);
            this.AveragePersonBirthYears = PersonKeyFigures.AverageBirthYearBeforeYavin(shownPersons) ?? 0;

            (int female, int male) = PersonKeyFigures.FemaleMaleRatio(shownPersons);
            this.MaleFemaleRatio = $"{female}:{male}";
        }
    }

    /// <summary>
    /// Handles the <see cref="IPersonProvider.PersonsChanged"/> event of the person provider: takes over its persons.
    /// </summary>
    private void PersonProvider_PersonsChanged() => this.Persons = [.. this.personProvider.Persons.Select(person => new PersonComponent(person))];
}
