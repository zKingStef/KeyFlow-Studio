using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.ComponentModel;
namespace KeyFlowStudio;
public partial class SettingsWindow : Window
{
    private bool _loading = true;
    private readonly AppSettings _settings;
    private bool De => _settings.Language == "de";
    public SettingsWindow(AppSettings settings)
    {
        _settings = settings;
        InitializeComponent();
        EnglishRadio.IsChecked = !De; GermanRadio.IsChecked = De;
        StartKey.Text = settings.StartHotkey; StopKey.Text = settings.StopHotkey;
        DelayInput.Text = settings.StartDelay.ToString(); TopCheck.IsChecked = settings.AlwaysOnTop;
        StartMinimizedCheck.IsChecked = settings.StartMinimized;
        RepeatCountInput.Text = Math.Max(0, settings.RepeatCount).ToString();
        _loading = false; ApplyLanguage();
    }
    private void CaptureKey(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin or Key.None or Key.ImeProcessed or Key.DeadCharProcessed) return;
        var mods = Keyboard.Modifiers;
        if (mods == ModifierKeys.None && !((int)key >= (int)Key.F1 && (int)key <= (int)Key.F24)) { WarningText.Text = De ? "Bitte eine Funktionstaste oder Tastenkombination verwenden." : "Use a function key or a modifier combination."; return; }
        if (key == Key.F12) { WarningText.Text = De ? "F12 ist von Windows reserviert." : "F12 is reserved by Windows."; return; }
        string value;
        // Use the canonical key names, independent of display culture.
        value = (mods.HasFlag(ModifierKeys.Control) ? "Ctrl+" : "") + (mods.HasFlag(ModifierKeys.Alt) ? "Alt+" : "") + (mods.HasFlag(ModifierKeys.Shift) ? "Shift+" : "") + (mods.HasFlag(ModifierKeys.Windows) ? "Win+" : "") + key;
        var other = sender == StartKey ? StopKey : StartKey;
        if (value == other.Text) { WarningText.Text = De ? "Start und Stopp müssen unterschiedlich sein." : "Start and stop must be different."; return; }
        ((TextBox)sender).Text = value; AnyControl_Changed(sender, e);
    }
    private void AnyControl_Changed(object sender, RoutedEventArgs e)
    {
        if (_loading) return;
        _settings.Language = GermanRadio.IsChecked == true ? "de" : "en";
        _settings.StartHotkey = StartKey.Text; _settings.StopHotkey = StopKey.Text;
        _settings.AlwaysOnTop = TopCheck.IsChecked == true; _settings.StartMinimized = StartMinimizedCheck.IsChecked == true;
        bool valid = int.TryParse(DelayInput.Text, out int delay) && delay >= 0 && delay <= 3600;
        if (valid) _settings.StartDelay = delay;
        bool repeatValid = int.TryParse(RepeatCountInput.Text, out int repeatCount) && repeatCount >= 0;
        if (repeatValid) _settings.RepeatCount = repeatCount;
        WarningText.Text = !valid ? (De ? "Startverzögerung: 0–3600 Sekunden." : "Start delay: 0–3600 seconds.")
            : !repeatValid ? (De ? "Bitte eine nichtnegative ganze Zahl für die Durchläufe eingeben." : "Enter a non-negative whole number of runs.") : "";
        try { SettingsService.Save(_settings); } catch (Exception ex) { WarningText.Text = ex.Message; }
        ApplyLanguage();
    }
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!int.TryParse(RepeatCountInput.Text, out int count) || count < 0)
        {
            e.Cancel = true;
            WarningText.Text = De ? "Bitte eine gültige Anzahl an Durchläufen eingeben." : "Enter a valid number of runs.";
            RepeatCountInput.Focus();
            return;
        }
        base.OnClosing(e);
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
    private void ApplyLanguage()
    {
        Title = TitleBlock.Text = Localization.Get(_settings.Language,"SettingsTitle");
        SubtitleBlock.Text = Localization.Get(_settings.Language,"AutoSaveInfo");
        LanguageLabel.Content = Localization.Get(_settings.Language,"Language");
        StartHotkeyLabel.Content = Localization.Get(_settings.Language,"StartHotkey");
        StopHotkeyLabel.Content = Localization.Get(_settings.Language,"StopHotkey");
        KeyHint.Text = De ? "Feld anklicken und gewünschte Tastenkombination drücken (z. B. Ctrl+Shift+S)." : "Click a field and press your shortcut (e.g. Ctrl+Shift+S).";
        DelayLabel.Content = De ? "Startverzögerung (Sekunden)" : "Start delay (seconds)";
        RepeatCountLabel.Content = De ? "Anzahl der Durchläufe" : "Number of runs";
        RepeatCountHint.Text = De ? "0 = unbegrenzt. Gilt nur bei aktivierter Wiederholung." : "0 = unlimited. Only applies when Repeat sheet is enabled.";
        TopCheck.Content = De ? "Immer im Vordergrund" : "Always on top";
        StartMinimizedCheck.Content = Localization.Get(_settings.Language,"StartMinimized");
        CloseButtonControl.Content = Localization.Get(_settings.Language,"Close");
    }
}