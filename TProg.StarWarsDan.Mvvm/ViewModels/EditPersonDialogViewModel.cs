// <copyright file="EditPersonDialogViewModel.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.Framework.Mvvm.Api.Dialogs;
using TProg.StarWarsDan.Api;

namespace TProg.StarWarsDan.ViewModels;

/// <summary>
/// ViewModel for the edit person dialog.
/// </summary>
/// <seealso cref="DialogViewModelBase" />
internal sealed class EditPersonDialogViewModel : DialogViewModelBase
{
    /// <summary>
    /// The height shown in the dialog.
    /// </summary>
    private double? personHeight;

    /// <summary>
    /// The birth year shown in the dialog.
    /// </summary>
    private string? birthYear;

    /// <summary>
    /// The gender shown in the dialog.
    /// </summary>
    private Gender gender;

    /// <summary>
    /// The person whose values the dialog shows.
    /// </summary>
    private Person? editedPerson;

    /// <summary>
    /// Initializes a new instance of the <see cref="EditPersonDialogViewModel"/> class.
    /// </summary>
    public EditPersonDialogViewModel() : base("Person bearbeiten")
    {
    }

    /// <summary>
    /// Gets or sets the person to be edited.
    /// </summary>
    public Person? EditedPerson
    {
        get => this.editedPerson;
        set
        {
            if (value != this.editedPerson)
            {
                this.editedPerson = value;

                if (this.editedPerson is not null)
                {
                    this.PersonHeight = this.editedPerson.Height;
                    this.BirthYear = this.editedPerson.BirthYear;
                    this.Gender = this.editedPerson.Gender;
                }

                this.OnPropertyChanged(nameof(this.PersonName));
                this.OnPropertyChanged(nameof(this.PersonMass));
            }
        }
    }

    /// <summary>
    /// Gets the name of the person, or <c>null</c> without a person.
    /// </summary>
    public string? PersonName => this.EditedPerson?.Name;

    /// <summary>
    /// Gets the mass of the person, or <c>null</c> without a person.
    /// </summary>
    public double? PersonMass => this.EditedPerson?.Mass;

    /// <summary>
    /// Gets or sets the height of the person.
    /// </summary>
    public double? PersonHeight
    {
        get => this.personHeight;
        set
        {
            if (this.personHeight != value)
            {
                this.personHeight = value;
                this.OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the birth year of the person.
    /// </summary>
    public string? BirthYear
    {
        get => this.birthYear;
        set
        {
            if (this.birthYear != value)
            {
                this.birthYear = value;
                this.OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the gender of the person.
    /// </summary>
    public Gender Gender
    {
        get => this.gender;
        set
        {
            if (this.gender != value)
            {
                this.gender = value;
                this.OnPropertyChanged();
            }
        }
    }
}
