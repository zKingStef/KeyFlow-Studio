using System.Runtime.InteropServices;
using WindowsInput;
using WindowsInput.Native;

namespace KeyFlowStudio;

internal sealed record TypingOptions(int BetweenMessages, int AfterSheet, bool AutoClick, bool Repeat, int TypingSpeedMs, string Language, int StartDelay, int RepeatCount);
internal sealed record TypingUpdate(string Message, bool ShowProgress = false, double Progress = 0);

internal sealed class TypingEngine
{
    private readonly InputSimulator _input = new();
    [DllImport("user32.dll")] private static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
    private const uint LeftDown = 0x0002, LeftUp = 0x0004;

    public async Task RunAsync(string sheet, TypingOptions options, Action<TypingUpdate> status, CancellationToken token)
    {
        var content = sheet.Replace("\r", "").Replace("\n", "");
        await Countdown(options.StartDelay, Localization.Get(options.Language, "FocusCountdown"), status, token);
        long completedRuns = 0;
        do
        {
            for (int i = 0; i < content.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                if (content[i] == '|')
                {
                    status(new TypingUpdate(Localization.Get(options.Language, "PressingEnter")));
                    _input.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    if (options.AutoClick)
                    {
                        await Task.Delay(3000, token);
                        mouse_event(LeftDown, 0, 0, 0, UIntPtr.Zero);
                        try { await Task.Delay(300, token); }
                        finally { mouse_event(LeftUp, 0, 0, 0, UIntPtr.Zero); }
                        await Task.Delay(400, token);
                    }
                    if (i < content.Length - 1) await Countdown(options.BetweenMessages, Localization.Get(options.Language, "NextMessageCountdown"), status, token);
                }
                else
                {
                    status(new TypingUpdate(Localization.Get(options.Language, "Typing")));
                    int length = char.IsHighSurrogate(content[i]) && i + 1 < content.Length && char.IsLowSurrogate(content[i + 1]) ? 2 : 1;
                    _input.Keyboard.TextEntry(content.Substring(i, length));
                    i += length - 1;
                    await Task.Delay(options.TypingSpeedMs, token);
                }
            }
            completedRuns++;
            if (!options.Repeat || (options.RepeatCount > 0 && completedRuns >= options.RepeatCount)) break;
            await Task.Delay(300, token);
            await Countdown(options.AfterSheet, Localization.Get(options.Language, "NextRunCountdown"), status, token);
        }
        while (options.Repeat);
    }

    private static async Task Countdown(int seconds, string prefix, Action<TypingUpdate> status, CancellationToken token)
    {
        if (seconds <= 0)
        {
            status(new TypingUpdate(prefix, true, 1));
            return;
        }

        for (int remaining = seconds; remaining > 0; remaining--)
        {
            token.ThrowIfCancellationRequested();
            double progress = (double)(seconds - remaining) / seconds;
            status(new TypingUpdate($"{prefix} {remaining}s...", true, progress));
            await Task.Delay(1000, token);
        }

        token.ThrowIfCancellationRequested();
        status(new TypingUpdate(prefix, true, 1));
    }
}
