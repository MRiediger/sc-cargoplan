namespace CargoPlan.Core.Text;

/// <summary>
/// Levenshtein distance: insertions, deletions and substitutions, one row at a time. Misspelt settings sections (K1 of
/// the T14.3a approval) and places a scan misread by one letter ("Port Tressiler", B23, D140) use it.
/// </summary>
public static class EditDistance
{
    public static int Of(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (var i = 1; i <= a.Length; i++)
        {
            var diagonal = row[0];
            row[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }

        return row[b.Length];
    }
}
