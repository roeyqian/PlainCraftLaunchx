using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using PCL.Core.App;
using PCL.Core.App.Localization;

namespace PCL;

public partial class PageSetupLauncherInfo
{
    private static readonly (string Key, string Resource)[] LicenseDocuments =
    [
        ("Setup.Info.UpstreamLicense", "Upstream.txt"),
        ("Setup.Info.Apache", "Apache.txt"),
        ("Setup.Info.SourceNotices", "SourceNotices.txt")
    ];

    public PageSetupLauncherInfo()
    {
        InitializeComponent();
        Reload();
        Loaded += (_, _) => PanBack.ScrollToHome();
        WeakLanguageChanged.Add(this, ReloadLanguage);
    }

    private static void ReloadLanguage(PageSetupLauncherInfo page) => page.Reload();

    private void Reload()
    {
        var metadata = Basics.Metadata;
        TextVersion.Text = Lang.Text("Setup.Info.Version", metadata.Version.BaseName, metadata.Version.UpstreamVersion);

        PanProjects.Children.Clear();
        AddLink(PanProjects, "Plain Craft Launcher · " + Lang.Text("Setup.Info.OriginalProject"), "https://github.com/Meloong-Git/PCL");
        AddLink(PanProjects, "Plain Craft Launcher Community Edition", "https://github.com/PCL-Community/PCL-CE");
        AddLink(PanProjects, "PCL-Community", "https://github.com/PCL-Community");
        AddLink(PanProjects, Lang.Text("Setup.Info.LegacyProject"), "https://github.com/PCL-Community/PCL2-CE");
        AddLink(PanProjects, Lang.Text("Setup.Info.Docs"), "https://docs.pclc.cc/ce");
        AddLink(PanProjects, Lang.Text("Setup.Info.XamlDocs"), "https://docs.pclc.cc/ce/customization/xaml-format");
        AddLink(PanProjects, Lang.Text("Setup.Info.Translation"), "https://translate.pclc.cc/projects/pcl-ce/");
        AddLink(PanProjects, Lang.Text("Setup.Info.Feedback"), "https://github.com/PCL-Community/PCL-CE/issues");
        AddLink(PanProjects, Lang.Text("Setup.Info.Discussions"), "https://github.com/PCL-Community/PCL-CE/discussions");
        AddLink(PanProjects, Lang.Text("Setup.Info.Downloads"), "https://github.com/PCL-Community/PCL-CE/releases");

        var selected = Math.Max(0, ComboLicense.SelectedIndex);
        ComboLicense.Items.Clear();
        foreach (var document in LicenseDocuments)
            ComboLicense.Items.Add(new MyComboBoxItem { Content = Lang.Text(document.Key), Tag = document.Resource });
        ComboLicense.SelectedIndex = Math.Min(selected, LicenseDocuments.Length - 1);

        PanComponents.Children.Clear();
        foreach (var component in metadata.Licenses)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };
            panel.Children.Add(new TextBlock { Text = component.Name, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(new TextBlock { Text = component.Information, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8) });
            var buttons = new WrapPanel();
            AddButton(buttons, "Setup.Info.Website", component.WebsiteUri);
            AddButton(buttons, "Setup.Info.License", component.LicenseUri);
            panel.Children.Add(buttons);
            PanComponents.Children.Add(panel);
        }

        PanServices.Children.Clear();
        AddLink(PanServices, "Pysio", "https://s3.pysio.online/pcl2-ce/");
        AddLink(PanServices, "Naids", "https://staticassets.naids.com/resources/pclce/");
        AddLink(PanServices, "GitHub · PCL2_CE_Server", "https://github.com/PCL-Community/PCL2_CE_Server");
        AddLink(PanServices, "MirrorChyan", "https://mirrorchyan.com/zh/projects?rid=PCL2-CE&source=pcl2ce-gh-release");
        AddLink(PanServices, Lang.Text("Setup.Info.Homepage"), "https://ddf.pcl-community.org/Custom.xaml");
        AddLink(PanServices, Lang.Text("Setup.Info.Announcements"), "https://s3.pysio.online/pcl2-ce/apiv2/pages/announce.xaml");
    }

    private void ComboLicense_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ComboLicense.SelectedItem is not MyComboBoxItem { Tag: string resource }) return;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("PCL.Notices." + resource)
                           ?? throw new InvalidOperationException("Missing packaged license: " + resource);
        using var reader = new StreamReader(stream);
        TextLicense.Text = reader.ReadToEnd();
        TextLicense.ScrollToHome();
    }

    private static void AddLink(Panel panel, string title, string url)
    {
        var item = new MyListItem
        {
            Title = title,
            Info = url,
            ToolTip = url,
            Type = MyListItem.CheckType.Clickable,
            IsScaleAnimationEnabled = false,
            MinHeight = 48,
            Margin = new Thickness(0, 2, 0, 2)
        };
        item.Click += (_, _) => ModBase.OpenWebsite(url);
        panel.Children.Add(item);
    }

    private static void AddButton(Panel panel, string textKey, string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        var button = new MyButton { Text = Lang.Text(textKey), MinWidth = 90, Margin = new Thickness(0, 0, 10, 0) };
        button.Click += (_, _) => ModBase.OpenWebsite(url);
        panel.Children.Add(button);
    }
}
