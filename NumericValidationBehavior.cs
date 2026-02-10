// ============================================================================
// LEKCJA: Podstawowa walidacja danych
// Plik: NumericValidationBehavior.cs — Behavior<Entry> do walidacji liczb
// ============================================================================
//
// >>> Sekcja 4.2: .NET MAUI Behaviors (Behavior<T>)
//
// Przykład behavior sprawdzającego, czy wpisany tekst jest liczbą.
// Jeśli nie — kolor tekstu zmienia się na czerwony.
//
// ============================================================================

namespace ValidateDemo.NumericValidationBehavior;

/// <summary>
/// Behavior walidujący, czy wpisany tekst jest poprawną liczbą.
/// >>> Sekcja 4.1–4.2: Behaviors do walidacji
/// </summary>
public class NumericValidationBehavior : Behavior<Entry>
{
    // >>> Sekcja 4.2 — OnAttachedTo: rejestracja zdarzeń
    protected override void OnAttachedTo(Entry bindable)
    {
        base.OnAttachedTo(bindable);
        bindable.TextChanged += OnEntryTextChanged;
    }

    // >>> Sekcja 4.2 — OnDetachingFrom: sprzątanie
    protected override void OnDetachingFrom(Entry bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.TextChanged -= OnEntryTextChanged;
    }

    private void OnEntryTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;

        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            entry.TextColor = Colors.Black;
            return;
        }

        // double.TryParse sprawdza czy tekst to poprawna liczba
        bool isValid = double.TryParse(e.NewTextValue, out _);

        // >>> Sekcja 5.1 — wizualny feedback kolorem
        entry.TextColor = isValid ? Colors.Black : Colors.Red;
    }
}
