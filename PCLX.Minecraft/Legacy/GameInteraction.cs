using PCLX.Core.Interaction;
namespace PCLX.Minecraft;

internal static class GameInteraction
{
    public static int Confirm(string text, string? title = null, string? button1 = null,
        string? button2 = null, bool isWarn = false) =>
        MsgBoxWrapper.Show(text, title, isWarn ? MsgBoxTheme.Warning : MsgBoxTheme.Info,
            true, new[] { button1, button2 }.Where(button => !string.IsNullOrEmpty(button)).Cast<string>().ToArray());
}
