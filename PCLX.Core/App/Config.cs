using PCLX.Core.App.Configuration;

namespace PCLX.Core.App;

/// <summary>
/// 全局配置类。
/// </summary>
// ReSharper disable InconsistentNaming
public static class Config
{
    /// <summary>
    /// 系统配置。
    /// </summary>
    public static readonly SystemConfigGroup System = SystemConfigGroup.SINGLE_INSTANCE;

    public sealed class SystemConfigGroup : ConfigGroup
    {
        /// <summary>
        /// 禁用硬件加速。
        /// </summary>
        public bool DisableHardwareAcceleration { get => DisableHardwareAccelerationConfig.GetValue(); set => DisableHardwareAccelerationConfig.SetValue(value); }
        public ConfigItem<bool> DisableHardwareAccelerationConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemDisableHardwareAcceleration"); } = null!;

        /// <summary>
        /// 遥测。
        /// </summary>
        public bool Telemetry { get => TelemetryConfig.GetValue(); set => TelemetryConfig.SetValue(value); }
        public ConfigItem<bool> TelemetryConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemTelemetry"); } = null!;

        /// <summary>
        /// 实时日志最大行数。
        /// </summary>
        public int MaxGameLog { get => MaxGameLogConfig.GetValue(); set => MaxGameLogConfig.SetValue(value); }
        public ConfigItem<int> MaxGameLogConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemMaxLog"); } = null!;

        /// <summary>
        /// 动画帧率上限。
        /// </summary>
        public int AnimationFpsLimit { get => AnimationFpsLimitConfig.GetValue(); set => AnimationFpsLimitConfig.SetValue(value); }
        public ConfigItem<int> AnimationFpsLimitConfig { get => field ??= ConfigService.GetConfigItem<int>("UiAniFPS"); } = null!;

        public string Profiles { get => ProfilesConfig.GetValue(); set => ProfilesConfig.SetValue(value); }
        public ConfigItem<string> ProfilesConfig { get => field ??= ConfigService.GetConfigItem<string>("Profile"); } = null!;

        public static readonly SystemConfigGroup SINGLE_INSTANCE = new();
        private SystemConfigGroup()
        {
            Scopes = [
                DisableHardwareAccelerationConfig,
                TelemetryConfig,
                MaxGameLogConfig,
                AnimationFpsLimitConfig,
                ProfilesConfig
            ];
        }
    }

    /// <summary>
    /// 网络配置。
    /// </summary>
    public static readonly NetworkConfigGroup Network = NetworkConfigGroup.SINGLE_INSTANCE;

    public sealed class NetworkConfigGroup : ConfigGroup
    {
        public bool EnableDoH { get => EnableDoHConfig.GetValue(); set => EnableDoHConfig.SetValue(value); }
        public ConfigItem<bool> EnableDoHConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemNetEnableDoH"); } = null!;

        public readonly HttpProxyConfigGroup HttpProxy = HttpProxyConfigGroup.SINGLE_INSTANCE;

        public sealed class HttpProxyConfigGroup : ConfigGroup
        {
            public string CustomAddress { get => CustomAddressConfig.GetValue(); set => CustomAddressConfig.SetValue(value); }
            public ConfigItem<string> CustomAddressConfig { get => field ??= ConfigService.GetConfigItem<string>("SystemHttpProxy"); } = null!;

            public int Type { get => TypeConfig.GetValue(); set => TypeConfig.SetValue(value); }
            public ConfigItem<int> TypeConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemHttpProxyType"); } = null!;

            public string CustomUsername { get => CustomUsernameConfig.GetValue(); set => CustomUsernameConfig.SetValue(value); }
            public ConfigItem<string> CustomUsernameConfig { get => field ??= ConfigService.GetConfigItem<string>("SystemHttpProxyCustomUsername"); } = null!;

            public string CustomPassword { get => CustomPasswordConfig.GetValue(); set => CustomPasswordConfig.SetValue(value); }
            public ConfigItem<string> CustomPasswordConfig { get => field ??= ConfigService.GetConfigItem<string>("SystemHttpProxyCustomPassword"); } = null!;

                public static readonly HttpProxyConfigGroup SINGLE_INSTANCE = new();
            private HttpProxyConfigGroup()
            {
                Scopes = [
                    CustomAddressConfig,
                    TypeConfig,
                    CustomUsernameConfig,
                    CustomPasswordConfig
                ];
            }
        }

        public static readonly NetworkConfigGroup SINGLE_INSTANCE = new();
        private NetworkConfigGroup()
        {
            Scopes = [
                EnableDoHConfig,
                HttpProxy
            ];
        }
    }

    /// <summary>
    /// 调试配置
    /// </summary>
    public static readonly DebugConfigGroup Debug = DebugConfigGroup.SINGLE_INSTANCE;

    public sealed class DebugConfigGroup : ConfigGroup
    {
        public bool Enabled { get => EnabledConfig.GetValue(); set => EnabledConfig.SetValue(value); }
        public ConfigItem<bool> EnabledConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemDebugMode"); } = null!;

        public int AnimationSpeed { get => AnimationSpeedConfig.GetValue(); set => AnimationSpeedConfig.SetValue(value); }
        public ConfigItem<int> AnimationSpeedConfig { get => field ??= ConfigService.GetConfigItem<int>("SystemDebugAnim"); } = null!;

        public bool AddRandomDelay { get => AddRandomDelayConfig.GetValue(); set => AddRandomDelayConfig.SetValue(value); }
        public ConfigItem<bool> AddRandomDelayConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemDebugDelay"); } = null!;

        public bool DontCopy { get => DontCopyConfig.GetValue(); set => DontCopyConfig.SetValue(value); }
        public ConfigItem<bool> DontCopyConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemDebugSkipCopy"); } = null!;

        public bool AllowRestrictedFeature { get => AllowRestrictedFeatureConfig.GetValue(); set => AllowRestrictedFeatureConfig.SetValue(value); }
        public ConfigItem<bool> AllowRestrictedFeatureConfig { get => field ??= ConfigService.GetConfigItem<bool>("SystemDebugAllowRestrictedFeature"); } = null!;

        public static readonly DebugConfigGroup SINGLE_INSTANCE = new();
        private DebugConfigGroup()
        {
            Scopes = [
                EnabledConfig,
                AnimationSpeedConfig,
                AddRandomDelayConfig,
                DontCopyConfig,
                AllowRestrictedFeatureConfig
            ];
        }
    }

    /// <summary>
    /// 下载配置。
    /// </summary>
    public static readonly DownloadConfigGroup Download = DownloadConfigGroup.SINGLE_INSTANCE;

    public sealed class DownloadConfigGroup : ConfigGroup
    {
        // 保留原配置键，升级后仍沿用用户已设置的数值（值 + 1 为连接上限）。

        public int ThreadLimit { get => ThreadLimitConfig.GetValue(); set => ThreadLimitConfig.SetValue(value); }
        public ConfigItem<int> ThreadLimitConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadThread"); } = null!;

        public int FileConnectionLimit { get => FileConnectionLimitConfig.GetValue(); set => FileConnectionLimitConfig.SetValue(value); }
        public ConfigItem<int> FileConnectionLimitConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadFileConnection"); } = null!;

        public int SpeedLimit { get => SpeedLimitConfig.GetValue(); set => SpeedLimitConfig.SetValue(value); }
        public ConfigItem<int> SpeedLimitConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadSpeed"); } = null!;

        public DownloadHttpMode HttpMode { get => HttpModeConfig.GetValue(); set => HttpModeConfig.SetValue(value); }
        public ConfigItem<DownloadHttpMode> HttpModeConfig { get => field ??= ConfigService.GetConfigItem<DownloadHttpMode>("ToolDownloadHttpMode"); } = null!;

        public int FileSource { get => FileSourceConfig.GetValue(); set => FileSourceConfig.SetValue(value); }
        public ConfigItem<int> FileSourceConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadSource"); } = null!;

        public int VersionListSource { get => VersionListSourceConfig.GetValue(); set => VersionListSourceConfig.SetValue(value); }
        public ConfigItem<int> VersionListSourceConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadVersion"); } = null!;

        public bool AutoSelectInstance { get => AutoSelectInstanceConfig.GetValue(); set => AutoSelectInstanceConfig.SetValue(value); }
        public ConfigItem<bool> AutoSelectInstanceConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolDownloadAutoSelectVersion"); } = null!;

        public bool FixAuthLib { get => FixAuthLibConfig.GetValue(); set => FixAuthLibConfig.SetValue(value); }
        public ConfigItem<bool> FixAuthLibConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolFixAuthlib"); } = null!;

        /// <summary>
        /// 第三方资源配置。
        /// </summary>
        public readonly CompConfigGroup Comp = CompConfigGroup.SINGLE_INSTANCE;

        public sealed class CompConfigGroup : ConfigGroup
        {
            public int NameFormatV1 { get => NameFormatV1Config.GetValue(); set => NameFormatV1Config.SetValue(value); }
            public ConfigItem<int> NameFormatV1Config { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadTranslate"); } = null!;

            public int NameFormatV2 { get => NameFormatV2Config.GetValue(); set => NameFormatV2Config.SetValue(value); }
            public ConfigItem<int> NameFormatV2Config { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadTranslateV2"); } = null!;

            public bool IgnoreQuilt { get => IgnoreQuiltConfig.GetValue(); set => IgnoreQuiltConfig.SetValue(value); }
            public ConfigItem<bool> IgnoreQuiltConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolDownloadIgnoreQuilt"); } = null!;

            public bool AutoInstallDependencies { get => AutoInstallDependenciesConfig.GetValue(); set => AutoInstallDependenciesConfig.SetValue(value); }
            public ConfigItem<bool> AutoInstallDependenciesConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolDownloadAutoInstallDependencies"); } = null!;

            public bool ReadClipboard { get => ReadClipboardConfig.GetValue(); set => ReadClipboardConfig.SetValue(value); }
            public ConfigItem<bool> ReadClipboardConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolDownloadClipboard"); } = null!;

            public int CompSourceSolution { get => CompSourceSolutionConfig.GetValue(); set => CompSourceSolutionConfig.SetValue(value); }
            public ConfigItem<int> CompSourceSolutionConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadMod"); } = null!;

            public int UiCompNameSolution { get => UiCompNameSolutionConfig.GetValue(); set => UiCompNameSolutionConfig.SetValue(value); }
            public ConfigItem<int> UiCompNameSolutionConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolModLocalNameStyle"); } = null!;

            public int QuickDownloadBehavior { get => QuickDownloadBehaviorConfig.GetValue(); set => QuickDownloadBehaviorConfig.SetValue(value); }
            public ConfigItem<int> QuickDownloadBehaviorConfig { get => field ??= ConfigService.GetConfigItem<int>("ToolDownloadQuickBehavior"); } = null!;

                public static readonly CompConfigGroup SINGLE_INSTANCE = new();
            private CompConfigGroup()
            {
                Scopes = [
                    NameFormatV1Config,
                    NameFormatV2Config,
                    IgnoreQuiltConfig,
                    AutoInstallDependenciesConfig,
                    ReadClipboardConfig,
                    CompSourceSolutionConfig,
                    UiCompNameSolutionConfig,
                    QuickDownloadBehaviorConfig
                ];
            }
        }

        public static readonly DownloadConfigGroup SINGLE_INSTANCE = new();
        private DownloadConfigGroup()
        {
            Scopes = [
                ThreadLimitConfig,
                FileConnectionLimitConfig,
                SpeedLimitConfig,
                HttpModeConfig,
                FileSourceConfig,
                VersionListSourceConfig,
                AutoSelectInstanceConfig,
                FixAuthLibConfig,
                Comp
            ];
        }
    }

    /// <summary>
    /// 工具配置。
    /// </summary>
    public static readonly ToolConfigGroup Tool = ToolConfigGroup.SINGLE_INSTANCE;

    public sealed class ToolConfigGroup : ConfigGroup
    {
        public bool AutoChangeLanguage { get => AutoChangeLanguageConfig.GetValue(); set => AutoChangeLanguageConfig.SetValue(value); }
        public ConfigItem<bool> AutoChangeLanguageConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolHelpChinese"); } = null!;

        public bool ReleaseNotification { get => ReleaseNotificationConfig.GetValue(); set => ReleaseNotificationConfig.SetValue(value); }
        public ConfigItem<bool> ReleaseNotificationConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolUpdateRelease"); } = null!;

        public bool SnapshotNotification { get => SnapshotNotificationConfig.GetValue(); set => SnapshotNotificationConfig.SetValue(value); }
        public ConfigItem<bool> SnapshotNotificationConfig { get => field ??= ConfigService.GetConfigItem<bool>("ToolUpdateSnapshot"); } = null!;

        public static readonly ToolConfigGroup SINGLE_INSTANCE = new();
        private ToolConfigGroup()
        {
            Scopes = [
                AutoChangeLanguageConfig,
                ReleaseNotificationConfig,
                SnapshotNotificationConfig
            ];
        }
    }

    /// <summary>
    /// 个性化配置。
    /// </summary>
    public static readonly PreferenceConfigGroup Preference = PreferenceConfigGroup.SINGLE_INSTANCE;

    public sealed class PreferenceConfigGroup : ConfigGroup
    {
        /// <summary>
        /// 启动时显示 Logo。
        /// </summary>
        public bool ShowStartupLogo { get => ShowStartupLogoConfig.GetValue(); set => ShowStartupLogoConfig.SetValue(value); }
        public ConfigItem<bool> ShowStartupLogoConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiLauncherLogo"); } = null!;

        /// <summary>
        /// 锁定窗口大小。
        /// </summary>
        public bool LockWindowSize { get => LockWindowSizeConfig.GetValue(); set => LockWindowSizeConfig.SetValue(value); }
        public ConfigItem<bool> LockWindowSizeConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiLockWindowSize"); } = null!;

        /// <summary>
        /// 在启动游戏时显示你知道吗。
        /// </summary>
        public bool ShowLaunchingHint { get => ShowLaunchingHintConfig.GetValue(); set => ShowLaunchingHintConfig.SetValue(value); }
        public ConfigItem<bool> ShowLaunchingHintConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiShowLaunchingHint"); } = null!;

        /// <summary>
        /// 标题内容类型。
        /// </summary>
        public LauncherTitleType WindowTitleType { get => WindowTitleTypeConfig.GetValue(); set => WindowTitleTypeConfig.SetValue(value); }
        public ConfigItem<LauncherTitleType> WindowTitleTypeConfig { get => field ??= ConfigService.GetConfigItem<LauncherTitleType>("UiLogoType"); } = null!;

        /// <summary>
        /// 窗口标题文本。
        /// </summary>
        public string WindowTitleCustomText { get => WindowTitleCustomTextConfig.GetValue(); set => WindowTitleCustomTextConfig.SetValue(value); }
        public ConfigItem<string> WindowTitleCustomTextConfig { get => field ??= ConfigService.GetConfigItem<string>("UiLogoText"); } = null!;

        /// <summary>
        /// 导航栏居左。
        /// </summary>
        public bool TopBarLeftAlign { get => TopBarLeftAlignConfig.GetValue(); set => TopBarLeftAlignConfig.SetValue(value); }
        public ConfigItem<bool> TopBarLeftAlignConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiLogoLeft"); } = null!;

        /// <summary>
        /// 全局字体。
        /// </summary>
        public string Font { get => FontConfig.GetValue(); set => FontConfig.SetValue(value); }
        public ConfigItem<string> FontConfig { get => field ??= ConfigService.GetConfigItem<string>("UiFont"); } = null!;

        /// <summary>
        /// MOTD 字体。
        /// </summary>
        public string MotdFont { get => MotdFontConfig.GetValue(); set => MotdFontConfig.SetValue(value); }
        public ConfigItem<string> MotdFontConfig { get => field ??= ConfigService.GetConfigItem<string>("UiMotdFont"); } = null!;

        /// <summary>
        /// 详细实例分类。
        /// </summary>
        public bool DetailedInstanceClassification { get => DetailedInstanceClassificationConfig.GetValue(); set => DetailedInstanceClassificationConfig.SetValue(value); }
        public ConfigItem<bool> DetailedInstanceClassificationConfig { get => field ??= ConfigService.GetConfigItem<bool>("DetailedInstanceClassification"); } = null!;

        /// <summary>
        /// 本地化配置。
        /// </summary>
        public readonly LocalizationConfigGroup Localization = LocalizationConfigGroup.SINGLE_INSTANCE;

        public sealed class LocalizationConfigGroup : ConfigGroup
        {
            /// <summary>
            /// UI 语言。auto 表示跟随系统语言。
            /// </summary>
            public string Language { get => LanguageConfig.GetValue(); set => LanguageConfig.SetValue(value); }
            public ConfigItem<string> LanguageConfig { get => field ??= ConfigService.GetConfigItem<string>("UiLanguage"); } = null!;

            /// <summary>
            /// UI 展示格式所使用的区域性。auto 表示跟随系统区域格式。
            /// </summary>
            public string FormatCulture { get => FormatCultureConfig.GetValue(); set => FormatCultureConfig.SetValue(value); }
            public ConfigItem<string> FormatCultureConfig { get => field ??= ConfigService.GetConfigItem<string>("UiFormatCulture"); } = null!;

            /// <summary>
            /// 区域覆盖。auto 表示自动判断。
            /// </summary>
            public string Region { get => RegionConfig.GetValue(); set => RegionConfig.SetValue(value); }
            public ConfigItem<string> RegionConfig { get => field ??= ConfigService.GetConfigItem<string>("UiRegion"); } = null!;

                public static readonly LocalizationConfigGroup SINGLE_INSTANCE = new();
            private LocalizationConfigGroup()
            {
                Scopes = [
                    LanguageConfig,
                    FormatCultureConfig,
                    RegionConfig
                ];
            }
        }

        /// <summary>
        /// 界面主题配置。
        /// </summary>
        public readonly ThemeConfigGroup Theme = ThemeConfigGroup.SINGLE_INSTANCE;

        public sealed class ThemeConfigGroup : ConfigGroup
        {
            /// <summary>
            /// 配色主题模式。
            /// </summary>
            public ColorMode ColorMode { get => ColorModeConfig.GetValue(); set => ColorModeConfig.SetValue(value); }
            public ConfigItem<ColorMode> ColorModeConfig { get => field ??= ConfigService.GetConfigItem<ColorMode>("UiDarkMode"); } = null!;

            /// <summary>
            /// 暗色配色主题。
            /// </summary>
            public ColorTheme DarkColor { get => DarkColorConfig.GetValue(); set => DarkColorConfig.SetValue(value); }
            public ConfigItem<ColorTheme> DarkColorConfig { get => field ??= ConfigService.GetConfigItem<ColorTheme>("UiDarkColor"); } = null!;

            /// <summary>
            /// 亮色配色主题。
            /// </summary>
            public ColorTheme LightColor { get => LightColorConfig.GetValue(); set => LightColorConfig.SetValue(value); }
            public ConfigItem<ColorTheme> LightColorConfig { get => field ??= ConfigService.GetConfigItem<ColorTheme>("UiLightColor"); } = null!;

            /// <summary>
            /// 窗口透明度。
            /// </summary>
            public int WindowOpacity { get => WindowOpacityConfig.GetValue(); set => WindowOpacityConfig.SetValue(value); }
            public ConfigItem<int> WindowOpacityConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherTransparent"); } = null!;

            /// <summary>
            /// 自定义主题：色相 (H)。
            /// </summary>
            public int WindowHue { get => WindowHueConfig.GetValue(); set => WindowHueConfig.SetValue(value); }
            public ConfigItem<int> WindowHueConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherHue"); } = null!;

            /// <summary>
            /// 自定义主题：饱和度 (S)。
            /// </summary>
            public int WindowSat { get => WindowSatConfig.GetValue(); set => WindowSatConfig.SetValue(value); }
            public ConfigItem<int> WindowSatConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherSat"); } = null!;

            /// <summary>
            /// 自定义主题：明度 (L)。
            /// </summary>
            public int WindowLight { get => WindowLightConfig.GetValue(); set => WindowLightConfig.SetValue(value); }
            public ConfigItem<int> WindowLightConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherLight"); } = null!;

            /// <summary>
            /// 自定义主题：色相渐变。
            /// </summary>
            public int WindowDelta { get => WindowDeltaConfig.GetValue(); set => WindowDeltaConfig.SetValue(value); }
            public ConfigItem<int> WindowDeltaConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherDelta"); } = null!;

            /// <summary>
            /// 传说中的主题选择，但是没卵用。
            /// </summary>
            public int ThemeSelected { get => ThemeSelectedConfig.GetValue(); set => ThemeSelectedConfig.SetValue(value); }
            public ConfigItem<int> ThemeSelectedConfig { get => field ??= ConfigService.GetConfigItem<int>("UiLauncherTheme"); } = null!;

                public static readonly ThemeConfigGroup SINGLE_INSTANCE = new();
            private ThemeConfigGroup()
            {
                Scopes = [
                    ColorModeConfig,
                    DarkColorConfig,
                    LightColorConfig,
                    WindowOpacityConfig,
                    WindowHueConfig,
                    WindowSatConfig,
                    WindowLightConfig,
                    WindowDeltaConfig,
                    ThemeSelectedConfig
                ];
            }
        }

        /// <summary>
        /// 背景内容。
        /// </summary>
        public readonly BackgroundConfigGroup Background = BackgroundConfigGroup.SINGLE_INSTANCE;

        public sealed class BackgroundConfigGroup : ConfigGroup
        {
            /// <summary>
            /// 彩色底部填充。
            /// </summary>
            public bool BackgroundColorful { get => BackgroundColorfulConfig.GetValue(); set => BackgroundColorfulConfig.SetValue(value); }
            public ConfigItem<bool> BackgroundColorfulConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiBackgroundColorful"); } = null!;

            /// <summary>
            /// 透明度。
            /// </summary>
            public int WallpaperOpacity { get => WallpaperOpacityConfig.GetValue(); set => WallpaperOpacityConfig.SetValue(value); }
            public ConfigItem<int> WallpaperOpacityConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBackgroundOpacity"); } = null!;

            /// <summary>
            /// 旋转。
            /// </summary>
            public int WallpaperCarousel { get => WallpaperCarouselConfig.GetValue(); set => WallpaperCarouselConfig.SetValue(value); }
            public ConfigItem<int> WallpaperCarouselConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBackgroundCarousel"); } = null!;

            /// <summary>
            /// 模糊遮罩。
            /// </summary>
            public int WallpaperBlurRadius { get => WallpaperBlurRadiusConfig.GetValue(); set => WallpaperBlurRadiusConfig.SetValue(value); }
            public ConfigItem<int> WallpaperBlurRadiusConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBackgroundBlur"); } = null!;

            /// <summary>
            /// 内容裁剪模式。
            /// </summary>
            public int WallpaperSuitMode { get => WallpaperSuitModeConfig.GetValue(); set => WallpaperSuitModeConfig.SetValue(value); }
            public ConfigItem<int> WallpaperSuitModeConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBackgroundSuit"); } = null!;

            /// <summary>
            /// 视频自动暂停。
            /// </summary>
            public bool AutoPauseVideo { get => AutoPauseVideoConfig.GetValue(); set => AutoPauseVideoConfig.SetValue(value); }
            public ConfigItem<bool> AutoPauseVideoConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiAutoPauseVideo"); } = null!;

                public static readonly BackgroundConfigGroup SINGLE_INSTANCE = new();
            private BackgroundConfigGroup()
            {
                Scopes = [
                    BackgroundColorfulConfig,
                    WallpaperOpacityConfig,
                    WallpaperCarouselConfig,
                    WallpaperBlurRadiusConfig,
                    WallpaperSuitModeConfig,
                    AutoPauseVideoConfig
                ];
            }
        }

        /// <summary>
        /// 高级材质。
        /// </summary>
        public readonly BlurConfigGroup Blur = BlurConfigGroup.SINGLE_INSTANCE;

        public sealed class BlurConfigGroup : ConfigGroup
        {
            /// <summary>
            /// 是否启用。
            /// </summary>
            public bool IsEnabled { get => IsEnabledConfig.GetValue(); set => IsEnabledConfig.SetValue(value); }
            public ConfigItem<bool> IsEnabledConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiBlur"); } = null!;

            /// <summary>
            /// 模糊半径。
            /// </summary>
            public int Radius { get => RadiusConfig.GetValue(); set => RadiusConfig.SetValue(value); }
            public ConfigItem<int> RadiusConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBlurValue"); } = null!;

            /// <summary>
            /// 采样率。
            /// </summary>
            public int SamplingRate { get => SamplingRateConfig.GetValue(); set => SamplingRateConfig.SetValue(value); }
            public ConfigItem<int> SamplingRateConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBlurSamplingRate"); } = null!;

            /// <summary>
            /// 模糊方法。
            /// </summary>
            public int KernelType { get => KernelTypeConfig.GetValue(); set => KernelTypeConfig.SetValue(value); }
            public ConfigItem<int> KernelTypeConfig { get => field ??= ConfigService.GetConfigItem<int>("UiBlurType"); } = null!;

                public static readonly BlurConfigGroup SINGLE_INSTANCE = new();
            private BlurConfigGroup()
            {
                Scopes = [
                    IsEnabledConfig,
                    RadiusConfig,
                    SamplingRateConfig,
                    KernelTypeConfig
                ];
            }
        }

        /// <summary>
        /// 自定义主页。
        /// </summary>
        public readonly HomepageConfigGroup Homepage = HomepageConfigGroup.SINGLE_INSTANCE;

        public sealed class HomepageConfigGroup : ConfigGroup
        {
            /// <summary>
            /// 主页来源类型。
            /// </summary>
            public int Type { get => TypeConfig.GetValue(); set => TypeConfig.SetValue(value); }
            public ConfigItem<int> TypeConfig { get => field ??= ConfigService.GetConfigItem<int>("UiCustomType"); } = null!;

            /// <summary>
            /// 预设选项。
            /// </summary>
            public int SelectedPreset { get => SelectedPresetConfig.GetValue(); set => SelectedPresetConfig.SetValue(value); }
            public ConfigItem<int> SelectedPresetConfig { get => field ??= ConfigService.GetConfigItem<int>("UiCustomPreset"); } = null!;

            /// <summary>
            /// 自定义 URL。
            /// </summary>
            public string CustomUrl { get => CustomUrlConfig.GetValue(); set => CustomUrlConfig.SetValue(value); }
            public ConfigItem<string> CustomUrlConfig { get => field ??= ConfigService.GetConfigItem<string>("UiCustomNet"); } = null!;

                public static readonly HomepageConfigGroup SINGLE_INSTANCE = new();
            private HomepageConfigGroup()
            {
                Scopes = [
                    TypeConfig,
                    SelectedPresetConfig,
                    CustomUrlConfig
                ];
            }
        }

        /// <summary>
        /// 背景音乐。
        /// </summary>
        public readonly MusicConfigGroup Music = MusicConfigGroup.SINGLE_INSTANCE;

        public sealed class MusicConfigGroup : ConfigGroup
        {
            /// <summary>
            /// 音量。
            /// </summary>
            public int Volume { get => VolumeConfig.GetValue(); set => VolumeConfig.SetValue(value); }
            public ConfigItem<int> VolumeConfig { get => field ??= ConfigService.GetConfigItem<int>("UiMusicVolume"); } = null!;

            /// <summary>
            /// 启动游戏后自动暂停。
            /// </summary>
            public bool StopInGame { get => StopInGameConfig.GetValue(); set => StopInGameConfig.SetValue(value); }
            public ConfigItem<bool> StopInGameConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiMusicStop"); } = null!;

            /// <summary>
            /// 启动游戏后自动开始播放。
            /// </summary>
            public bool StartInGame { get => StartInGameConfig.GetValue(); set => StartInGameConfig.SetValue(value); }
            public ConfigItem<bool> StartInGameConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiMusicStart"); } = null!;

            /// <summary>
            /// 自动开始播放。
            /// </summary>
            public bool StartOnStartup { get => StartOnStartupConfig.GetValue(); set => StartOnStartupConfig.SetValue(value); }
            public ConfigItem<bool> StartOnStartupConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiMusicAuto"); } = null!;

            /// <summary>
            /// 随机播放。
            /// </summary>
            public bool ShufflePlayback { get => ShufflePlaybackConfig.GetValue(); set => ShufflePlaybackConfig.SetValue(value); }
            public ConfigItem<bool> ShufflePlaybackConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiMusicRandom"); } = null!;

            /// <summary>
            /// 启用 SMTC。
            /// </summary>
            public bool EnableSMTC { get => EnableSMTCConfig.GetValue(); set => EnableSMTCConfig.SetValue(value); }
            public ConfigItem<bool> EnableSMTCConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiMusicSMTC"); } = null!;

                public static readonly MusicConfigGroup SINGLE_INSTANCE = new();
            private MusicConfigGroup()
            {
                Scopes = [
                    VolumeConfig,
                    StopInGameConfig,
                    StartInGameConfig,
                    StartOnStartupConfig,
                    ShufflePlaybackConfig,
                    EnableSMTCConfig
                ];
            }
        }

        /// <summary>
        /// 功能隐藏。
        /// </summary>
        public readonly HideConfigGroup Hide = HideConfigGroup.SINGLE_INSTANCE;

        public sealed class HideConfigGroup : ConfigGroup
        {
            // 主页面

            public bool PageDownload { get => PageDownloadConfig.GetValue(); set => PageDownloadConfig.SetValue(value); }
            public ConfigItem<bool> PageDownloadConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenPageDownload"); } = null!;

            public bool PageSetup { get => PageSetupConfig.GetValue(); set => PageSetupConfig.SetValue(value); }
            public ConfigItem<bool> PageSetupConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenPageSetup"); } = null!;

            public bool PageTools { get => PageToolsConfig.GetValue(); set => PageToolsConfig.SetValue(value); }
            public ConfigItem<bool> PageToolsConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenPageTools"); } = null!;

            // 子页面 设置

            public bool SetupLaunch { get => SetupLaunchConfig.GetValue(); set => SetupLaunchConfig.SetValue(value); }
            public ConfigItem<bool> SetupLaunchConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupLaunch"); } = null!;

            public bool SetupUi { get => SetupUiConfig.GetValue(); set => SetupUiConfig.SetValue(value); }
            public ConfigItem<bool> SetupUiConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupUi"); } = null!;

            public bool SetupLauncherLanguage { get => SetupLauncherLanguageConfig.GetValue(); set => SetupLauncherLanguageConfig.SetValue(value); }
            public ConfigItem<bool> SetupLauncherLanguageConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupLauncherLanguage"); } = null!;

            public bool SetupLauncherMisc { get => SetupLauncherMiscConfig.GetValue(); set => SetupLauncherMiscConfig.SetValue(value); }
            public ConfigItem<bool> SetupLauncherMiscConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupLauncherMisc"); } = null!;

            public bool SetupGameManage { get => SetupGameManageConfig.GetValue(); set => SetupGameManageConfig.SetValue(value); }
            public ConfigItem<bool> SetupGameManageConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupGameManage"); } = null!;

            public bool SetupJava { get => SetupJavaConfig.GetValue(); set => SetupJavaConfig.SetValue(value); }
            public ConfigItem<bool> SetupJavaConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupJava"); } = null!;

            public bool SetupLog { get => SetupLogConfig.GetValue(); set => SetupLogConfig.SetValue(value); }
            public ConfigItem<bool> SetupLogConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenSetupLog"); } = null!; // 修正名称

            // 子页面 工具

            public bool ToolsTest { get => ToolsTestConfig.GetValue(); set => ToolsTestConfig.SetValue(value); }
            public ConfigItem<bool> ToolsTestConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenToolsTest"); } = null!; // 新增

            // 子页面 实例设置

            public bool InstanceEdit { get => InstanceEditConfig.GetValue(); set => InstanceEditConfig.SetValue(value); }
            public ConfigItem<bool> InstanceEditConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionEdit"); } = null!;

            public bool InstanceExport { get => InstanceExportConfig.GetValue(); set => InstanceExportConfig.SetValue(value); }
            public ConfigItem<bool> InstanceExportConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionExport"); } = null!;

            public bool InstanceSave { get => InstanceSaveConfig.GetValue(); set => InstanceSaveConfig.SetValue(value); }
            public ConfigItem<bool> InstanceSaveConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionSave"); } = null!;

            public bool InstanceScreenshot { get => InstanceScreenshotConfig.GetValue(); set => InstanceScreenshotConfig.SetValue(value); }
            public ConfigItem<bool> InstanceScreenshotConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionScreenshot"); } = null!;

            public bool InstanceMod { get => InstanceModConfig.GetValue(); set => InstanceModConfig.SetValue(value); }
            public ConfigItem<bool> InstanceModConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionMod"); } = null!;

            public bool InstanceResourcePack { get => InstanceResourcePackConfig.GetValue(); set => InstanceResourcePackConfig.SetValue(value); }
            public ConfigItem<bool> InstanceResourcePackConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionResourcePack"); } = null!;

            public bool InstanceShader { get => InstanceShaderConfig.GetValue(); set => InstanceShaderConfig.SetValue(value); }
            public ConfigItem<bool> InstanceShaderConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionShader"); } = null!;

            public bool InstanceSchematic { get => InstanceSchematicConfig.GetValue(); set => InstanceSchematicConfig.SetValue(value); }
            public ConfigItem<bool> InstanceSchematicConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionSchematic"); } = null!;

            public bool InstanceServer { get => InstanceServerConfig.GetValue(); set => InstanceServerConfig.SetValue(value); }
            public ConfigItem<bool> InstanceServerConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenVersionServer"); } = null!;

            // 特定功能

            public bool FunctionSelect { get => FunctionSelectConfig.GetValue(); set => FunctionSelectConfig.SetValue(value); }
            public ConfigItem<bool> FunctionSelectConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenFunctionSelect"); } = null!;

            public bool FunctionModUpdate { get => FunctionModUpdateConfig.GetValue(); set => FunctionModUpdateConfig.SetValue(value); }
            public ConfigItem<bool> FunctionModUpdateConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenFunctionModUpdate"); } = null!;

            public bool FunctionHidden { get => FunctionHiddenConfig.GetValue(); set => FunctionHiddenConfig.SetValue(value); }
            public ConfigItem<bool> FunctionHiddenConfig { get => field ??= ConfigService.GetConfigItem<bool>("UiHiddenFunctionHidden"); } = null!;

            public static readonly HideConfigGroup SINGLE_INSTANCE = new();
                private HideConfigGroup()
                {
                    Scopes = [
                        PageDownloadConfig,
                        PageSetupConfig,
                        PageToolsConfig,
                        SetupLaunchConfig,
                        SetupUiConfig,
                        SetupLauncherLanguageConfig,
                        SetupLauncherMiscConfig,
                        SetupGameManageConfig,
                        SetupJavaConfig,
                        SetupLogConfig,
                        ToolsTestConfig,
                        InstanceEditConfig,
                        InstanceExportConfig,
                        InstanceSaveConfig,
                        InstanceScreenshotConfig,
                        InstanceModConfig,
                        InstanceResourcePackConfig,
                        InstanceShaderConfig,
                        InstanceSchematicConfig,
                        InstanceServerConfig,
                        FunctionSelectConfig,
                        FunctionModUpdateConfig,
                        FunctionHiddenConfig
                    ];
                }
        }

        public static readonly PreferenceConfigGroup SINGLE_INSTANCE = new();
        private PreferenceConfigGroup()
        {
            Scopes = [
                ShowStartupLogoConfig,
                LockWindowSizeConfig,
                ShowLaunchingHintConfig,
                WindowTitleTypeConfig,
                WindowTitleCustomTextConfig,
                TopBarLeftAlignConfig,
                FontConfig,
                MotdFontConfig,
                DetailedInstanceClassificationConfig,
                Localization,
                Theme,
                Background,
                Blur,
                Homepage,
                Music,
                Hide
            ];
        }
    }

    /// <summary>
    /// 启动配置。
    /// </summary>
    public static readonly LaunchConfigGroup Launch = LaunchConfigGroup.SINGLE_INSTANCE;

    public sealed class LaunchConfigGroup : ConfigGroup
    {
        /// <summary>
        /// 内存分配模式。
        /// </summary>
        public int MemoryAllocationMode { get => MemoryAllocationModeConfig.GetValue(); set => MemoryAllocationModeConfig.SetValue(value); }
        public ConfigItem<int> MemoryAllocationModeConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchRamType"); } = null!;

        /// <summary>
        /// 自定义内存分配大小。
        /// </summary>
        public int CustomMemorySize { get => CustomMemorySizeConfig.GetValue(); set => CustomMemorySizeConfig.SetValue(value); }
        public ConfigItem<int> CustomMemorySizeConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchRamCustom"); } = null!;

        /// <summary>
        /// 自定义初始堆大小（-Xms）的滑块刻度值，0 表示不主动设置。仅在手动分配模式下生效，且实际值不会超过最大堆。
        /// </summary>
        public int CustomInitialMemorySize { get => CustomInitialMemorySizeConfig.GetValue(); set => CustomInitialMemorySizeConfig.SetValue(value); }
        public ConfigItem<int> CustomInitialMemorySizeConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchRamCustomInitial"); } = null!;

        /// <summary>
        /// 是否固定堆大小：启用后额外追加 -Xms 并使其等于 -Xmx，隐式禁用内存归还以降低延迟抖动、利于 ZGC。见 #3282。
        /// </summary>
        public bool LockMemory { get => LockMemoryConfig.GetValue(); set => LockMemoryConfig.SetValue(value); }
        public ConfigItem<bool> LockMemoryConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceLockMemory"); } = null!;

        /// <summary>
        /// 优先 IP 协议栈。
        /// </summary>
        public JvmPreferredIpStack PreferredIpStack { get => PreferredIpStackConfig.GetValue(); set => PreferredIpStackConfig.SetValue(value); }
        public ConfigItem<JvmPreferredIpStack> PreferredIpStackConfig { get => field ??= ConfigService.GetConfigItem<JvmPreferredIpStack>("LaunchPreferredIpStack"); } = null!;

        /// <summary>
        /// 附加 JVM 参数。
        /// </summary>
        public string JvmArgs { get => JvmArgsConfig.GetValue(); set => JvmArgsConfig.SetValue(value); }
        public ConfigItem<string> JvmArgsConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchAdvanceJvm"); } = null!;

        /// <summary>
        /// 附加游戏参数。
        /// </summary>
        public string GameArgs { get => GameArgsConfig.GetValue(); set => GameArgsConfig.SetValue(value); }
        public ConfigItem<string> GameArgsConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchAdvanceGame"); } = null!;

        /// <summary>
        /// 预启动指令。
        /// </summary>
        public string PreLaunchCommand { get => PreLaunchCommandConfig.GetValue(); set => PreLaunchCommandConfig.SetValue(value); }
        public ConfigItem<string> PreLaunchCommandConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchAdvanceRun"); } = null!;

        /// <summary>
        /// 是否等待预启动指令完成。
        /// </summary>
        public bool PreLaunchCommandWait { get => PreLaunchCommandWaitConfig.GetValue(); set => PreLaunchCommandWaitConfig.SetValue(value); }
        public ConfigItem<bool> PreLaunchCommandWaitConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceRunWait"); } = null!;

        /// <summary>
        /// 禁用 Java Launch Wrapper。
        /// </summary>
        public bool DisableJlw { get => DisableJlwConfig.GetValue(); set => DisableJlwConfig.SetValue(value); }
        public ConfigItem<bool> DisableJlwConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceDisableJLW"); } = null!;

        /// <summary>
        /// 禁用 LegacyFix
        /// </summary>
        public bool DisableLF { get => DisableLFConfig.GetValue(); set => DisableLFConfig.SetValue(value); }
        public ConfigItem<bool> DisableLFConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceDisableLF"); } = null!;

        /// <summary>
        /// 强制使用高性能显卡。
        /// </summary>
        public bool SetGpuPreference { get => SetGpuPreferenceConfig.GetValue(); set => SetGpuPreferenceConfig.SetValue(value); }
        public ConfigItem<bool> SetGpuPreferenceConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceGraphicCard"); } = null!;

        /// <summary>
        /// 使用 java 而不是 javaw。
        /// </summary>
        public bool NoJavaw { get => NoJavawConfig.GetValue(); set => NoJavawConfig.SetValue(value); }
        public ConfigItem<bool> NoJavawConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceNoJavaw"); } = null!;

        /// <summary>
        /// 禁用 LWJGL Unsafe Agent。
        /// </summary>
        public bool DisableLwjglUnsafeAgent { get => DisableLwjglUnsafeAgentConfig.GetValue(); set => DisableLwjglUnsafeAgentConfig.SetValue(value); }
        public ConfigItem<bool> DisableLwjglUnsafeAgentConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceDisableLwjglUnsafeAgent"); } = null!;

        /// <summary>
        /// 禁用自动崩溃分析。
        /// </summary>
        public bool DisableCrashAnalysis { get => DisableCrashAnalysisConfig.GetValue(); set => DisableCrashAnalysisConfig.SetValue(value); }
        public ConfigItem<bool> DisableCrashAnalysisConfig { get => field ??= ConfigService.GetConfigItem<bool>("LaunchAdvanceDisableCrashAnalysis"); } = null!;

        /// <summary>
        /// 渲染器。
        /// </summary>
        public int Renderer { get => RendererConfig.GetValue(); set => RendererConfig.SetValue(value); }
        public ConfigItem<int> RendererConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchAdvanceRenderer"); } = null!;

        /// <summary>
        /// 游戏窗口标题。
        /// </summary>
        public string Title { get => TitleConfig.GetValue(); set => TitleConfig.SetValue(value); }
        public ConfigItem<string> TitleConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchArgumentTitle"); } = null!;

        /// <summary>
        /// 自定义左下角版本信息。
        /// </summary>
        public string TypeInfo { get => TypeInfoConfig.GetValue(); set => TypeInfoConfig.SetValue(value); }
        public ConfigItem<string> TypeInfoConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchArgumentInfo"); } = null!;

        /// <summary>
        /// 选择的默认 Java 实例。
        /// </summary>
        public string SelectedJava { get => SelectedJavaConfig.GetValue(); set => SelectedJavaConfig.SetValue(value); }
        public ConfigItem<string> SelectedJavaConfig { get => field ??= ConfigService.GetConfigItem<string>("LaunchArgumentJavaSelect"); } = null!;

        /// <summary>
        /// 版本隔离 V2。
        /// </summary>
        public int IndieSolutionV2 { get => IndieSolutionV2Config.GetValue(); set => IndieSolutionV2Config.SetValue(value); }
        public ConfigItem<int> IndieSolutionV2Config { get => field ??= ConfigService.GetConfigItem<int>("LaunchArgumentIndieV2"); } = null!;

        /// <summary>
        /// 游戏启动后启动器可见性。
        /// </summary>
        public LauncherVisibility LauncherVisibility { get => LauncherVisibilityConfig.GetValue(); set => LauncherVisibilityConfig.SetValue(value); }
        public ConfigItem<LauncherVisibility> LauncherVisibilityConfig { get => field ??= ConfigService.GetConfigItem<LauncherVisibility>("LaunchArgumentVisible"); } = null!;

        /// <summary>
        /// 游戏进程优先级。
        /// </summary>
        public GameProcessPriority ProcessPriority { get => ProcessPriorityConfig.GetValue(); set => ProcessPriorityConfig.SetValue(value); }
        public ConfigItem<GameProcessPriority> ProcessPriorityConfig { get => field ??= ConfigService.GetConfigItem<GameProcessPriority>("LaunchArgumentPriority"); } = null!;

        /// <summary>
        /// 游戏窗口宽度。
        /// </summary>
        public int GameWindowWidth { get => GameWindowWidthConfig.GetValue(); set => GameWindowWidthConfig.SetValue(value); }
        public ConfigItem<int> GameWindowWidthConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchArgumentWindowWidth"); } = null!;

        /// <summary>
        /// 游戏窗口高度。
        /// </summary>
        public int GameWindowHeight { get => GameWindowHeightConfig.GetValue(); set => GameWindowHeightConfig.SetValue(value); }
        public ConfigItem<int> GameWindowHeightConfig { get => field ??= ConfigService.GetConfigItem<int>("LaunchArgumentWindowHeight"); } = null!;

        /// <summary>
        /// 游戏窗口模式 (正常/最大化/全屏)。
        /// </summary>
        public GameWindowSizeMode GameWindowMode { get => GameWindowModeConfig.GetValue(); set => GameWindowModeConfig.SetValue(value); }
        public ConfigItem<GameWindowSizeMode> GameWindowModeConfig { get => field ??= ConfigService.GetConfigItem<GameWindowSizeMode>("LaunchArgumentWindowType"); } = null!;

        /// <summary>
        /// 正版登录方式。
        /// </summary>
        public int LoginMsAuthType { get => LoginMsAuthTypeConfig.GetValue(); set => LoginMsAuthTypeConfig.SetValue(value); }
        public ConfigItem<int> LoginMsAuthTypeConfig { get => field ??= ConfigService.GetConfigItem<int>("LoginMsAuthType"); } = null!;

        public static readonly LaunchConfigGroup SINGLE_INSTANCE = new();
        private LaunchConfigGroup()
        {
            Scopes = [
                MemoryAllocationModeConfig,
                CustomMemorySizeConfig,
                CustomInitialMemorySizeConfig,
                LockMemoryConfig,
                PreferredIpStackConfig,
                JvmArgsConfig,
                GameArgsConfig,
                PreLaunchCommandConfig,
                PreLaunchCommandWaitConfig,
                DisableJlwConfig,
                DisableLFConfig,
                SetGpuPreferenceConfig,
                NoJavawConfig,
                DisableLwjglUnsafeAgentConfig,
                DisableCrashAnalysisConfig,
                RendererConfig,
                TitleConfig,
                TypeInfoConfig,
                SelectedJavaConfig,
                IndieSolutionV2Config,
                LauncherVisibilityConfig,
                ProcessPriorityConfig,
                GameWindowWidthConfig,
                GameWindowHeightConfig,
                GameWindowModeConfig,
                LoginMsAuthTypeConfig
            ];
        }
    }

    /// <summary>
    /// 实例独立配置。<br/>
    /// 懒得写注释了，自己理解吧。
    /// </summary>
    public static readonly InstanceConfigGroup Instance = InstanceConfigGroup.SINGLE_INSTANCE;

    public sealed class InstanceConfigGroup : ConfigGroup
    {
        public ArgConfig<string> JvmArgs => ACCESSOR_JvmArgs;
        private readonly ArgConfig<string> ACCESSOR_JvmArgs;
        public ConfigItem<string> JvmArgsConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionAdvanceJvm"); } = null!;

        public ArgConfig<string> GameArgs => ACCESSOR_GameArgs;
        private readonly ArgConfig<string> ACCESSOR_GameArgs;
        public ConfigItem<string> GameArgsConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionAdvanceGame"); } = null!;

        public ArgConfig<int> Renderer => ACCESSOR_Renderer;
        private readonly ArgConfig<int> ACCESSOR_Renderer;
        public ConfigItem<int> RendererConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionAdvanceRenderer"); } = null!;

        public ArgConfig<int> AssetVerifySolutionV1 => ACCESSOR_AssetVerifySolutionV1;
        private readonly ArgConfig<int> ACCESSOR_AssetVerifySolutionV1;
        public ConfigItem<int> AssetVerifySolutionV1Config { get => field ??= ConfigService.GetConfigItem<int>("VersionAdvanceAssets"); } = null!;

        public ArgConfig<bool> DisableAssetVerifyV2 => ACCESSOR_DisableAssetVerifyV2;
        private readonly ArgConfig<bool> ACCESSOR_DisableAssetVerifyV2;
        public ConfigItem<bool> DisableAssetVerifyV2Config { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceAssetsV2"); } = null!;

        public ArgConfig<bool> IgnoreJavaCompatibility => ACCESSOR_IgnoreJavaCompatibility;
        private readonly ArgConfig<bool> ACCESSOR_IgnoreJavaCompatibility;
        public ConfigItem<bool> IgnoreJavaCompatibilityConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceJava"); } = null!;

        public ArgConfig<bool> DisableJlwObsolete => ACCESSOR_DisableJlwObsolete;
        private readonly ArgConfig<bool> ACCESSOR_DisableJlwObsolete;
        public ConfigItem<bool> DisableJlwObsoleteConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceDisableJlw"); } = null!;

        public ArgConfig<string> PreLaunchCommand => ACCESSOR_PreLaunchCommand;
        private readonly ArgConfig<string> ACCESSOR_PreLaunchCommand;
        public ConfigItem<string> PreLaunchCommandConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionAdvanceRun"); } = null!;

        public ArgConfig<string> ClasspathHead => ACCESSOR_ClasspathHead;
        private readonly ArgConfig<string> ACCESSOR_ClasspathHead;
        public ConfigItem<string> ClasspathHeadConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionAdvanceClasspathHead"); } = null!;

        public ArgConfig<bool> PreLaunchCommandWait => ACCESSOR_PreLaunchCommandWait;
        private readonly ArgConfig<bool> ACCESSOR_PreLaunchCommandWait;
        public ConfigItem<bool> PreLaunchCommandWaitConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceRunWait"); } = null!;

        public ArgConfig<bool> DisableJlw => ACCESSOR_DisableJlw;
        private readonly ArgConfig<bool> ACCESSOR_DisableJlw;
        public ConfigItem<bool> DisableJlwConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceDisableJLW"); } = null!;

        public ArgConfig<bool> DisableLwjglUnsafeAgent => ACCESSOR_DisableLwjglUnsafeAgent;
        private readonly ArgConfig<bool> ACCESSOR_DisableLwjglUnsafeAgent;
        public ConfigItem<bool> DisableLwjglUnsafeAgentConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceDisableLwjglUnsafeAgent"); } = null!;

        public ArgConfig<bool> UseProxy => ACCESSOR_UseProxy;
        private readonly ArgConfig<bool> ACCESSOR_UseProxy;
        public ConfigItem<bool> UseProxyConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceUseProxyV2"); } = null!;

        public ArgConfig<bool> DisableLF => ACCESSOR_DisableLF;
        private readonly ArgConfig<bool> ACCESSOR_DisableLF;
        public ConfigItem<bool> DisableLFConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionAdvanceDisableLF"); } = null!;

        public ArgConfig<bool> UseDebugLof4j2Config => ACCESSOR_UseDebugLof4j2Config;
        private readonly ArgConfig<bool> ACCESSOR_UseDebugLof4j2Config;
        public ConfigItem<bool> UseDebugLof4j2ConfigConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionUseDebugLog4j2Config"); } = null!;

        public ArgConfig<int> MemorySolution => ACCESSOR_MemorySolution;
        private readonly ArgConfig<int> ACCESSOR_MemorySolution;
        public ConfigItem<int> MemorySolutionConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionRamType"); } = null!;

        public ArgConfig<int> CustomMemorySize => ACCESSOR_CustomMemorySize;
        private readonly ArgConfig<int> ACCESSOR_CustomMemorySize;
        public ConfigItem<int> CustomMemorySizeConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionRamCustom"); } = null!;

        public ArgConfig<int> CustomInitialMemorySize => ACCESSOR_CustomInitialMemorySize;
        private readonly ArgConfig<int> ACCESSOR_CustomInitialMemorySize;
        public ConfigItem<int> CustomInitialMemorySizeConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionRamCustomInitial"); } = null!;

        public ArgConfig<string> Title => ACCESSOR_Title;
        private readonly ArgConfig<string> ACCESSOR_Title;
        public ConfigItem<string> TitleConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionArgumentTitle"); } = null!;

        public ArgConfig<bool> UseGlobalTitle => ACCESSOR_UseGlobalTitle;
        private readonly ArgConfig<bool> ACCESSOR_UseGlobalTitle;
        public ConfigItem<bool> UseGlobalTitleConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionArgumentTitleEmpty"); } = null!;

        public ArgConfig<string> TypeInfo => ACCESSOR_TypeInfo;
        private readonly ArgConfig<string> ACCESSOR_TypeInfo;
        public ConfigItem<string> TypeInfoConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionArgumentInfo"); } = null!;

        public ArgConfig<bool> IndieV2 => ACCESSOR_IndieV2;
        private readonly ArgConfig<bool> ACCESSOR_IndieV2;
        public ConfigItem<bool> IndieV2Config { get => field ??= ConfigService.GetConfigItem<bool>("VersionArgumentIndieV2"); } = null!;

        public ArgConfig<string> SelectedJava => ACCESSOR_SelectedJava;
        private readonly ArgConfig<string> ACCESSOR_SelectedJava;
        public ConfigItem<string> SelectedJavaConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionArgumentJavaSelect"); } = null!;

        public ArgConfig<string> ServerToEnter => ACCESSOR_ServerToEnter;
        private readonly ArgConfig<string> ACCESSOR_ServerToEnter;
        public ConfigItem<string> ServerToEnterConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionServerEnter"); } = null!;

        public static readonly InstanceConfigGroup SINGLE_INSTANCE = new();
        private InstanceConfigGroup()
        {
            Scopes = [
                JvmArgsConfig,
                GameArgsConfig,
                RendererConfig,
                AssetVerifySolutionV1Config,
                DisableAssetVerifyV2Config,
                IgnoreJavaCompatibilityConfig,
                DisableJlwObsoleteConfig,
                PreLaunchCommandConfig,
                ClasspathHeadConfig,
                PreLaunchCommandWaitConfig,
                DisableJlwConfig,
                DisableLwjglUnsafeAgentConfig,
                UseProxyConfig,
                DisableLFConfig,
                UseDebugLof4j2ConfigConfig,
                MemorySolutionConfig,
                CustomMemorySizeConfig,
                CustomInitialMemorySizeConfig,
                TitleConfig,
                UseGlobalTitleConfig,
                TypeInfoConfig,
                IndieV2Config,
                SelectedJavaConfig,
                ServerToEnterConfig
            ];
            ACCESSOR_JvmArgs = new((arg) => JvmArgsConfig.GetValue(arg), (arg, value) => JvmArgsConfig.SetValue(value, arg));
            ACCESSOR_GameArgs = new((arg) => GameArgsConfig.GetValue(arg), (arg, value) => GameArgsConfig.SetValue(value, arg));
            ACCESSOR_Renderer = new((arg) => RendererConfig.GetValue(arg), (arg, value) => RendererConfig.SetValue(value, arg));
            ACCESSOR_AssetVerifySolutionV1 = new((arg) => AssetVerifySolutionV1Config.GetValue(arg), (arg, value) => AssetVerifySolutionV1Config.SetValue(value, arg));
            ACCESSOR_DisableAssetVerifyV2 = new((arg) => DisableAssetVerifyV2Config.GetValue(arg), (arg, value) => DisableAssetVerifyV2Config.SetValue(value, arg));
            ACCESSOR_IgnoreJavaCompatibility = new((arg) => IgnoreJavaCompatibilityConfig.GetValue(arg), (arg, value) => IgnoreJavaCompatibilityConfig.SetValue(value, arg));
            ACCESSOR_DisableJlwObsolete = new((arg) => DisableJlwObsoleteConfig.GetValue(arg), (arg, value) => DisableJlwObsoleteConfig.SetValue(value, arg));
            ACCESSOR_PreLaunchCommand = new((arg) => PreLaunchCommandConfig.GetValue(arg), (arg, value) => PreLaunchCommandConfig.SetValue(value, arg));
            ACCESSOR_ClasspathHead = new((arg) => ClasspathHeadConfig.GetValue(arg), (arg, value) => ClasspathHeadConfig.SetValue(value, arg));
            ACCESSOR_PreLaunchCommandWait = new((arg) => PreLaunchCommandWaitConfig.GetValue(arg), (arg, value) => PreLaunchCommandWaitConfig.SetValue(value, arg));
            ACCESSOR_DisableJlw = new((arg) => DisableJlwConfig.GetValue(arg), (arg, value) => DisableJlwConfig.SetValue(value, arg));
            ACCESSOR_DisableLwjglUnsafeAgent = new((arg) => DisableLwjglUnsafeAgentConfig.GetValue(arg), (arg, value) => DisableLwjglUnsafeAgentConfig.SetValue(value, arg));
            ACCESSOR_UseProxy = new((arg) => UseProxyConfig.GetValue(arg), (arg, value) => UseProxyConfig.SetValue(value, arg));
            ACCESSOR_DisableLF = new((arg) => DisableLFConfig.GetValue(arg), (arg, value) => DisableLFConfig.SetValue(value, arg));
            ACCESSOR_UseDebugLof4j2Config = new((arg) => UseDebugLof4j2ConfigConfig.GetValue(arg), (arg, value) => UseDebugLof4j2ConfigConfig.SetValue(value, arg));
            ACCESSOR_MemorySolution = new((arg) => MemorySolutionConfig.GetValue(arg), (arg, value) => MemorySolutionConfig.SetValue(value, arg));
            ACCESSOR_CustomMemorySize = new((arg) => CustomMemorySizeConfig.GetValue(arg), (arg, value) => CustomMemorySizeConfig.SetValue(value, arg));
            ACCESSOR_CustomInitialMemorySize = new((arg) => CustomInitialMemorySizeConfig.GetValue(arg), (arg, value) => CustomInitialMemorySizeConfig.SetValue(value, arg));
            ACCESSOR_Title = new((arg) => TitleConfig.GetValue(arg), (arg, value) => TitleConfig.SetValue(value, arg));
            ACCESSOR_UseGlobalTitle = new((arg) => UseGlobalTitleConfig.GetValue(arg), (arg, value) => UseGlobalTitleConfig.SetValue(value, arg));
            ACCESSOR_TypeInfo = new((arg) => TypeInfoConfig.GetValue(arg), (arg, value) => TypeInfoConfig.SetValue(value, arg));
            ACCESSOR_IndieV2 = new((arg) => IndieV2Config.GetValue(arg), (arg, value) => IndieV2Config.SetValue(value, arg));
            ACCESSOR_SelectedJava = new((arg) => SelectedJavaConfig.GetValue(arg), (arg, value) => SelectedJavaConfig.SetValue(value, arg));
            ACCESSOR_ServerToEnter = new((arg) => ServerToEnterConfig.GetValue(arg), (arg, value) => ServerToEnterConfig.SetValue(value, arg));
        }
    }

    /// <summary>
    /// 实例独立配置的认证部分
    /// </summary>
    public static readonly InstanceAuthConfigGroup InstanceAuth = InstanceAuthConfigGroup.SINGLE_INSTANCE;

    public sealed class InstanceAuthConfigGroup : ConfigGroup
    {
        public ArgConfig<int> LoginRequirementSolution => ACCESSOR_LoginRequirementSolution;
        private readonly ArgConfig<int> ACCESSOR_LoginRequirementSolution;
        public ConfigItem<int> LoginRequirementSolutionConfig { get => field ??= ConfigService.GetConfigItem<int>("VersionServerLoginRequire"); } = null!;

        public ArgConfig<string> AuthRegisterAddress => ACCESSOR_AuthRegisterAddress;
        private readonly ArgConfig<string> ACCESSOR_AuthRegisterAddress;
        public ConfigItem<string> AuthRegisterAddressConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionServerAuthRegister"); } = null!;

        public ArgConfig<string> AuthServerDisplayName => ACCESSOR_AuthServerDisplayName;
        private readonly ArgConfig<string> ACCESSOR_AuthServerDisplayName;
        public ConfigItem<string> AuthServerDisplayNameConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionServerAuthName"); } = null!;

        public ArgConfig<string> AuthServerAddress => ACCESSOR_AuthServerAddress;
        private readonly ArgConfig<string> ACCESSOR_AuthServerAddress;
        public ConfigItem<string> AuthServerAddressConfig { get => field ??= ConfigService.GetConfigItem<string>("VersionServerAuthServer"); } = null!;

        public ArgConfig<bool> AuthLocked => ACCESSOR_AuthLocked;
        private readonly ArgConfig<bool> ACCESSOR_AuthLocked;
        public ConfigItem<bool> AuthLockedConfig { get => field ??= ConfigService.GetConfigItem<bool>("VersionServerLoginLock"); } = null!;

        public static readonly InstanceAuthConfigGroup SINGLE_INSTANCE = new();
        private InstanceAuthConfigGroup()
        {
            Scopes = [
                LoginRequirementSolutionConfig,
                AuthRegisterAddressConfig,
                AuthServerDisplayNameConfig,
                AuthServerAddressConfig,
                AuthLockedConfig
            ];
            ACCESSOR_LoginRequirementSolution = new((arg) => LoginRequirementSolutionConfig.GetValue(arg), (arg, value) => LoginRequirementSolutionConfig.SetValue(value, arg));
            ACCESSOR_AuthRegisterAddress = new((arg) => AuthRegisterAddressConfig.GetValue(arg), (arg, value) => AuthRegisterAddressConfig.SetValue(value, arg));
            ACCESSOR_AuthServerDisplayName = new((arg) => AuthServerDisplayNameConfig.GetValue(arg), (arg, value) => AuthServerDisplayNameConfig.SetValue(value, arg));
            ACCESSOR_AuthServerAddress = new((arg) => AuthServerAddressConfig.GetValue(arg), (arg, value) => AuthServerAddressConfig.SetValue(value, arg));
            ACCESSOR_AuthLocked = new((arg) => AuthLockedConfig.GetValue(arg), (arg, value) => AuthLockedConfig.SetValue(value, arg));
        }
    }
}
