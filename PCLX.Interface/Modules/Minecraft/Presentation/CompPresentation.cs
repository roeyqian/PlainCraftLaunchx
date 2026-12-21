using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using PCLX.Core.App;
using PCLX.Core.App.Localization;
using PCLX.Core.Utils;
using PCLX.Interface.UI;

namespace PCL;

/// <summary>
/// Presentation and UI interaction helpers for <see cref="ModComp"/> domain models.
/// </summary>
public static class CompPresentation
{
    public static string? CurrentClipboardText;

    /// <summary>
    /// 识别剪贴板中的资源链接并提示跳转到详情页。
    /// </summary>
    public static void GetClipboardResource()
    {
        string? text = null;
        ModBase.RunInUiWait(() => text = Clipboard.GetText());

        if (string.IsNullOrEmpty(text) || text == CurrentClipboardText) return;
        CurrentClipboardText = text;

        ModBase.RunInNewThread(() =>
        {
            try
            {
                var projectId = ModComp.ResolveLinkToProjectId(text);

                if (string.IsNullOrEmpty(projectId)) return;
                ModBase.Log($"[Clipboard] Found ProjectId: {projectId}");

                System.Windows.Application.Current.Dispatcher.BeginInvoke(new Func<Task>(async () =>
                {
                    if (ModMain.MyMsgBox(
                            Lang.Text("Download.Comp.Detail.Clipboard.Detected.Message"),
                            Lang.Text("Download.Comp.Detail.Clipboard.Detected.Title"),
                            Lang.Text("Common.Action.Confirm"), Lang.Text("Common.Action.Cancel"),
                            forceWait: true) == 1)
                    {
                        HintService.Hint(Lang.Text("Download.Comp.Detail.Clipboard.Fetching"));

                        var ids = new List<string> { projectId };
                        var compProjects = await ModComp.CompRequest.GetCompProjectsByIdsAsync(ids);

                        if (compProjects.Count == 0)
                        {
                            HintService.Hint(Lang.Text("Download.Comp.Detail.Clipboard.InvalidContent"),
                                HintType.Error);
                            return;
                        }

                        ModMain.frmMain.PageChange(new FormMain.PageStackData
                        {
                            page = FormMain.PageType.CompDetail,
                            additional = (compProjects.First(), new List<string>(), string.Empty,
                                ModComp.CompLoaderType.Any, ModComp.CompType.Any, null)
                        });
                    }
                }));
            }
            catch (Exception ex)
            {
                ModBase.Log(ex, "Error processing clipboard resource");
            }
        }, "Clipboard Resource Processing");
    }

    /// <summary>
    /// 显示单个资源的收藏菜单。
    /// </summary>
    public static void ShowFavoritesMenu(ModComp.CompProject project, UIElement pos, Action? closedCallBack = null)
    {
        var body = new ContextMenu();
        foreach (var i in ModComp.CompFavorites.FavoritesList)
        {
            var item = new MyMenuItem();
            item.MaxWidth = 240d;
            var hasFavs = i.Favs.Contains(project.Id);
            if (hasFavs)
            {
                item.Header = Lang.Text("Download.Comp.Detail.Favorites.UnfavoriteContextMenu", i.Name);
                item.SvgIcon = "lucide/heart-filled";
            }
            else
            {
                item.Header = Lang.Text("Download.Comp.Detail.Favorites.FavoriteContextMenu", i.Name);
                item.SvgIcon = "lucide/heart";
            }

            item.Click += (_, _) =>
            {
                try
                {
                    if (hasFavs)
                    {
                        i.Favs.Remove(project.Id);
                        HintService.Hint(Lang.Text("Download.Comp.Detail.Favorites.Remove", project.TranslatedName, i.Name),
                            HintType.Success);
                    }
                    else
                    {
                        i.Favs.Add(project.Id);
                        HintService.Hint(Lang.Text("Download.Comp.Detail.Favorites.Add", project.TranslatedName, i.Name),
                            HintType.Success);
                    }

                    ModComp.CompFavorites.Save();
                }
                catch (Exception ex)
                {
                    ModBase.Log(ex, "[CompFavorites] 改变收藏项出错");
                }
            };
            body.Items.Add(item);
        }

        body.Closed += (_, _) => closedCallBack?.Invoke();
        body.Placement = PlacementMode.Bottom;
        body.PlacementTarget = pos;
        body.IsOpen = true;
    }

    /// <summary>
    /// 显示批量资源的收藏菜单。
    /// </summary>
    public static void ShowFavoritesMenu(List<ModComp.CompProject> project, UIElement pos, Action? closedCallBack = null)
    {
        var body = new ContextMenu();
        foreach (var i in ModComp.CompFavorites.FavoritesList)
        {
            var item = new MyMenuItem
            {
                MaxWidth = 240d,
                Header = Lang.Text("Download.Comp.Detail.Favorites.FavoriteContextMenu", i.Name),
                SvgIcon = "lucide/heart"
            };
            item.Click += (_, _) =>
            {
                try
                {
                    var count = i.Favs.Count;
                    project.Select(p => p.Id).ToList().ForEach(x => i.Favs.Add(x));
                    ModComp.CompFavorites.Save();
                    var successCount = i.Favs.Count - count;
                    var failedCount = project.Count - successCount;
                    HintService.Hint(
                        Lang.Text(failedCount > 0
                            ? "Download.Comp.Detail.Favorites.BulkAddWithFailures"
                            : "Download.Comp.Detail.Favorites.BulkAdd", successCount, i.Name, failedCount),
                        HintType.Success);
                }
                catch (Exception ex)
                {
                    ModBase.Log(ex, "[CompFavorites] 改变收藏项出错");
                }
            };
            body.Items.Add(item);
        }

        body.Closed += (_, _) => closedCallBack?.Invoke();
        body.Placement = PlacementMode.Bottom;
        body.PlacementTarget = pos;
        body.IsOpen = true;
    }

    /// <summary>
    /// 将当前工程信息实例化为虚拟化卡片控件。
    /// </summary>
    public static MyVirtualizingElement<MyCompItem> ToCompItem(this ModComp.CompProject project,
        bool showMcVersionDesc, bool showLoaderDesc, bool showQuickDownload = false)
    {
        string gameVersionDescription;
        if (project.Drops is null || !project.Drops.Any())
        {
            gameVersionDescription = Lang.Text("Download.Comp.Detail.CompItem.SnapshotOnly");
        }
        else
        {
            var segments = new List<string>();
            var isOld = false;

            for (var i = 0; i < project.Drops.Count; i++)
            {
                int startDrop = project.Drops[i], endDrop = project.Drops[i];

                if (startDrop < 100)
                {
                    if (segments.Any() && !isOld) break;
                    isOld = true;
                }

                for (var ii = i + 1; ii < project.Drops.Count; ii++)
                {
                    if (ModDownload.AllDrops is null || ModDownload.AllDrops.IndexOf(project.Drops[ii]) !=
                        ModDownload.AllDrops.IndexOf(endDrop) + 1) break;
                    endDrop = project.Drops[ii];
                    i = ii;
                }

                var startName = McInstanceInfo.DropToVersion(startDrop);
                var endName = McInstanceInfo.DropToVersion(endDrop);

                if (startDrop == endDrop)
                {
                    segments.Add(startName);
                }
                else if (ModDownload.AllDrops?.Any() == true && startDrop >= ModDownload.AllDrops.First())
                {
                    if (endDrop < 100)
                    {
                        segments.Clear();
                        segments.Add(Lang.Text("Download.Comp.Detail.CompItem.AllVersions"));
                        break;
                    }

                    segments.Add(endName + "+");
                }
                else if (endDrop < 100)
                {
                    segments.Add(startName + "-");
                    break;
                }
                else if (ModDownload.AllDrops is null ||
                         ModDownload.AllDrops.IndexOf(endDrop) - ModDownload.AllDrops.IndexOf(startDrop) == 1)
                {
                    segments.Add($"{startName}, {endName}");
                }
                else
                {
                    segments.Add($"{startName}~{endName}");
                }
            }

            gameVersionDescription = string.Join(", ", segments);
        }

        var modLoadersForDesc = project.ModLoaders.ToList();
        if (Config.Download.Comp.IgnoreQuilt) modLoadersForDesc.Remove(ModComp.CompLoaderType.Quilt);

        var (fullDesc, partDesc) = modLoadersForDesc.Count switch
        {
            0 => project.ModLoaders.Count == 1
                ? (Lang.Text("Download.Comp.Type.Only", project.ModLoaders.Single().ToString()),
                    project.ModLoaders.Single().ToString())
                : (Lang.Text("Download.Comp.Type.Unknown"), ""),
            1 => (Lang.Text("Download.Comp.Type.Only", modLoadersForDesc.Single().ToString()),
                modLoadersForDesc.Single().ToString()),
            _ => GetMultiLoaderDesc()
        };

        (string, string) GetMultiLoaderDesc()
        {
            var newestDrop = project.Drops?.FirstOrDefault() ?? 9999;
            var isAny = project.ModLoaders.Contains(ModComp.CompLoaderType.Forge) &&
                        (newestDrop < 140 || project.ModLoaders.Contains(ModComp.CompLoaderType.Fabric)) &&
                        (newestDrop < 200 || project.ModLoaders.Contains(ModComp.CompLoaderType.NeoForge)) &&
                        (newestDrop < 140 || project.ModLoaders.Contains(ModComp.CompLoaderType.Quilt) ||
                         Config.Download.Comp.IgnoreQuilt);

            var joined = string.Join(" / ", modLoadersForDesc);
            return isAny ? (Lang.Text("Download.Comp.Type.Any"), "") : (joined, joined);
        }

        return new MyVirtualizingElement<MyCompItem>(() =>
            {
                var newItem = new MyCompItem { Tag = project };
                project.ApplyLogoToMyImage(newItem.PathLogo);

                var title = project.GetControlTitle(true);
                newItem.Title = title.Key;

                if (string.IsNullOrEmpty(title.Value))
                    ((StackPanel)newItem.LabTitleRaw.Parent).Children.Remove(newItem.LabTitleRaw);
                else
                    newItem.SubTitle = title.Value;

                newItem.Tags = project.Tags;
                newItem.Description = project.Description.Replace("\r", "").Replace("\n", "");
                newItem.ShowDownloadBtn = showQuickDownload;

                newItem.LabVersion.Text = (showMcVersionDesc, showLoaderDesc) switch
                {
                    (true, true) =>
                        $"{(string.IsNullOrEmpty(partDesc) ? "" : partDesc + " ")}{gameVersionDescription}",
                    (true, false) => gameVersionDescription,
                    (false, true) => fullDesc,
                    _ => ""
                };

                if (!showMcVersionDesc && !showLoaderDesc)
                {
                    ((Grid)newItem.SvgIconVersion.Parent).Children.Remove(newItem.SvgIconVersion);
                    ((Grid)newItem.LabVersion.Parent).Children.Remove(newItem.LabVersion);
                    newItem.ColumnVersion1.Width = new GridLength(0);
                    newItem.ColumnVersion2.MaxWidth = 0;
                    newItem.ColumnVersion3.Width = new GridLength(0);
                }

                newItem.LabSource.Text = project.FromCurseForge ? "CurseForge" : "Modrinth";

                if (project.LastUpdate is not null)
                {
                    newItem.LabTime.Text = Lang.TimeSpan(project.LastUpdate.Value - DateTime.Now, 1);
                }
                else
                {
                    newItem.LabTime.Visibility = Visibility.Collapsed;
                    newItem.ColumnTime1.Width =
                        newItem.ColumnTime2.Width = newItem.ColumnTime3.Width = new GridLength(0);
                }

                newItem.LabDownload.Text = Lang.CompactNumber(project.DownloadCount);

                return newItem;
            })
            { Height = 64 };
    }

    public static MyListItem ToListItem(this ModComp.CompProject project)
    {
        return new MyListItem
        {
            Title = project.TranslatedName,
            Info = project.Description.Replace("\r", "").Replace("\n", ""),
            Logo = string.IsNullOrEmpty(project.LogoUrl) ? $"{ModBase.pathImage}Icons/NoIcon.png" : project.LogoUrl,
            Tags = project.Tags,
            Tag = project,
            LogoCornerRadius = new CornerRadius(6)
        };
    }

    public static void ApplyLogoToMyImage(this ModComp.CompProject project, MyImage img)
    {
        if (string.IsNullOrEmpty(project.LogoUrl))
        {
            img.Source = ModBase.pathImage + "Icons/NoIcon.png";
        }
        else
        {
            img.Source = project.LogoUrl;
            img.FallbackSource = ModDownload.DlSourceModGet(project.LogoUrl);
        }
    }

    /// <summary>
    /// 将当前文件信息实例化为虚拟化列表项控件。
    /// </summary>
    public static MyVirtualizingElement<MyListItem> ToListItem(this ModComp.CompFile file,
        MyListItem.ClickEventHandler onClick,
        MyIconButton.ClickEventHandler? onSaveClick = null,
        bool badDisplayName = false)
    {
        return new MyVirtualizingElement<MyListItem>(() =>
            {
                var title = badDisplayName ? file.FileName : file.DisplayName;
                var info = new List<string>();

                if (title != file.FileName.BeforeLast("."))
                    info.Add(file.FileName.BeforeLast("."));

                if (file.Dependencies.Any())
                    info.Add(Lang.Text("Download.Comp.Detail.FileList.DependencyCount", file.Dependencies.Count()));

                var snapshotKeywords = new[] { "w", "snapshot", "rc", "pre", "experimental", "-" };
                if (file.GameVersions.All(ver =>
                        !ver.Contains('.') || snapshotKeywords.Any(s => ver.ContainsF(s, true))))
                    info.Add(Lang.Text("Download.Comp.Detail.FileList.GameVersion", string.Join("、", file.GameVersions)));

                if (file.DownloadCount > 0)
                    info.Add(Lang.Text("Common.Format.DownloadCount", Lang.CompactNumber(file.DownloadCount)));

                info.Add(Lang.Text("Download.Comp.Detail.FileList.Updated", Lang.TimeSpan(file.ReleaseDate - DateTime.Now)));

                if (file.Status != ModComp.CompFileStatus.Release)
                    info.Add(file.StatusDescription);

                var newItem = new MyListItem
                {
                    Title = title,
                    SnapsToDevicePixels = true,
                    Height = 42,
                    Type = MyListItem.CheckType.Clickable,
                    Tag = file,
                    Info = string.Join("  |  ", info),
                    Logo = file.Status switch
                    {
                        ModComp.CompFileStatus.Release => ModBase.pathImage + "Icons/R.png",
                        ModComp.CompFileStatus.Beta => ModBase.pathImage + "Icons/B.png",
                        _ => ModBase.pathImage + "Icons/A.png"
                    }
                };
                newItem.Click += onClick;

                if (onSaveClick is not null)
                {
                    var btnSave = new MyIconButton { SvgIcon = "lucide/save", ToolTip = Lang.Text("Download.Version.SaveAs") };
                    ToolTipService.SetPlacement(btnSave, PlacementMode.Center);
                    ToolTipService.SetVerticalOffset(btnSave, 30);
                    ToolTipService.SetHorizontalOffset(btnSave, 2);
                    btnSave.Click += onSaveClick;
                    newItem.Buttons = new[] { btnSave };
                }

                return newItem;
            })
            { Height = 42 };
    }

    #region 快速下载（资源卡片下载按钮）

    /// <summary>
    /// 资源卡片的快速下载入口。
    /// </summary>
    public static void QuickDownload(ModComp.CompProject project)
    {
        ModBase.RunInNewThread(() =>
        {
            try
            {
                HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.Loading"), HintType.Info);
                var files = ModComp.FilterFilesByType(
                    ModComp.CompFilesGet(project.Id, project.FromCurseForge).Where(f => f.Available).ToList(),
                    project.Type);
                if (files.Count == 0)
                {
                    HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.NoFile"), HintType.Info);
                    return;
                }

                var behavior = Config.Download.Comp.QuickDownloadBehavior;
                if (behavior == 0)
                {
                    int? choice = ModBase.RunInUiWait(() =>
                    {
                        var options = new List<IMyRadio>
                        {
                            new MyRadioBox { Text = Lang.Text("Download.Comp.QuickDownload.ChooseMethod.CurrentInstance") },
                            new MyRadioBox { Text = Lang.Text("Download.Comp.QuickDownload.ChooseMethod.AskInstance") },
                            new MyRadioBox { Text = Lang.Text("Download.Comp.QuickDownload.ChooseMethod.AskPath") }
                        };
                        return ModMain.MyMsgBoxSelect(options,
                            Lang.Text("Download.Comp.QuickDownload.ChooseMethod.Title"),
                            button1: Lang.Text("Common.Action.Continue"),
                            button2: Lang.Text("Common.Action.Cancel"));
                    });
                    if (choice is null) return;
                    behavior = choice.Value + 1;
                }

                switch (behavior)
                {
                    case 1:
                        _QuickDownloadToInstance(project, files, ModInstanceList.McMcInstanceSelected);
                        break;
                    case 2:
                    {
                        var instances = _QuickDownloadPickInstances(project, files);
                        if (instances is null) return;
                        var startedTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var instance in instances)
                            _QuickDownloadToInstance(project, files, instance, startedTargets);
                        break;
                    }
                    case 3:
                        _QuickDownloadToFolder(project, files);
                        break;
                }
            }
            catch (Exception ex)
            {
                ModBase.Log(
                    ex,
                    "[Comp] 快速下载失败",
                    ModBase.LogLevel.Feedback,
                    userSummary: Lang.Text("Minecraft.Comp.Error.OperationFailed"));
            }
        }, "Comp QuickDownload");
    }

    private static void _QuickDownloadToInstance(ModComp.CompProject project, List<ModComp.CompFile> files,
        McInstance? instance, ISet<string>? startedTargets = null)
    {
        if (instance is null)
        {
            HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.NoInstance"), HintType.Info);
            return;
        }
        if (!instance.IsLoaded) instance.Load();
        var compatible = files
            .Where(f => ModComp.IsInstanceSuitableForFile(instance, f, ModComp.ResolveLoaders(f, project)))
            .ToList();
        var file = ModComp.PickLatestFile(compatible);
        if (file is null)
        {
            HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.NoCompatibleFile"), HintType.Info);
            return;
        }
        var folder = instance.PathIndie + ModComp.GetSubFolder(project.Type);
        Directory.CreateDirectory(folder);
        var target = Path.Combine(folder, ModComp.CompFileNameGet(project, file));
        if (startedTargets is not null && !startedTargets.Add(target))
            return;
        _StartQuickDownload(file, target);
        HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.DownloadStarted", project.RawName), HintType.Success);
    }

    private static List<McInstance>? _QuickDownloadPickInstances(ModComp.CompProject project, List<ModComp.CompFile> files)
    {
        var needLoad = ModInstanceList.mcInstanceListLoader.State != PCLX.Core.Utils.LoadState.Finished;
        if (needLoad)
        {
            HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.Loading"), HintType.Info);
            ModLoader.LoaderFolderRun(ModInstanceList.mcInstanceListLoader, ModFolder.mcFolderSelected,
                ModLoader.LoaderFolderRunType.ForceRun, 1, "versions\\", true);
        }
        var compatible = ModInstanceList.mcInstanceList.Values
            .SelectMany(l => l)
            .Where(v => v is not null && files.Any(f => ModComp.IsInstanceSuitableForFile(v, f, ModComp.ResolveLoaders(f, project))))
            .ToList();
        if (compatible.Count == 0)
        {
            HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.NoCompatibleInstance"), HintType.Info);
            return null;
        }
        var current = ModInstanceList.McMcInstanceSelected;
        if (current is not null)
            compatible = compatible
                .OrderBy(v => v == current ? 0 : 1)
                .ThenBy(v => v.Name)
                .ToList();
        var indices = ModBase.RunInUiWait(() =>
        {
            var options = compatible
                .Select(v => new MyListItem { Title = v.Name })
                .ToList();
            return ModMain.MyMsgBoxMultiSelect(options,
                Lang.Text("Download.Comp.QuickDownload.ChooseInstance.Title"),
                button1: Lang.Text("Common.Action.Continue"),
                button2: Lang.Text("Common.Action.Cancel"));
        });
        if (indices is null) return null;
        return indices.Select(i => compatible[i]).ToList();
    }

    private static void _QuickDownloadToFolder(ModComp.CompProject project, List<ModComp.CompFile> files)
    {
        var file = ModComp.PickLatestFile(files);
        if (file is null)
        {
            HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.NoFile"), HintType.Info);
            return;
        }
        var saveFolder = ModBase.RunInUiWait(() =>
            SystemDialogs.SelectFolder(Lang.Text("Download.Comp.QuickDownload.Hint.SelectFolder")));
        if (string.IsNullOrWhiteSpace(saveFolder)) return;
        var target = Path.Combine(saveFolder, ModComp.CompFileNameGet(project, file));
        _StartQuickDownload(file, target);
        HintService.Hint(Lang.Text("Download.Comp.QuickDownload.Hint.DownloadStarted", project.RawName), HintType.Success);
    }

    private static void _StartQuickDownload(ModComp.CompFile file, string target)
    {
        var loader = ModComp.CreateQuickDownloadLoader(file, target);
        loader.OnStateChanged = ModDownloadLib.LoaderStateChangedHintOnly;
        loader.Start(1);
        ModLoader.LoaderTaskbarAdd(loader);
        ModMain.frmMain.BtnExtraDownload.ShowRefresh();
        ModMain.frmMain.BtnExtraDownload.Ribble();
    }

    #endregion

    /// <summary>
    /// 预载包含大量 CompFile 的卡片，添加必要的元素和前置列表。
    /// </summary>
    public static void CompFilesCardPreload(StackPanel stack, List<ModComp.CompFile> files)
    {
        var deps = files.SelectMany(f => f.Dependencies).Distinct().ToList();
        var optionalDeps = files.SelectMany(f => f.OptionalDependencies).Distinct().ToList();
        if (!deps.Any() && !optionalDeps.Any())
            return;

        _AddDependencyBar(stack, deps,
            Lang.Text("Download.Comp.Detail.FileList.RequiredDependencies"), collapsed: false);
        _AddDependencyBar(stack, optionalDeps,
            Lang.Text("Download.Comp.Detail.FileList.OptionalDependencies"), collapsed: true);

        stack.Children.Add(new TextBlock
        {
            Text = Lang.Text("Download.Comp.Detail.FileList.VersionList"), FontSize = 14d,
            HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(6d, 12d, 0d, 5d)
        });
    }

    private static void _AddDependencyBar(StackPanel stack, List<string> depIds, string title, bool collapsed)
    {
        if (depIds is null || !depIds.Any())
            return;

        depIds.Sort();
        var projects = new List<ModComp.CompProject>();
        foreach (var dep in depIds)
        {
            if (ModComp.compProjectCache.TryGetValue(dep, out var project))
                projects.Add(project);
            else
                ModBase.Log($"[Comp] 未找到 ID {dep} 的前置信息", ModBase.LogLevel.Debug);
        }
        if (!projects.Any())
            return;

        var bar = new MyCollapseBar
        {
            Title = $"{title} ({projects.Count})",
            IsCollapsed = collapsed
        };
        foreach (var project in projects)
            bar.ContentPanel.Children.Add(project.ToCompItem(false, false));

        stack.Children.Add(bar);
    }
}
