// ============================================================================
// LEKCJA: Podstawowa walidacja danych
// Plik: EmailValidationBehavior.cs — Behavior<Entry> do walidacji email
// ============================================================================
//
// >>> Sekcja 4.2–4.3: .NET MAUI Behaviors (Behavior<T>)
//
// Behavior<T> to klasa bazowa do tworzenia zachowań dołączanych do kontrolek.
// Behavior pozwala dodać logikę walidacji bez tworzenia podklas kontrolek.
//
// Proces tworzenia:
//   1. Dziedziczymy po Behavior<Entry>
//   2. Nadpisujemy OnAttachedTo — rejestrujemy zdarzenia
//   3. Nadpisujemy OnDetachingFrom — wyrejestrowujemy zdarzenia
//   4. Implementujemy logikę walidacji
//
// UŻYCIE W XAML:
//   <Entry Placeholder="Email">
//       <Entry.Behaviors>
//           <local:EmailValidationBehavior />
//       </Entry.Behaviors>
//   </Entry>
//
// ============================================================================

namespace ValidateDemo.ValidationBehaviors;

/// <summary>
/// Behavior walidujący format adresu email w kontrolce Entry.
/// >>> Sekcja 4.3: Tworzenie własnego behavior
///
/// Gdy tekst jest poprawnym emailem — TextColor = Black.
/// Gdy tekst jest niepoprawny — TextColor = Red.
/// Gdy pole jest puste — TextColor = Black (brak walidacji).
/// </summary>
public class EmailValidationBehavior : Behavior<Entry>
{
    /// <summary>
    /// Wywoływane, gdy behavior jest dołączany do kontrolki Entry.
    /// >>> Sekcja 4.2 — OnAttachedTo rejestruje zdarzenia.
    /// </summary>
    protected override void OnAttachedTo(Entry bindable)
    {
        base.OnAttachedTo(bindable);

        // Rejestracja zdarzenia TextChanged — walidacja przy każdej zmianie
        bindable.TextChanged += OnEntryTextChanged;
    }

    /// <summary>
    /// Wywoływane, gdy behavior jest odłączany od kontrolki Entry.
    /// >>> Sekcja 4.2 — OnDetachingFrom sprząta po sobie.
    /// WAŻNE: Zawsze wyrejestrowuj zdarzenia, by uniknąć wycieków pamięci!
    /// </summary>
    protected override void OnDetachingFrom(Entry bindable)
    {
        base.OnDetachingFrom(bindable);

        // Wyrejestrowanie zdarzenia — kluczowe dla zarządzania pamięcią
        bindable.TextChanged -= OnEntryTextChanged;
    }

    /// <summary>
    /// Logika walidacji — sprawdza format email przy każdej zmianie tekstu.
    /// >>> Sekcja 2.2: Sprawdzanie formatu (email)
    /// </summary>
    private void OnEntryTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;

        // Puste pole — brak walidacji, przywróć domyślny kolor
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            entry.TextColor = Colors.Black;
            return;
        }

        // Prosta walidacja email:
        // 1. Zawiera dokładnie jeden znak @
        // 2. Zawiera kropkę po znaku @
        // 3. Nie zaczyna się ani nie kończy znakiem @
        bool isValid = e.NewTextValue.Contains('@')
                       && e.NewTextValue.Contains('.')
                       && e.NewTextValue.IndexOf('@') > 0
                       && e.NewTextValue.IndexOf('@') < e.NewTextValue.Length - 1
                       && e.NewTextValue.IndexOf('.') > e.NewTextValue.IndexOf('@');

        // >>> Sekcja 5.1 — Zmiana TextColor jako feedback wizualny
        entry.TextColor = isValid ? Colors.Black : Colors.Red;
    }
}
