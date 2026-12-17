using System;

namespace Notatnik.Models;

/// <summary>
/// Reprezentuje pojedynczą notatkę użytkownika.
/// </summary>
public sealed class Notatka
{
    public Notatka(string tytul, string tresc, DateTime dataUtworzenia)
    {
        ArgumentNullException.ThrowIfNull(tytul);
        ArgumentNullException.ThrowIfNull(tresc);

        Tytul = tytul;
        Tresc = tresc;
        DataUtworzenia = dataUtworzenia.Kind == DateTimeKind.Utc
            ? dataUtworzenia.ToLocalTime()
            : DateTime.SpecifyKind(dataUtworzenia, DateTimeKind.Local);
    }

    public string Tytul { get; }

    public string Tresc { get; }

    public DateTime DataUtworzenia { get; }
}
