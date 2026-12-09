using System.IO;
using System.Windows.Input;
using Microsoft.Win32;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace KeyFlowStudio;

public partial class MainWindow : Window
{
    private CancellationTokenSource? _run;
    private bool _closing;
    private bool _loading = true;
    private bool _dialogOpen;
    private double _normalWidth = 900, _normalHeight = 700;
    private AppSettings _settings = new();
    private readonly string _managedSheetsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyFlowStudio", "Sheets");
    private const int WmHotkey = 0x0312;
    private const int StartHotkeyId = 9001;
    private const int StopHotkeyId = 9002;

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
        InitializeSheets();
        RefreshSheetsList();
        ApplyLanguage();
        Topmost = _settings.AlwaysOnTop;
        ApplyCompactMode();
        if (_settings.StartMinimized)
            WindowState = WindowState.Minimized;
    }

    private void LoadSettings()
    {
        _loading = true;
        _settings = SettingsService.Load();
        SheetNameInput.Text = _settings.SheetName;
        MusicSheetInput.Text = _settings.SheetContent;
        CooldownPerMessage.Text = _settings.DelayBetweenMessages.ToString();
        CooldownAfterRun.Text = _settings.DelayAfterSheet.ToString();
        TypingSpeedInput.Text = _settings.TypingSpeedMs.ToString();
        AutoClickEnabled.IsChecked = _settings.AutoClick;
        RepeatEnabled.IsChecked = _settings.Repeat;
        StatusText.Text = Localization.Get(_settings.Language, "Ready");
        _loading = false;
    }

    private void SaveSettingsFromUi()
    {
        if (_loading) return;
        _settings.SheetName = SheetNameInput.Text;
        _settings.SheetContent = MusicSheetInput.Text;
        if (TryNumber(CooldownPerMessage.Text, 0, 86400, out int between)) _settings.DelayBetweenMessages = between;
        if (TryNumber(CooldownAfterRun.Text, 0, 86400, out int after)) _settings.DelayAfterSheet = after;
        if (TryNumber(TypingSpeedInput.Text, 1, 10000, out int speed)) _settings.TypingSpeedMs = speed;
        _settings.AutoClick = AutoClickEnabled.IsChecked == true;
        _settings.Repeat = RepeatEnabled.IsChecked == true;
        try { SettingsService.Save(_settings); } catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private void ApplyLanguage()
    {
        Title = Localization.Get(_settings.Language, "AppTitle");
        AppTitleText.Text = Localization.Get(_settings.Language, "AppTitle");
        AppSubtitleText.Text = Localization.Get(_settings.Language, "Subtitle");
        InfoButton.Content = Localization.Get(_settings.Language, "InfoHelp");
        SettingsButton.Content = Localization.Get(_settings.Language, "Settings");
        CompactButton.Content = _settings.CompactMode ? (_settings.Language == "de" ? "Erweitern" : "Expand") : (_settings.Language == "de" ? "Kompakt" : "Compact");
        SheetsTitleText.Text = Localization.Get(_settings.Language, "Sheets");
        RefreshSheetsButton.Content = Localization.Get(_settings.Language, "Refresh");
        NewSheetButton.Content = Localization.Get(_settings.Language, "NewSheet");
        DeleteSheetButton.Content = Localization.Get(_settings.Language, "DeleteSheet");
        SheetNameLabel.Content = Localization.Get(_settings.Language, "SheetName");
        SheetContentLabel.Content = Localization.Get(_settings.Language, "SheetContent");
        SheetHintText.Text = Localization.Get(_settings.Language, "SheetHint");
        TimingTitleText.Text = Localization.Get(_settings.Language, "TimingOptions");
        DelayMessagesLabel.Content = _settings.Language == "de" ? "Nachricht (s)" : "Message delay (s)";
        DelaySheetLabel.Content = _settings.Language == "de" ? "Durchlauf (s)" : "Sheet delay (s)";
        TypingSpeedLabel.Content = _settings.Language == "de" ? "Tippen (ms/Zeichen)" : "Typing (ms/char)";
        AutoClickEnabled.Content = Localization.Get(_settings.Language, "AutoClick");
        RepeatEnabled.Content = Localization.Get(_settings.Language, "Repeat");
        RepeatEnabled.ToolTip = _settings.Language == "de" ? "Wiederholt das Sheet gemäß der Anzahl in den Einstellungen (0 = unbegrenzt). Deaktiviert: ein Durchlauf." : "Repeats the sheet according to the number of runs in Settings (0 = unlimited). When disabled, runs once.";
        CooldownTitleText.Text = Localization.Get(_settings.Language, "CooldownProgress");
        PlayButton.Content = Localization.Get(_settings.Language, "Start");
        PlayButton.ToolTip = _settings.StartHotkey; StopButton.ToolTip = _settings.StopHotkey;
        StopButton.Content = Localization.Get(_settings.Language, "Stop");
        SaveButton.Content = Localization.Get(_settings.Language, "SaveSheet");
        BrowseLoadButton.Content = _settings.Language == "de" ? "Sheet importieren" : "Import Sheet";
        BrowseSaveButton.Content = _settings.Language == "de" ? "Sheet exportieren" : "Export Sheet";
        if (StatusText.Text == string.Empty || StatusText.Text == "Ready to start." || StatusText.Text == "Bereit zum Starten.")
            StatusText.Text = Localization.Get(_settings.Language, "Ready");
    }

    private async void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (_run != null || _dialogOpen) return;
        var sheet = MusicSheetInput.Text;
        if (string.IsNullOrWhiteSpace(sheet) || string.IsNullOrWhiteSpace(sheet.Replace("|", string.Empty).Trim()))
        {
            StatusText.Text = Localization.Get(_settings.Language, "InvalidSheet");
            return;
        }
        if (!TryNumber(CooldownPerMessage.Text, 0, 86400, out int between) ||
            !TryNumber(CooldownAfterRun.Text, 0, 86400, out int after) ||
            !TryNumber(TypingSpeedInput.Text, 1, 10000, out int speed))
        {
            StatusText.Text = Localization.Get(_settings.Language, "InvalidDelays");
            return;
        }

        SaveSettingsFromUi();
        var options = new TypingOptions(between, after, AutoClickEnabled.IsChecked == true, RepeatEnabled.IsChecked == true, speed, _settings.Language, Math.Clamp(_settings.StartDelay, 0, 3600), Math.Max(0, _settings.RepeatCount));
        _run = new CancellationTokenSource();
        SetRunning(true);
        try
        {
            await new TypingEngine().RunAsync(sheet, options, update => Dispatcher.Invoke(() => ApplyTypingUpdate(update)), _run.Token);
            StatusText.Text = Localization.Get(_settings.Language, "Completed");
        }
        catch (OperationCanceledException)
        {
            StatusText.Text = Localization.Get(_settings.Language, "TypingStopped");
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "Error")} {ex.Message}";
        }
        finally
        {
            _run?.Dispose();
            _run = null;
            SetRunning(false);
            ApplyTypingUpdate(new TypingUpdate(string.Empty, true, 0));
            if (_closing) Close();
        }
    }

    private void ApplyTypingUpdate(TypingUpdate update)
    {
        if (!string.IsNullOrWhiteSpace(update.Message))
            StatusText.Text = update.Message;
        if (update.ShowProgress)
        {
            var percent = Math.Max(0, Math.Min(100, update.Progress * 100));
            CooldownProgressBar.Value = percent;
            CooldownProgressText.Text = $"{percent:0}%";
        }
        else
        {
            CooldownProgressBar.Value = 0;
            CooldownProgressText.Text = "0%";
        }
    }

    private static bool TryNumber(string text, int min, int max, out int value)
        => int.TryParse(text, out value) && value >= min && value <= max;

    private void SetRunning(bool running)
    {
        PlayButton.IsEnabled = SaveButton.IsEnabled = !running;
        BrowseLoadButton.IsEnabled = BrowseSaveButton.IsEnabled = !running;
        SheetNameInput.IsEnabled = MusicSheetInput.IsEnabled = CooldownPerMessage.IsEnabled = CooldownAfterRun.IsEnabled = TypingSpeedInput.IsEnabled = AutoClickEnabled.IsEnabled = RepeatEnabled.IsEnabled = !running;
        SheetsList.IsEnabled = NewSheetButton.IsEnabled = DeleteSheetButton.IsEnabled = RefreshSheetsButton.IsEnabled = SettingsButton.IsEnabled = InfoButton.IsEnabled = !running;
        StopButton.IsEnabled = running;
    }

    private void StopButton_Click(object sender, RoutedEventArgs e) => _run?.Cancel();

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        SaveSettingsFromUi();
        if (_run == null) { UnregisterHotkeys(); return; }
        e.Cancel = true;
        _closing = true;
        _run.Cancel();
    }

    private void InfoButton_Click(object sender, RoutedEventArgs e)
    {
        if (_run != null)
        {
            StatusText.Text = Localization.Get(_settings.Language, "OpenHelpStopFirst");
            return;
        }
        _dialogOpen = true;
        try { new HelpWindow(_settings.Language) { Owner = this }.ShowDialog(); } finally { _dialogOpen = false; }
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_run != null)
        {
            StatusText.Text = Localization.Get(_settings.Language, "OpenSettingsStopFirst");
            return;
        }

        var dialog = new SettingsWindow(_settings) { Owner = this };
        _dialogOpen = true;
        UnregisterHotkeys();
        try { dialog.ShowDialog(); } finally { _dialogOpen = false; }
        Topmost = _settings.AlwaysOnTop;
        ApplyLanguage();
        RegisterHotkeys();
        
    }

    private void InitializeSheets()
    {
        try
        {
            Directory.CreateDirectory(_managedSheetsFolder);
            var marker = Path.Combine(_managedSheetsFolder, ".initialized");
            if (File.Exists(marker)) return;
            var legacy = Path.Combine(AppContext.BaseDirectory, "Sheets");
            if (Directory.Exists(legacy))
                foreach (var file in Directory.GetFiles(legacy, "*.txt"))
                {
                    var destination = Path.Combine(_managedSheetsFolder, Path.GetFileName(file));
                    if (!File.Exists(destination)) File.Copy(file, destination);
                }
            var example = Path.Combine(_managedSheetsFolder, "Example.txt");
            if (!File.Exists(example)) File.WriteAllText(example, "Hello!|\nThis is a sample sheet.|\nGoodbye!|");
            File.WriteAllText(marker, "1");
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private void RefreshSheetsButton_Click(object sender, RoutedEventArgs e) => RefreshSheetsList();

    private void RefreshSheetsList()
    {
        try { Directory.CreateDirectory(_managedSheetsFolder); } catch (Exception ex) { StatusText.Text = ex.Message; return; }
        var selectedName = (SheetsList.SelectedItem as SheetItem)?.DisplayName ?? SheetNameInput.Text?.Trim();
        bool wasLoading = _loading; _loading = true;
        var files = Directory.GetFiles(_managedSheetsFolder, "*.txt")
            .Select(path => new SheetItem(path))
            .OrderBy(item => item.DisplayName)
            .ToList();

        SheetsList.ItemsSource = files;
        if (!files.Any())
        {
            SheetsList.ToolTip = Localization.Get(_settings.Language, "NoSheets");
            SheetsList.SelectedItem = null;
            _loading = wasLoading; return;
        }

        var selected = files.FirstOrDefault(x => x.DisplayName.Equals(selectedName, StringComparison.OrdinalIgnoreCase));
        SheetsList.SelectedItem = selected;
        _loading = wasLoading;
    }

    private void SheetsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || SheetsList.SelectedItem is not SheetItem item) return;
        try
        {
            MusicSheetInput.Text = File.ReadAllText(item.Path);
            SheetNameInput.Text = item.DisplayName;
            SaveSettingsFromUi();
            StatusText.Text = Localization.Get(_settings.Language, "Loaded");
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "LoadError")} {ex.Message}";
        }
    }

    private void NewSheetButton_Click(object sender, RoutedEventArgs e)
    {
        SheetNameInput.Text = "Untitled";
        MusicSheetInput.Text = string.Empty;
        SheetsList.SelectedItem = null;
        StatusText.Text = Localization.Get(_settings.Language, "Ready");
        SaveSettingsFromUi();
    }

    private void DeleteSheetButton_Click(object sender, RoutedEventArgs e)
    {
        if (SheetsList.SelectedItem is not SheetItem item) return;
        if (MessageBox.Show(this, Localization.Get(_settings.Language, "DeleteConfirm"), Localization.Get(_settings.Language, "DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        try
        {
            File.Delete(item.Path);
            SheetsList.SelectedItem = null;
            RefreshSheetsList();
            StatusText.Text = Localization.Get(_settings.Language, "Deleted");
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "DeleteError")} {ex.Message}";
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var name = SheetNameInput.Text.Trim();
        if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            StatusText.Text = Localization.Get(_settings.Language, "ValidSheetName");
            return;
        }
        try
        {
            Directory.CreateDirectory(_managedSheetsFolder);
            string path = Path.Combine(_managedSheetsFolder, $"{name}.txt");
            if (File.Exists(path) && MessageBox.Show(this, _settings.Language == "de" ? "Vorhandenes Sheet überschreiben?" : "Overwrite existing sheet?", "KeyFlow Studio", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            File.WriteAllText(path, MusicSheetInput.Text);
            RefreshSheetsList();
            SelectSheetByName(name);
            StatusText.Text = Localization.Get(_settings.Language, "Saved");
            SaveSettingsFromUi();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "SaveError")} {ex.Message}";
        }
    }

    private void SelectSheetByName(string name)
    {
        if (SheetsList.ItemsSource is not IEnumerable<SheetItem> items) return;
        var item = items.FirstOrDefault(x => x.DisplayName.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (item != null) SheetsList.SelectedItem = item;
    }

    private void BrowseLoadButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Text sheets (*.txt)|*.txt|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            SheetsList.SelectedItem = null;
            MusicSheetInput.Text = File.ReadAllText(dialog.FileName);
            SheetNameInput.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
            StatusText.Text = Localization.Get(_settings.Language, "Loaded");
            SaveSettingsFromUi();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "LoadError")} {ex.Message}";
        }
    }

    private void BrowseSaveButton_Click(object sender, RoutedEventArgs e)
    {
        var name = SheetNameInput.Text.Trim();
        if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            StatusText.Text = Localization.Get(_settings.Language, "ValidSheetName");
            return;
        }
        var dialog = new SaveFileDialog { Filter = "Text sheets (*.txt)|*.txt", FileName = name, DefaultExt = ".txt", AddExtension = true };
        try
        {
            if (dialog.ShowDialog(this) != true) return;
            File.WriteAllText(dialog.FileName, MusicSheetInput.Text);
            SheetNameInput.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
            StatusText.Text = Localization.Get(_settings.Language, "Saved");
            SaveSettingsFromUi();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{Localization.Get(_settings.Language, "SaveError")} {ex.Message}";
        }
    }

    private void InputChanged(object sender, RoutedEventArgs e)
    {
        if (_loading) return;
        SaveSettingsFromUi();
    }

    private void Window_SourceInitialized(object? sender, EventArgs e) => RegisterHotkeys();

    private void RegisterHotkeys()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero) return;
        UnregisterHotKey(handle, StartHotkeyId);
        UnregisterHotKey(handle, StopHotkeyId);
        bool stopOk = TryRegister(handle, StopHotkeyId, _settings.StopHotkey);
        bool startOk = TryRegister(handle, StartHotkeyId, _settings.StartHotkey);
        if (!stopOk || !startOk) StatusText.Text = (_settings.Language == "de" ? "Hotkey belegt oder ungültig: " : "Hotkey unavailable or invalid: ") + (!startOk ? _settings.StartHotkey + " " : "") + (!stopOk ? _settings.StopHotkey : "");
        HwndSource.FromHwnd(handle)?.RemoveHook(WndProc);
        HwndSource.FromHwnd(handle)?.AddHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey)
        {
            int id = wParam.ToInt32();
            if (id == StartHotkeyId && PlayButton.IsEnabled && !_dialogOpen)
            {
                PlayButton_Click(this, new RoutedEventArgs());
                handled = true;
            }
            else if (id == StopHotkeyId && StopButton.IsEnabled)
            {
                StopButton_Click(this, new RoutedEventArgs());
                handled = true;
            }
        }
        return IntPtr.Zero;
    }

    private static bool TryRegister(IntPtr handle, int id, string hotkey)
    {
        var parts = hotkey.Split('+'); uint modifiers = 0x4000;
        foreach (var part in parts.Take(parts.Length - 1))
        {
            uint flag = part switch { "Ctrl" => 2u, "Alt" => 1u, "Shift" => 4u, "Win" => 8u, _ => 0u };
            if (flag == 0) return false; modifiers |= flag;
        }
        if (!Enum.TryParse<Key>(parts.Last(), true, out var key)) return false;
        int vk = KeyInterop.VirtualKeyFromKey(key);
        return vk != 0 && RegisterHotKey(handle, id, modifiers, (uint)vk);
    }
    private void UnregisterHotkeys()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero) return;
        UnregisterHotKey(handle, StartHotkeyId); UnregisterHotKey(handle, StopHotkeyId);
    }
    protected override void OnClosed(EventArgs e) { base.OnClosed(e); }
    private void CompactButton_Click(object sender, RoutedEventArgs e)
    {
        _settings.CompactMode = !_settings.CompactMode;
        ApplyCompactMode(); SaveSettingsFromUi();
    }
    private void ApplyCompactMode()
    {
        bool compact = _settings.CompactMode;
        if (compact && EditorPanel.Visibility == Visibility.Visible) { _normalWidth = Width; _normalHeight = Height; }
        WindowState = WindowState.Normal;
        var visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        Sidebar.Visibility = EditorPanel.Visibility = TimingPanel.Visibility = ManagedButtons.Visibility = BrowsePanel.Visibility = BrandPanel.Visibility = visibility;
        InfoButton.Visibility = visibility;
        SidebarColumn.Width = new GridLength(compact ? 0 : 175);
        GapColumn.Width = new GridLength(compact ? 0 : 8);
        EditorRow.Height = compact ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        MinWidth = compact ? 300 : 780; MinHeight = compact ? 255 : 520;
        Width = compact ? 340 : Math.Max(780, _normalWidth); Height = compact ? 275 : Math.Max(520, _normalHeight);
        CompactButton.Content = compact ? (_settings.Language == "de" ? "Erweitern" : "Expand") : (_settings.Language == "de" ? "Kompakt" : "Compact");
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private sealed record SheetItem(string Path)
    {
        public string DisplayName => System.IO.Path.GetFileNameWithoutExtension(Path);
    }
}
