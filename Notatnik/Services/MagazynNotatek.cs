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
/// Jednoznaczny wynik operacji zapisu nowej notatki do pliku.
/// </summary>
public sealed class WynikZapisuNotatki
{
    private WynikZapisuNotatki(
        bool czySukces,
        IReadOnlyList<Notatka> notatki,
        string? komunikatBledu)
    {
        CzySukces = czySukces;
        Notatki = notatki;
        KomunikatBledu = komunikatBledu;
    }

    public bool CzySukces { get; }

    public IReadOnlyList<Notatka> Notatki { get; }

    public string? KomunikatBledu { get; }

    public static WynikZapisuNotatki Sukces(IReadOnlyList<Notatka> notatki)
        => new(true, notatki, null);

    public static WynikZapisuNotatki Blad(string komunikatBledu)
        => new(false, Array.Empty<Notatka>(), komunikatBledu);
}

/// <summary>
/// Odpowiada za odczyt i bezpieczny zapis pliku notatki.md z bieżącego katalogu roboczego programu.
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

    public WynikZapisuNotatki Zapisz(Notatka nowaNotatka)
    {
        ArgumentNullException.ThrowIfNull(nowaNotatka);

        return ZmodyfikujIZapisz(dotychczasoweNotatki =>
        {
            var nowaLista = new List<Notatka>(dotychczasoweNotatki.Count + 1)
            {
                nowaNotatka
            };
            nowaLista.AddRange(dotychczasoweNotatki);
            return nowaLista;
        });
    }

    public WynikZapisuNotatki Aktualizuj(int indeks, string nowyTytul, string nowaTresc)
    {
        ArgumentNullException.ThrowIfNull(nowyTytul);
        ArgumentNullException.ThrowIfNull(nowaTresc);

        return ZmodyfikujIZapisz(dotychczasoweNotatki =>
        {
            if (indeks < 0 || indeks >= dotychczasoweNotatki.Count)
            {
                throw new InvalidOperationException("Wybrana notatka nie istnieje już w pliku notatki.md.");
            }

            var nowaLista = new List<Notatka>(dotychczasoweNotatki);
            Notatka istniejaca = nowaLista[indeks];
            nowaLista[indeks] = new Notatka(nowyTytul, nowaTresc, istniejaca.DataUtworzenia);
            return nowaLista;
        });
    }

    public WynikZapisuNotatki Usun(int indeks)
    {
        return ZmodyfikujIZapisz(dotychczasoweNotatki =>
        {
            if (indeks < 0 || indeks >= dotychczasoweNotatki.Count)
            {
                throw new InvalidOperationException("Wybrana notatka nie istnieje już w pliku notatki.md.");
            }

            var nowaLista = new List<Notatka>(dotychczasoweNotatki);
            nowaLista.RemoveAt(indeks);
            return nowaLista;
        });
    }

    private WynikZapisuNotatki ZmodyfikujIZapisz(Func<IReadOnlyList<Notatka>, List<Notatka>> budujListe)
    {
        if (CzyZapisZablokowany)
        {
            return WynikZapisuNotatki.Blad(
                "Zapis zmian jest zablokowany z powodu błędu odczytu pliku notatki.md. " +
                "Napraw plik i uruchom program ponownie.");
        }

        string sciezka = SciezkaPliku;
        IReadOnlyList<Notatka> dotychczasoweNotatki;

        if (!File.Exists(sciezka))
        {
            dotychczasoweNotatki = Array.Empty<Notatka>();
        }
        else
        {
            try
            {
                string zawartosc = OdczytajPlikUtf8(sciezka);
                dotychczasoweNotatki = FormatNotatek.Parsuj(zawartosc);
            }
            catch (FormatNotatekException ex)
            {
                CzyZapisZablokowany = true;
                return WynikZapisuNotatki.Blad(
                    $"{ex.Message} Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
            }
            catch (DecoderFallbackException)
            {
                CzyZapisZablokowany = true;
                return WynikZapisuNotatki.Blad(
                    "Plik notatki.md zawiera nieprawidłowe kodowanie znaków (wymagane jest UTF-8). " +
                    "Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.");
            }
            catch (FileNotFoundException)
            {
                dotychczasoweNotatki = Array.Empty<Notatka>();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException)
            {
                return WynikZapisuNotatki.Blad(
                    "Brak uprawnień do dostępu do pliku notatki.md. " +
                    "Dotychczasowe notatki pozostały nienaruszone.");
            }
            catch (IOException)
            {
                return WynikZapisuNotatki.Blad(
                    "Plik notatki.md jest zablokowany przez inny program lub niedostępny. " +
                    "Dotychczasowe notatki pozostały nienaruszone.");
            }
        }

        List<Notatka> nowaLista;
        try
        {
            nowaLista = budujListe(dotychczasoweNotatki);
        }
        catch (InvalidOperationException ex)
        {
            return WynikZapisuNotatki.Blad(ex.Message);
        }

        string nowaZawartosc = FormatNotatek.Serializuj(nowaLista);

        try
        {
            ZapiszBezpieczniePrzezPlikTymczasowy(sciezka, nowaZawartosc);
            return WynikZapisuNotatki.Sukces(nowaLista);
        }
        catch (EncoderFallbackException)
        {
            return WynikZapisuNotatki.Blad(
                "Nie udało się zakodować notatki w formacie UTF-8. " +
                "Dotychczasowe notatki pozostały nienaruszone.");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException)
        {
            return WynikZapisuNotatki.Blad(
                "Brak uprawnień do zapisu pliku notatki.md. " +
                "Dotychczasowe notatki pozostały nienaruszone.");
        }
        catch (IOException)
        {
            return WynikZapisuNotatki.Blad(
                "Nie udało się zapisać pliku notatki.md — plik może być zablokowany przez inny program lub wystąpił błąd dysku. " +
                "Dotychczasowe notatki pozostały nienaruszone.");
        }
    }

    private static string OdczytajPlikUtf8(string sciezka)
    {
        using var strumien = new FileStream(sciezka, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var czytnik = new StreamReader(strumien, KodowanieUtf8, detectEncodingFromByteOrderMarks: true);
        return czytnik.ReadToEnd();
    }

    private static void ZapiszBezpieczniePrzezPlikTymczasowy(string sciezkaDocelowa, string zawartosc)
    {
        string katalog = Path.GetDirectoryName(sciezkaDocelowa) ?? Environment.CurrentDirectory;
        string plikTymczasowy = Path.Combine(katalog, $".notatki.{Guid.NewGuid():N}.tmp");

        try
        {
            using (var strumien = new FileStream(plikTymczasowy, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var pisarz = new StreamWriter(strumien, KodowanieUtf8))
            {
                pisarz.Write(zawartosc);
                pisarz.Flush();
                strumien.Flush(flushToDisk: true);
            }

            File.Move(plikTymczasowy, sciezkaDocelowa, overwrite: true);
        }
        finally
        {
            UsunPlikTymczasowyBezpiecznie(plikTymczasowy);
        }
    }

    private static void UsunPlikTymczasowyBezpiecznie(string plikTymczasowy)
    {
        try
        {
            if (File.Exists(plikTymczasowy))
            {
                File.Delete(plikTymczasowy);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        catch (SecurityException)
        {
        }
    }

    private WynikOdczytuNotatek ZablokujIZwrocBlad(string komunikat)
    {
        CzyZapisZablokowany = true;
        return WynikOdczytuNotatek.Blad(komunikat);
    }
}
