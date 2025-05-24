using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using System.Diagnostics.CodeAnalysis;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class EditQuantity
{
    [Parameter] public double Quantity { get; set; }
    [Parameter] public EventCallback<double> QuantityChanged { get; set; }

    private string _text = "";

    protected override void OnParametersSet()
    {
        // show fraction if it fits, else decimal
        _text = QuantityFormatter.Format(Quantity);
    }

    private async Task OnTextChanged(string newText)
    {
        _text = newText;

        if (TryParseFractionOrDecimal(newText.Trim(), out var parsed))
        {
            Quantity = parsed;
            await QuantityChanged.InvokeAsync(parsed);
        }
        else
        {
            // Reset to 0 if invalid value is entered
            await QuantityChanged.InvokeAsync(0);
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