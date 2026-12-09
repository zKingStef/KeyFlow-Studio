using System.Windows;

namespace KeyFlowStudio;

public partial class HelpWindow : Window
{
    public HelpWindow(string language)
    {
        InitializeComponent();
        ApplyLanguage(language);
    }

    private void ApplyLanguage(string language)
    {
        bool de = language == "de";
        Title = de ? "KeyFlow Studio — Hilfe" : "KeyFlow Studio — Help";
        CloseButtonControl.Content = Localization.Get(language, "Close");
        TitleBlock.Text = Localization.Get(language, "HelpTitle");
        SubtitleBlock.Text = Localization.Get(language, "HelpSubtitle");

        if (!de) return;

        Section1Title.Text = "1. Ein Sheet erstellen oder verwalten";
        Section1Text.Text = "Nutze die Sheet-Liste links, um Text-Sheets zu erstellen, auszuwählen, zu speichern oder zu löschen. Der ausgewählte Sheet-Name erscheint über dem Editor und der Inhalt kommt in das große Textfeld.";
        Section2Title.Text = "2. Was bedeutet |?";
        Section2Text.Text = "Das Pipe-Zeichen | drückt Enter, anstatt das Symbol selbst zu tippen. Setze es hinter jede Nachricht, die abgeschickt werden soll. Normale Zeilenumbrüche werden ignoriert, damit du dein Sheet übersichtlich formatieren kannst.";
        Section2Hint.Text = "Ohne ein letztes | wird der letzte Text nur getippt, aber nicht abgeschickt.";
        Section3Title.Text = "3. Sheets laden und speichern";
        Section3Text.Text = "Mit Speichern legst du das aktuelle Sheet im integrierten Sheets-Ordner ab. Ein Klick auf ein Sheet in der linken Liste lädt es automatisch. Mit Importieren und Exportieren kannst du .txt-Dateien an anderen Orten öffnen oder speichern.";
        Section4Title.Text = "4. Timing und Tippgeschwindigkeit";
        Section4Text.Text = "Die Wartezeit zwischen Nachrichten ist die Zeit nach Enter, wenn noch eine weitere Nachricht folgt. Die Wartezeit nach dem kompletten Sheet wird vor dem nächsten Durchlauf genutzt. Die Tippgeschwindigkeit steuert die Verzögerung zwischen Zeichen in Millisekunden.";
        Section5Title.Text = "5. Start, Stopp und Hotkeys";
        Section5Text.Text = "Klicke auf Start oder nutze den eingestellten Start-Hotkey und fokussiere dann während des eingestellten Start-Countdowns das Zielfeld. Mit Stopp oder dem Stopp-Hotkey kannst du jederzeit abbrechen. Hotkeys und Startverzögerung lassen sich in den Einstellungen ändern. Klicke ein Hotkey-Feld an und drücke die gewünschte Kombination. Der Kompaktmodus blendet den Editor und die Sheet-Liste aus. Immer im Vordergrund hält das Fenster sichtbar.";
        Section6Title.Text = "6. AutoClick, Wiederholung und Cooldown-Leiste";
        Section6Text.Text = "AutoClick klickt einige Sekunden nach Enter an die aktuelle Mausposition. Wiederholen führt das Sheet entsprechend der eingestellten Gesamtanzahl aus (0 = unbegrenzt). Ohne Wiederholung läuft das Sheet einmal. Die Cooldown-Fortschrittsleiste zeigt dir während der Countdowns die verbleibende Zeit.";
        Section7Title.Text = "7. Einstellungen und automatisches Speichern";
        Section7Text.Text = "Im Einstellungsfenster kannst du Sprache, Start-/Stopp-Hotkeys und das Startverhalten ändern. Deine Einstellungen werden automatisch gespeichert und beim nächsten Start wieder geladen.";
    }
}
