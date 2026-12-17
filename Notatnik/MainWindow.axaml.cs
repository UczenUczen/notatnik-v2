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
    private IReadOnlyList<Notatka> _aktualneNotatki = Array.Empty<Notatka>();
    private int? _indeksEdytowanejNotatki;

    public MainWindow()
    {
        InitializeComponent();
        PrzyciskZapisz.Click += PrzyciskZapisz_Click;
        PrzyciskAnuluj.Click += PrzyciskAnuluj_Click;
        PrzyciskEdytuj.Click += PrzyciskEdytuj_Click;
        PrzyciskUsun.Click += PrzyciskUsun_Click;
        ListaNotatek.SelectionChanged += ListaNotatek_SelectionChanged;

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
            ZaktualizujStanPrzyciskow();
            return;
        }

        OdswiezListeNotatek(Array.Empty<Notatka>());
        UstawKomunikat(
            wynik.KomunikatBledu ?? "Nie udało się odczytać pliku notatki.md. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.",
            czyBlad: true);
        ZaktualizujStanPrzyciskow();
    }

    private void ListaNotatek_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ZaktualizujStanPrzyciskow();
    }

    private void PrzyciskEdytuj_Click(object? sender, RoutedEventArgs e)
    {
        if (_magazyn.CzyZapisZablokowany)
        {
            ZaktualizujStanPrzyciskow();
            return;
        }

        int indeks = ListaNotatek.SelectedIndex;
        if (indeks < 0 || indeks >= _aktualneNotatki.Count)
        {
            return;
        }

        Notatka wybrana = _aktualneNotatki[indeks];
        _indeksEdytowanejNotatki = indeks;
        PoleTytulu.Text = wybrana.Tytul;
        PoleTresci.Text = wybrana.Tresc;
        UstawKomunikat(null, czyBlad: false);
        ZaktualizujStanPrzyciskow();
    }

    private void PrzyciskAnuluj_Click(object? sender, RoutedEventArgs e)
    {
        WyjdzZTrybuEdycji();
        UstawKomunikat(null, czyBlad: false);
        ZaktualizujStanPrzyciskow();
    }

    private void PrzyciskUsun_Click(object? sender, RoutedEventArgs e)
    {
        if (_magazyn.CzyZapisZablokowany)
        {
            ZaktualizujStanPrzyciskow();
            return;
        }

        int indeks = ListaNotatek.SelectedIndex;
        if (indeks < 0 || indeks >= _aktualneNotatki.Count)
        {
            return;
        }

        WynikZapisuNotatki wynik = _magazyn.Usun(indeks);

        if (wynik.CzySukces)
        {
            if (_indeksEdytowanejNotatki.HasValue)
            {
                if (_indeksEdytowanejNotatki.Value == indeks)
                {
                    WyjdzZTrybuEdycji();
                }
                else if (_indeksEdytowanejNotatki.Value > indeks)
                {
                    _indeksEdytowanejNotatki = _indeksEdytowanejNotatki.Value - 1;
                }
            }

            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat("Usunięto notatkę.", czyBlad: false);
            ZaktualizujStanPrzyciskow();
            return;
        }

        UstawKomunikat(
            wynik.KomunikatBledu ?? "Nie udało się usunąć notatki. Dotychczasowe notatki pozostały nienaruszone.",
            czyBlad: true);
        ZaktualizujStanPrzyciskow();
    }

    private void PrzyciskZapisz_Click(object? sender, RoutedEventArgs e)
    {
        if (_magazyn.CzyZapisZablokowany)
        {
            ZaktualizujStanPrzyciskow();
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

        bool czyEdycja = _indeksEdytowanejNotatki.HasValue;
        WynikZapisuNotatki wynik = czyEdycja
            ? _magazyn.Aktualizuj(_indeksEdytowanejNotatki!.Value, tytul, tresc)
            : _magazyn.Zapisz(new Notatka(tytul, tresc, DateTime.Now));

        if (wynik.CzySukces)
        {
            WyjdzZTrybuEdycji();
            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat(czyEdycja ? "Zapisano zmiany." : "Zapisano notatkę.", czyBlad: false);
            ZaktualizujStanPrzyciskow();
            return;
        }

        UstawKomunikat(
            wynik.KomunikatBledu ?? "Nie udało się zapisać notatki. Dotychczasowe notatki pozostały nienaruszone.",
            czyBlad: true);
        ZaktualizujStanPrzyciskow();
    }

    private void WyjdzZTrybuEdycji()
    {
        _indeksEdytowanejNotatki = null;
        PoleTytulu.Text = string.Empty;
        PoleTresci.Text = string.Empty;
    }

    private void OdswiezListeNotatek(IReadOnlyList<Notatka> notatki)
    {
        _aktualneNotatki = notatki;
        var elementy = new List<ElementNotatki>(notatki.Count);
        foreach (Notatka notatka in notatki)
        {
            elementy.Add(new ElementNotatki(notatka));
        }

        ListaNotatek.ItemsSource = elementy;
        ListaNotatek.SelectedIndex = -1;
    }

    private void ZaktualizujStanPrzyciskow()
    {
        bool zablokowany = _magazyn.CzyZapisZablokowany;
        bool maWybranaNotatke = ListaNotatek.SelectedIndex >= 0 && ListaNotatek.SelectedIndex < _aktualneNotatki.Count;

        PrzyciskZapisz.IsEnabled = !zablokowany;
        PrzyciskEdytuj.IsEnabled = !zablokowany && maWybranaNotatke;
        PrzyciskUsun.IsEnabled = !zablokowany && maWybranaNotatke;
        PrzyciskAnuluj.IsVisible = _indeksEdytowanejNotatki.HasValue;
        PrzyciskAnuluj.IsEnabled = !zablokowany && _indeksEdytowanejNotatki.HasValue;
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
