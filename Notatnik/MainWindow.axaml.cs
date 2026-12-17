using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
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

        if (wynik.CzySukces)
        {
            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat(null);
            return;
        }

        OdswiezListeNotatek(Array.Empty<Notatka>());
        UstawKomunikat(wynik.KomunikatBledu);
    }

    private void PrzyciskZapisz_Click(object? sender, RoutedEventArgs e)
    {
        string tytul = (PoleTytulu.Text ?? string.Empty)
            .Replace("\r\n", " ")
            .Replace('\r', ' ')
            .Replace('\n', ' ');
        string tresc = PoleTresci.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(tytul) || string.IsNullOrWhiteSpace(tresc))
        {
            UstawKomunikat("Wpisz tytuł i treść notatki");
            return;
        }

        var nowaNotatka = new Notatka(tytul, tresc, DateTime.Now);
        WynikZapisuNotatki wynik = _magazyn.Zapisz(nowaNotatka);

        if (wynik.CzySukces)
        {
            PoleTytulu.Text = string.Empty;
            PoleTresci.Text = string.Empty;
            OdswiezListeNotatek(wynik.Notatki);
            UstawKomunikat("Zapisano notatkę.");
            return;
        }

        UstawKomunikat(wynik.KomunikatBledu ?? "Nie udało się zapisać notatki.");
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

    private void UstawKomunikat(string? komunikat)
    {
        TekstKomunikatu.Text = komunikat ?? string.Empty;
        TekstKomunikatu.IsVisible = !string.IsNullOrEmpty(TekstKomunikatu.Text);
    }
}
