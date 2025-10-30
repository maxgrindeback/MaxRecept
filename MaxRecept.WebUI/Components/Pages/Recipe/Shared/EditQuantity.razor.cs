using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components.Forms;
using System.Diagnostics.CodeAnalysis;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class EditQuantity : InputBase<double>
{
    protected override string? FormatValueAsString(double value) => QuantityFormatter.Format(value);
    private async Task HandleBlur() => await InvokeAsync(StateHasChanged);

    protected override bool TryParseValueFromString(string? value, [MaybeNullWhen(false)] out double result, [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (TryParseFractionOrDecimal(value ?? "", out var parsedValue))
        {
            result = parsedValue;
            validationErrorMessage = null;
            return true;
        }
        else
        {
            result = 0;
            validationErrorMessage = "Ange en giltlig mängd";
            return false;
        }
    }

    private static bool TryParseFractionOrDecimal(string s, out double result)
    {
        result = 0;
        s = s.Trim();

        // 1) Mixed number: "<whole> <num>/<den>"
        //    e.g. "1 1/2"
        var parts = s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 && parts[1].Contains('/'))
        {
            if (int.TryParse(parts[0], out var whole))
            {
                var frac = parts[1].Split('/');
                if (frac.Length == 2
                 && double.TryParse(frac[0], out var num)
                 && double.TryParse(frac[1], out var den)
                 && den != 0)
                {
                    result = whole + (num / den);
                    return true;
                }
            }
        }

        // 2) Simple fraction: "<num>/<den>"
        if (s.Contains('/') && s.Split('/').Length == 2)
        {
            var frac = s.Split('/');
            if (double.TryParse(frac[0], out var num)
             && double.TryParse(frac[1], out var den)
             && den != 0)
            {
                result = num / den;
                return true;
            }
        }

        // 3) Decimal or integer
        if (double.TryParse(s, out var x))
        {
            result = x;
            return true;
        }

        // Nothing matched
        return false;
    }
}