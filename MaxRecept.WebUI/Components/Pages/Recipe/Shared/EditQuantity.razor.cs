using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;


    public partial class EditQuantity : ComponentBase
    {

        private string _text = "";

        /// <summary>
        /// The current numeric quantity. Two-way bind this.
        /// </summary>
        [Parameter] public double Quantity { get; set; }

        /// <summary>
        /// Fired whenever the user’s textual input parses to a valid double.
        /// </summary>
        [Parameter] public EventCallback<double> QuantityChanged { get; set; }

    protected override void OnParametersSet()
    {
        // show fraction if it fits, else decimal
        _text = FormatQuantity(Quantity);
    }

    private async Task OnTextChanged(string newText)
    {
        _text = newText;

        // only push back *if* it parses
        if (TryParseFractionOrDecimal(newText.Trim(), out var parsed))
        {
            Quantity = parsed;
            await QuantityChanged.InvokeAsync(parsed);
        }
        // if it *doesn't* parse, we simply leave the text intact
        // and you could show validation feedback later
    }

    private bool TryParseFractionOrDecimal(string s, out double result)
    {
        result = 0;
        if (s.Contains('/') && s.Split('/').Length == 2)
        {
            var p = s.Split('/');
            if (double.TryParse(p[0], out var num)
             && double.TryParse(p[1], out var den)
             && den != 0)
            {
                result = num / den;
                return true;
            }
        }
        else if (double.TryParse(s, out var x))
        {
            result = x;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Given a positive value, tries to find integers p/q with q ≤ maxDenominator
    /// such that |value − (p/q)| ≤ tolerance. 
    /// Returns true if found, with p and q set. 
    /// </summary>
    private bool TryDoubleToFraction(double value, int maxDenominator, double tolerance,
                                     out int numerator, out int denominator)
    {
        numerator = 0;
        denominator = 1;
        var bestError = double.MaxValue;

        // only makes sense for > 0
        if (value <= 0) return false;

        // brute-force search (maxDenominator is small—say 8 or 16)
        for (int q = 1; q <= maxDenominator; q++)
        {
            var p = (int)Math.Round(value * q);
            var candidate = (double)p / q;
            var err = Math.Abs(candidate - value);
            if (err < bestError)
            {
                bestError = err;
                numerator = p;
                denominator = q;
                if (err <= tolerance) break;
            }
        }

        return bestError <= tolerance;
    }

    /// <summary>
    /// Formats a quantity: if it’s close to a simple fraction (denominator ≤ 8
    /// and error ≤ 0.01), write “p/q”, otherwise round to two decimals.
    /// </summary>
    private string FormatQuantity(double value)
    {
        // Try to find p/q ≈ value with q ≤ 8
        if (TryDoubleToFraction(value, maxDenominator: 10, tolerance: 0.01,
                                out var p, out var q)
         && q > 1)    // <-- only fractions with denominator > 1
        {
            // reduce p/q
            var g = GreatestCommonDivisor(p, q);
            p /= g;
            q /= g;
            return $"{p}/{q}";
        }

        // otherwise show as normal decimal (two decimals max)
        return value.ToString("#0.##");
    }
    private static int GreatestCommonDivisor(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }
}