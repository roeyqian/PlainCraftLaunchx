namespace PCLX.Minecraft;

public static class GameWorkspace
{
    public static string SelectedFolder { get; set; } = "";
    // Asset locations are supplied by the host rather than inferred from an entry assembly.
    public static string InstanceIconRoot { get; set; } = "";
}
