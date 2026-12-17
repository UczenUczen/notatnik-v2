using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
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
            var elementy = new List<ElementNotatki>(wynik.Notatki.Count);
            foreach (Notatka notatka in wynik.Notatki)
            {
                elementy.Add(new ElementNotatki(notatka));
            }

            ListaNotatek.ItemsSource = elementy;
            TekstKomunikatu.Text = string.Empty;
            TekstKomunikatu.IsVisible = false;
            return;
        }

        ListaNotatek.ItemsSource = Array.Empty<ElementNotatki>();
        TekstKomunikatu.Text = wynik.KomunikatBledu ?? string.Empty;
        TekstKomunikatu.IsVisible = !string.IsNullOrEmpty(TekstKomunikatu.Text);
    }
}
