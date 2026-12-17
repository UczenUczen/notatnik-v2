using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Text;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Jednoznaczny wynik operacji odczytu notatek z pliku.
/// </summary>
public sealed class WynikOdczytuNotatek
{
    private WynikOdczytuNotatek(
        bool czySukces,
        IReadOnlyList<Notatka> notatki,
        string? komunikatBledu,
        bool czyZapisZablokowany)
    {
        CzySukces = czySukces;
        Notatki = notatki;
        KomunikatBledu = komunikatBledu;
        CzyZapisZablokowany = czyZapisZablokowany;
    }

    public bool CzySukces { get; }

    public IReadOnlyList<Notatka> Notatki { get; }

    public string? KomunikatBledu { get; }

    public bool CzyZapisZablokowany { get; }

    public static WynikOdczytuNotatek Sukces(IReadOnlyList<Notatka> notatki, bool czyZapisZablokowany)
        => new(true, notatki, null, czyZapisZablokowany);

    public static WynikOdczytuNotatek Blad(string komunikatBledu)
        => new(false, Array.Empty<Notatka>(), komunikatBledu, true);
}

/// <summary>
/// Odpowiada za odczyt pliku notatki.md z bieżącego katalogu roboczego programu.
/// </summary>
public sealed class MagazynNotatek
{
    public const string NazwaPliku = "notatki.md";

    private static readonly Encoding KodowanieUtf8 =
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public string SciezkaPliku => Path.Combine(Environment.CurrentDirectory, NazwaPliku);

    public bool CzyZapisZablokowany { get; private set; }

    public WynikOdczytuNotatek Wczytaj()
    {
        string sciezka = SciezkaPliku;

        if (!File.Exists(sciezka))
        {
            return WynikOdczytuNotatek.Sukces(Array.Empty<Notatka>(), CzyZapisZablokowany);
        }

        try
        {
            string zawartosc = OdczytajPlikUtf8(sciezka);
            IReadOnlyList<Notatka> notatki = FormatNotatek.Parsuj(zawartosc);
            return WynikOdczytuNotatek.Sukces(notatki, CzyZapisZablokowany);
        }
        catch (FormatNotatekException ex)
        {
            return ZablokujIZwrocBlad(
                $"{ex.Message} Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
        }
        catch (DecoderFallbackException)
        {
            return ZablokujIZwrocBlad(
                "Plik notatki.md zawiera nieprawidłowe kodowanie znaków (wymagane jest UTF-8). " +
                "Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException)
        {
            return ZablokujIZwrocBlad(
                "Brak uprawnień do odczytu pliku notatki.md. " +
                "Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
        }
        catch (FileNotFoundException)
        {
            return WynikOdczytuNotatek.Sukces(Array.Empty<Notatka>(), CzyZapisZablokowany);
        }
        catch (IOException)
        {
            return ZablokujIZwrocBlad(
                "Nie udało się odczytać pliku notatki.md. " +
                "Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
        }
    }

    private static string OdczytajPlikUtf8(string sciezka)
    {
        using var strumien = new FileStream(sciezka, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var czytnik = new StreamReader(strumien, KodowanieUtf8, detectEncodingFromByteOrderMarks: true);
        return czytnik.ReadToEnd();
    }

    private WynikOdczytuNotatek ZablokujIZwrocBlad(string komunikat)
    {
        CzyZapisZablokowany = true;
        return WynikOdczytuNotatek.Blad(komunikat);
    }
}
