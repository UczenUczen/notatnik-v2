using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Sygnalizuje niezgodną z oczekiwanym formatem strukturę pliku notatek.
/// </summary>
public sealed class FormatNotatekException : FormatException
{
    public FormatNotatekException(string message) : base(message)
    {
    }
}

/// <summary>
/// Odpowiada za serializację i parsowanie notatek w formacie Markdown.
/// </summary>
public static class FormatNotatek
{
    private const string FormatDatyCzasu = "yyyy-MM-dd HH:mm";
    private const char Pauza = '\u2014';

    private static readonly Regex WzorzecNaglowka = new(
        @"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) \u2014 (.+)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string Serializuj(IEnumerable<Notatka> notatki)
    {
        ArgumentNullException.ThrowIfNull(notatki);

        var wynik = new StringBuilder();
        bool pierwsza = true;

        foreach (Notatka notatka in notatki)
        {
            ArgumentNullException.ThrowIfNull(notatka);

            if (string.IsNullOrWhiteSpace(notatka.Tytul))
            {
                throw new ArgumentException("Tytuł notatki nie może być pusty.", nameof(notatki));
            }

            if (notatka.Tytul.Contains('\r') || notatka.Tytul.Contains('\n'))
            {
                throw new ArgumentException("Tytuł notatki musi mieścić się w jednej linii.", nameof(notatki));
            }

            List<string> linieTresci = NormalizujLinieTresci(notatka.Tresc);
            if (linieTresci.Count == 0)
            {
                throw new ArgumentException("Treść notatki nie może być pusta.", nameof(notatki));
            }

            if (!pierwsza)
            {
                wynik.AppendLine();
            }

            pierwsza = false;

            DateTime czasLokalny = notatka.DataUtworzenia.Kind == DateTimeKind.Utc
                ? notatka.DataUtworzenia.ToLocalTime()
                : notatka.DataUtworzenia;

            string dataTekst = czasLokalny.ToString(FormatDatyCzasu, CultureInfo.InvariantCulture);
            wynik.Append("## ")
                 .Append(dataTekst)
                 .Append(' ')
                 .Append(Pauza)
                 .Append(' ')
                 .AppendLine(notatka.Tytul);

            foreach (string linia in linieTresci)
            {
                wynik.AppendLine(linia);
            }
        }

        return wynik.ToString();
    }

    public static IReadOnlyList<Notatka> Parsuj(string tekst)
    {
        ArgumentNullException.ThrowIfNull(tekst);

        if (tekst.StartsWith('\uFEFF'))
        {
            tekst = tekst[1..];
        }

        if (string.IsNullOrWhiteSpace(tekst))
        {
            return Array.Empty<Notatka>();
        }

        string znormalizowany = tekst.Replace("\r\n", "\n").Replace('\r', '\n');
        if (znormalizowany.EndsWith('\n'))
        {
            znormalizowany = znormalizowany[..^1];
        }

        string[] linie = znormalizowany.Split('\n');

        var wynik = new List<Notatka>();
        DateTime? aktualnaData = null;
        string? aktualnyTytul = null;
        var linieTresci = new List<string>();

        foreach (string linia in linie)
        {
            if (TryParsujNaglowek(linia, out DateTime nastepnaData, out string nastepnyTytul))
            {
                if (aktualnaData.HasValue)
                {
                    DodajNotatkePrzedKolejna(wynik, aktualnaData.Value, aktualnyTytul!, linieTresci);
                }

                aktualnaData = nastepnaData;
                aktualnyTytul = nastepnyTytul;
                linieTresci.Clear();
            }
            else if (!aktualnaData.HasValue)
            {
                if (!string.IsNullOrWhiteSpace(linia))
                {
                    throw new FormatNotatekException(
                        "Niezgodna struktura pliku: wykryto zawartość przed pierwszym poprawnym nagłówkiem notatki.");
                }
            }
            else
            {
                linieTresci.Add(linia);
            }
        }

        if (aktualnaData.HasValue)
        {
            DodajOstatniaNotatke(wynik, aktualnaData.Value, aktualnyTytul!, linieTresci);
        }

        return wynik;
    }

    private static bool TryParsujNaglowek(string linia, out DateTime dataUtworzenia, out string tytul)
    {
        Match dopasowanie = WzorzecNaglowka.Match(linia);
        if (!dopasowanie.Success)
        {
            dataUtworzenia = default;
            tytul = string.Empty;
            return false;
        }

        string dataTekst = dopasowanie.Groups[1].Value;
        if (!DateTime.TryParseExact(
                dataTekst,
                FormatDatyCzasu,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime sparsowanaData))
        {
            dataUtworzenia = default;
            tytul = string.Empty;
            return false;
        }

        string kandydatTytul = dopasowanie.Groups[2].Value;
        if (string.IsNullOrWhiteSpace(kandydatTytul))
        {
            dataUtworzenia = default;
            tytul = string.Empty;
            return false;
        }

        dataUtworzenia = DateTime.SpecifyKind(sparsowanaData, DateTimeKind.Local);
        tytul = kandydatTytul;
        return true;
    }

    private static void DodajNotatkePrzedKolejna(
        List<Notatka> wynik,
        DateTime dataUtworzenia,
        string tytul,
        List<string> linieTresci)
    {
        int pusteNaKoncu = PoliczPusteLinieNaKoncu(linieTresci);

        if (pusteNaKoncu == linieTresci.Count)
        {
            throw new FormatNotatekException(
                "Niezgodna struktura pliku: notatka o poprawnym nagłówku nie zawiera treści.");
        }

        if (pusteNaKoncu > 1)
        {
            throw new FormatNotatekException(
                "Niezgodna struktura pliku: między notatkami znajduje się więcej niż jedna pusta linia.");
        }

        if (pusteNaKoncu == 0)
        {
            throw new FormatNotatekException(
                "Niezgodna struktura pliku: między kolejnymi notatkami wymagana jest dokładnie jedna pusta linia.");
        }

        string tresc = string.Join(Environment.NewLine, linieTresci.GetRange(0, linieTresci.Count - 1));
        wynik.Add(new Notatka(tytul, tresc, dataUtworzenia));
    }

    private static void DodajOstatniaNotatke(
        List<Notatka> wynik,
        DateTime dataUtworzenia,
        string tytul,
        List<string> linieTresci)
    {
        int pusteNaKoncu = PoliczPusteLinieNaKoncu(linieTresci);
        int liczbaLiniiTresci = linieTresci.Count - pusteNaKoncu;

        if (liczbaLiniiTresci == 0)
        {
            throw new FormatNotatekException(
                "Niezgodna struktura pliku: notatka o poprawnym nagłówku nie zawiera treści.");
        }

        string tresc = string.Join(Environment.NewLine, linieTresci.GetRange(0, liczbaLiniiTresci));
        wynik.Add(new Notatka(tytul, tresc, dataUtworzenia));
    }

    private static int PoliczPusteLinieNaKoncu(List<string> linie)
    {
        int licznik = 0;
        for (int i = linie.Count - 1; i >= 0 && string.IsNullOrWhiteSpace(linie[i]); i--)
        {
            licznik++;
        }

        return licznik;
    }

    private static List<string> NormalizujLinieTresci(string tresc)
    {
        string znormalizowana = tresc.Replace("\r\n", "\n").Replace('\r', '\n');
        var linie = new List<string>(znormalizowana.Split('\n'));

        while (linie.Count > 0 && string.IsNullOrWhiteSpace(linie[^1]))
        {
            linie.RemoveAt(linie.Count - 1);
        }

        return linie;
    }
}
