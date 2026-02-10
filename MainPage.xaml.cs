// ============================================================================
// LEKCJA: Tworzenie formularzy rejestracji/logowania
// Plik: FormularzPage.xaml.cs — logika formularza rejestracji
// ============================================================================
//
// SPIS ODNIESIEŃ DO LEKCJI:
//   - OnFieldTextChanged()        → Sekcja 2.4: Zdarzenia TextChanged
//   - OnKrajPickerChanged()       → Sekcja 4.2: SelectedIndexChanged
//   - OnRegulaminCheckedChanged() → Sekcja 6.1: CheckedChanged
//   - OnRejestrujClicked()        → Sekcja 7: Budowanie formularza
//
// ============================================================================

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Maui;

namespace ValidateDemo
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        // ========================================================================
        // SEKCJA 1: WALIDACJA NA ŻYWO (TextChanged)
        // ========================================================================

        /// <summary>
        /// Sprawdzanie czy pole imię nie jest puste.
        /// >>> Sekcja 2.1: Sprawdzanie pustych pól
        ///
        /// string.IsNullOrWhiteSpace() zwraca true gdy:
        ///   - tekst jest null
        ///   - tekst jest pusty ("")
        ///   - tekst zawiera same spacje ("   ")
        /// </summary>
        private void OnImieTextChanged(object sender, TextChangedEventArgs e)
        {
            // >>> Sekcja 2.1 — Walidacja pustego pola
            bool isEmpty = string.IsNullOrWhiteSpace(e.NewTextValue);

            // >>> Sekcja 5.2 — Pokazanie/ukrycie labela z błędem
            ImieValidError.IsVisible = isEmpty && e.NewTextValue != null;

            // >>> Sekcja 5.1 — Zmiana koloru tekstu jako feedback
            if (sender is Entry entry)
            {
                entry.TextColor = isEmpty ? Colors.Red : Colors.Black;
            }
        }


        /// <summary>
        /// Sprawdzanie formatu adresu email.
        /// >>> Sekcja 2.2: Sprawdzanie formatu (email)
        ///
        /// Prosta walidacja bez regex — sprawdzamy:
        ///   - czy zawiera "@"
        ///   - czy zawiera "."
        ///   - czy @ jest przed ostatnią kropką
        /// </summary>
        private void OnEmailTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                EmailValidError.IsVisible = false;
                return;
            }

            // >>> Sekcja 2.2 — Prosta walidacja formatu email
            string email = e.NewTextValue;
            bool hasAt = email.Contains('@');
            bool hasDot = email.Contains('.');
            bool validOrder = hasAt && hasDot
                              && email.IndexOf('@') > 0
                              && email.LastIndexOf('.') > email.IndexOf('@');

            bool isValid = hasAt && hasDot && validOrder;

            // >>> Sekcja 5.1 — Zmiana koloru tekstu
            if (sender is Entry entry)
            {
                entry.TextColor = isValid ? Colors.Black : Colors.Red;
            }

            // >>> Sekcja 5.2 — Pokazanie/ukrycie komunikatu błędu
            EmailValidError.IsVisible = !isValid;
        }


        /// <summary>
        /// Sprawdzanie długości hasła + wskaźnik siły.
        /// >>> Sekcja 2.3: Sprawdzanie długości
        /// >>> Sekcja 5: Wizualna informacja o błędach
        /// </summary>
        private void OnHasloTextChanged(object sender, TextChangedEventArgs e)
        {
            string haslo = e.NewTextValue ?? "";

            // >>> Sekcja 2.3 — Sprawdzenie minimalnej długości
            HasloValidError.IsVisible = haslo.Length > 0 && haslo.Length < 8;

            // >>> Sekcja 5 — Wizualny wskaźnik siły hasła
            SprawdzSileHasla(haslo);
        }


        /// <summary>
        /// Ocena siły hasła — wyświetla kolorowy label.
        /// >>> Sekcja 5: Wizualna informacja o błędach
        ///
        /// Kryteria:
        ///   - Słabe: poniżej 8 znaków
        ///   - Średnie: 8+ znaków
        ///   - Silne: 8+ znaków + cyfra + wielka litera
        /// </summary>
        private void SprawdzSileHasla(string haslo)
        {
            if (string.IsNullOrEmpty(haslo))
            {
                HasloStrengthLabel.Text = "";
                return;
            }

            bool maMinDlugosc = haslo.Length >= 8;
            bool maCyfre = false;
            bool maWielkaLitere = false;

            foreach (char c in haslo)
            {
                if (char.IsDigit(c)) maCyfre = true;
                if (char.IsUpper(c)) maWielkaLitere = true;
            }

            // >>> Sekcja 5.1 — Różne kolory dla różnych stanów
            if (!maMinDlugosc)
            {
                HasloStrengthLabel.Text = "Siła hasła: Słabe";
                HasloStrengthLabel.TextColor = Colors.Red;
            }
            else if (maCyfre && maWielkaLitere)
            {
                HasloStrengthLabel.Text = "Siła hasła: Silne";
                HasloStrengthLabel.TextColor = Colors.Green;
            }
            else
            {
                HasloStrengthLabel.Text = "Siła hasła: Średnie";
                HasloStrengthLabel.TextColor = Colors.Orange;
            }
        }


        // ========================================================================
        // SEKCJA 2: WALIDACJA PRZY SUBMIT
        // ========================================================================

        /// <summary>
        /// Walidacja przy kliknięciu przycisku "Zaloguj się".
        /// >>> Sekcja 3: Walidacja przy wysyłaniu formularza
        ///
        /// Sekcja 3.1 — Zbieranie danych z kontrolek (.Text)
        /// Sekcja 3.2 — Sekwencja sprawdzeń: zbieramy WSZYSTKIE błędy
        ///              do listy, a potem wyświetlamy je razem.
        /// </summary>
        private async void OnZalogujClicked(object sender, EventArgs e)
        {
            // >>> Sekcja 3.1 — Zbieranie danych
            string login = LoginEntry.Text?.Trim() ?? "";
            string pin = PinEntry.Text?.Trim() ?? "";

            // >>> Sekcja 3.2 — Lista błędów: zbieramy wszystkie naraz
            var bledy = new List<string>();

            // Walidacja loginu
            if (string.IsNullOrWhiteSpace(login))
                bledy.Add("Login nie może być pusty.");
            else if (login.Length < 3)
                bledy.Add("Login musi mieć minimum 3 znaki.");
            else if (login.Contains(' '))
                bledy.Add("Login nie może zawierać spacji.");

            // Walidacja PINu
            if (string.IsNullOrWhiteSpace(pin))
                bledy.Add("PIN nie może być pusty.");
            else if (pin.Length != 4)
                bledy.Add("PIN musi mieć dokładnie 4 cyfry.");
            else
            {
                // Sprawdzenie czy wszystkie znaki to cyfry
                bool tylkoCyfry = true;
                foreach (char c in pin)
                {
                    if (!char.IsDigit(c))
                    {
                        tylkoCyfry = false;
                        break;
                    }
                }
                if (!tylkoCyfry)
                    bledy.Add("PIN może zawierać tylko cyfry.");
            }

            // >>> Wyświetlenie wyniku
            if (bledy.Count > 0)
            {
                // >>> Sekcja 5.2 — Komunikat błędu w Label
                LoginResultLabel.Text = string.Join("\n", bledy);
                LoginResultLabel.TextColor = Colors.Red;

               
                await DisplayAlert("Błędy logowania",
                    string.Join("\n", bledy), "OK");
            }
            else
            {
                LoginResultLabel.Text = "✓ Logowanie poprawne!";
                LoginResultLabel.TextColor = Colors.Green;
            }
        }
    }
}
