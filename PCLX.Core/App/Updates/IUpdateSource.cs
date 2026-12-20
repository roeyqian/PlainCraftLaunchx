using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Nodes;
using PCLX.Core.Utils.Exts;
using PCLX.Core.Utils.Compatibility;
using ModBase = PCLX.Core.Utils.CompatibilityRuntime;
namespace PCL;

public interface IUpdateSource
{
    string SourceName { get; set; }

    /// <summary>
    ///     是否可用，根据本地情况判断
    /// </summary>
    /// <returns></returns>
    bool IsAvailable();

    /// <summary>
    ///     确保最新版本
    /// </summary>
    /// <returns>True 表示更新成功，False 表示没有数据更新</returns>
    bool RefreshCache();

    VersionDataModel GetLatestVersion(UpdateChannel channel, UpdateArch arch);
    VersionAnnouncementDataModel GetAnnouncementList();
    List<ModLoader.LoaderBase> GetDownloadLoader(UpdateChannel channel, UpdateArch arch, string output);
}