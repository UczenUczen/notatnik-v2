using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik;

public sealed class ElementNotatki
{
    public ElementNotatki(Notatka notatka)
    {
        ArgumentNullException.ThrowIfNull(notatka);

        Tytul = notatka.Tytul;
        CzasUtworzenia = notatka.DataUtworzenia.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        Tresc = notatka.Tresc;
    }

    public string Tytul { get; }

    public string CzasUtworzenia { get; }

    public string Tresc { get; }
}

public partial class MainWindow : Window
{
    private static readonly IBrush TloBledu = SolidColorBrush.Parse("#1FD32F2F");
    private static readonly IBrush RamkaBledu = SolidColorBrush.Parse("#D32F2F");
    private static readonly IBrush TloSukcesu = SolidColorBrush.Parse("#1F2E7D32");
    private static readonly IBrush RamkaSukcesu = SolidColorBrush.Parse("#2E7D32");

    private readonly MagazynNotatek _magazyn = new();

    public MainWindow()
    {
        InitializeComponent();
        PrzyciskZapisz.Click += PrzyciskZapisz_Click;

        if (!Design.IsDesignMode)
        {
            WczytajNotatkiPrzyStarcie();
        }
    }

    private void WczytajNotatkiPrzyStarcie()
    {
        WynikOdczytuNotatek wynik = _magazyn.Wczytaj();

        if (wynik.CzySukces && !wynik.CzyZapisZablokowany && !_magazyn.CzyZapisZablokowany)
        {
            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat(null, czyBlad: false);
            PrzyciskZapisz.IsEnabled = true;
            return;
        }

        OdswiezListeNotatek(Array.Empty<Notatka>());
        UstawKomunikat(
            wynik.KomunikatBledu ?? "Nie udało się odczytać pliku notatki.md. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.",
            czyBlad: true);
        PrzyciskZapisz.IsEnabled = false;
    }

    private void PrzyciskZapisz_Click(object? sender, RoutedEventArgs e)
    {
        if (_magazyn.CzyZapisZablokowany)
        {
            PrzyciskZapisz.IsEnabled = false;
            return;
        }

        string tytul = (PoleTytulu.Text ?? string.Empty)
            .Replace("\r\n", " ")
            .Replace('\r', ' ')
            .Replace('\n', ' ');
        string tresc = PoleTresci.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(tytul) || string.IsNullOrWhiteSpace(tresc))
        {
            UstawKomunikat("Wpisz tytuł i treść notatki", czyBlad: true);
            return;
        }

        var nowaNotatka = new Notatka(tytul, tresc, DateTime.Now);
        WynikZapisuNotatki wynik = _magazyn.Zapisz(nowaNotatka);

        if (wynik.CzySukces)
        {
            PoleTytulu.Text = string.Empty;
            PoleTresci.Text = string.Empty;
            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat("Zapisano notatkę.", czyBlad: false);
            return;
        }

        UstawKomunikat(
            wynik.KomunikatBledu ?? "Nie udało się zapisać notatki. Dotychczasowe notatki pozostały nienaruszone.",
            czyBlad: true);

        if (_magazyn.CzyZapisZablokowany)
        {
            PrzyciskZapisz.IsEnabled = false;
        }
    }

    private void OdswiezListeNotatek(IReadOnlyList<Notatka> notatki)
    {
        var elementy = new List<ElementNotatki>(notatki.Count);
        foreach (Notatka notatka in notatki)
        {
            elementy.Add(new ElementNotatki(notatka));
        }

        ListaNotatek.ItemsSource = elementy;
    }

    private void UstawKomunikat(string? komunikat, bool czyBlad)
    {
        if (string.IsNullOrEmpty(komunikat))
        {
            TekstKomunikatu.Text = string.Empty;
            ObszarKomunikatu.IsVisible = false;
            return;
        }

        TekstKomunikatu.Text = komunikat;
        ObszarKomunikatu.Background = czyBlad ? TloBledu : TloSukcesu;
        ObszarKomunikatu.BorderBrush = czyBlad ? RamkaBledu : RamkaSukcesu;
        ObszarKomunikatu.IsVisible = true;
    }
}
