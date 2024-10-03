using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class UnitViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enhetsnamn är ett krav")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public double ConversionFactor { get; set; }

    [Required(ErrorMessage = "Enhetstyp är ett krav")]
    public UnitType Type { get; set; }

    private AutocompleteOption _selectedOption;

    public AutocompleteOption SelectedOption
    {
        get => _selectedOption ??= new AutocompleteOption(Id.ToString(), Name);
        set
        {
            if (value != null)
            {
                Id = int.Parse(value.Id);
                Name = value.Label;
                _selectedOption = value;
            }
        }
    }
}