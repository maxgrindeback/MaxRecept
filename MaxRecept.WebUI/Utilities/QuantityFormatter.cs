namespace MaxRecept.WebUI.Utilities;

public static class QuantityFormatter
{
    public static (int Numerator, int Denominator)? ToFraction(
        double value,
        int maxDenominator = 8, // Seems to break above 10. 1/12 becomes 1/11
        double tolerance = 0.01)
    {
        if (value <= 0) return null;
        int bestNum = 0, bestDen = 1;
        double bestErr = double.MaxValue;

        for (int q = 1; q <= maxDenominator; q++)
        {
            int p = (int)System.Math.Round(value * q);
            double err = System.Math.Abs((double)p / q - value);
            if (err < bestErr)
            {
                bestErr = err;
                bestNum = p;
                bestDen = q;
                if (err <= tolerance) break;
            }
        }

        if (bestErr <= tolerance && bestDen > 1)
        {
            int g = Gcd(bestNum, bestDen);
            return (bestNum / g, bestDen / g);
        }
        return null;
    }

    public static string Format(double value)
    {
        // Handle negatives
        if (value < 0)
            return "-" + Format(-value);

        // Whole and fractional parts
        var whole = (int)System.Math.Floor(value);
        var fracPart = value - whole;

        // If there’s a non-zero fractional part, try converting it
        if (fracPart > 0)
        {
            var f = ToFraction(fracPart);
            if (f != null)
            {
                var p = f.Value.Numerator;
                var q = f.Value.Denominator;

                // If q>1, we have a "true" fraction
                if (q > 1)
                {
                    // Mixed number?
                    if (whole > 0)
                        // e.g. "2 ¹⁄₃"
                        return $"{whole} {ComposeUnicodeFraction(p, q)}";
                    else
                        // e.g. "¹⁄₃"
                        return ComposeUnicodeFraction(p, q);
                }
            }
        }
        else if (whole > 0 && fracPart == 0)
        {
            // exact integer
            return whole.ToString();
        }

        // Fallback to a two-decimal decimal ("0.75", "2.50", etc.)
        return value.ToString("#0.##");
    }

    private static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }
        return a;
    }

    /// <summary>
    /// Returns a unicode‐composed fraction like "²⁄₃" for 2/3.
    /// </summary>
    private static string ComposeUnicodeFraction(int p, int q)
    {
        // Convert numerator to superscript string
        var num = string.Concat(
            p.ToString()
             .Select(d => Superscript.TryGetValue(d, out var s) ? s : d)
        );

        // Convert denominator to subscript string
        var den = string.Concat(
            q.ToString()
             .Select(d => Subscript.TryGetValue(d, out var s) ? s : d)
        );

        // FRACTION SLASH is U+2044
        return $"{num}⁄{den}";
    }

    private static readonly Dictionary<char, char> Superscript = new()
    {
        ['0'] = '⁰',
        ['1'] = '¹',
        ['2'] = '²',
        ['3'] = '³',
        ['4'] = '⁴',
        ['5'] = '⁵',
        ['6'] = '⁶',
        ['7'] = '⁷',
        ['8'] = '⁸',
        ['9'] = '⁹'
    };

    private static readonly Dictionary<char, char> Subscript = new()
    {
        ['0'] = '₀',
        ['1'] = '₁',
        ['2'] = '₂',
        ['3'] = '₃',
        ['4'] = '₄',
        ['5'] = '₅',
        ['6'] = '₆',
        ['7'] = '₇',
        ['8'] = '₈',
        ['9'] = '₉'
    };
}
