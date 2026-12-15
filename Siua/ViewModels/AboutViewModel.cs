using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using Siua.Common;
using Siua.Services;

namespace Siua.ViewModels;

/// <summary>一条本地内置的版本记录，供关于页「版本历史」展示。</summary>
public sealed record VersionEntry(string Version, string Date, string Title, string Changes);

/// <summary>提供关于页面的导航、版本信息、手动检查更新及 GitHub Release 更新说明展示。</summary>
public partial class AboutViewModel : PageBase, IDisposable
{
    private const string MissingReleaseNotesText = "该版本暂未提供详细更新说明，可前往 GitHub Releases 查看。";

    private readonly UpdateCheckService? _updateCheckService;
    private bool _disposed;

    private static VersionEntry Entry(string version, string date, string title, params string[] changes) =>
        new(version, date, title, string.Join("\n", changes.Select(change => "· " + change)));

    /// <summary>本地内置的版本历史：独立改版的修复记录 + 上游里程碑。</summary>
    public IReadOnlyList<VersionEntry> History { get; } =
    [
        Entry("1.4.0.6", "2026-12-15", "自动答题默认开启",
            "新配置及缺少该字段的旧配置默认开启 AI 自动答题。",
            "用户手动关闭后仍保存并尊重关闭状态，不会在重启后擅自重新开启。"),
        Entry("1.4.0.5", "2026-12-15", "答题状态与章节流程职责拆分",
            "所有学习通测验统一经过同一处理入口；答题不可用时说明前序停用原因，未作答的测验不再进入换章流程。",
            "同章恢复次数由独立状态组件管理，成功换章后才重置。",
            "智慧树失败只停止本轮答题，不再写回用户的自动答题或随机答题设置。"),
        Entry("1.4.0.4", "2026-12-15", "待完成测验恢复与死循环修复",
            "打开待完成测验后必须实际识别到答题 iframe，未识别时明确停止，不再当作恢复成功。",
            "同一章节只允许一次测验恢复，仍被平台拦截时停止，避免反复打开测验和点击下一节。"),
        Entry("1.4.0.3", "2026-12-15", "完整后台任务中心",
            "新增「后台任务」页面，分为运行中与最近任务，集中展示课程状态。",
            "支持停止当前课程、查看日志、管理定时任务和快速新建任务。",
            "最近任务保留本次程序运行结果；界面采用 untemplated-ui 的保功能焕新流程验证。"),
        Entry("1.4.0.2", "2026-12-15", "恢复旧版视觉节奏",
            "开始页改回选择平台、课程、登录与启动的纵向工作流，空任务队列不再占位。",
            "按钮与分段控件取消胶囊造型和装饰阴影，统一使用雅黑 UI。",
            "新增 DESIGN.md，固定浅色红橙风格与后台任务展示约定。"),
        Entry("1.4.0.1", "2026-12-15", "原配色与后台任务菜单",
            "浅色主题恢复原来的红色强调色、浅红选中背景与橙色 Logo。",
            "系统托盘新增「后台任务」子菜单，显示运行中、排队中任务及状态。",
            "本地 Whisper 作为独立识别方案保留，支持环境安装与实时字幕回退。"),
        Entry("1.4.0.0", "2026-12-15", "整合上游 v1.2.2 并保留本地改版",
            "合并上游 16 个提交：UI 大修、定时任务、多线程、AI 用量监测、遮罩拦截、更新检查、页面错误诊断。",
            "音频识别新增「本地 Whisper」方案：下载音频后离线转写，速度快、无系统版本要求；未安装或失败时自动回退到实时字幕。",
            "接入上游 AI 未达线自动重做（已答对的题保留原答案）、音频任务点播放、遮罩拦截。",
            "保留本地修复：连线题、组题 15/20、UEditor 填空、PDF/zt/innerbook 任务放行、换章规则、最后一章任务点漏做修复。"),
        Entry("1.3.4.1", "2026-12-14", "最后一章任务点漏做修复",
            "进入章节后先等任务点加载稳定再解析，不再把尚未加载的测验当成无任务。",
            "结束日志写明当前章节与目录位置。"),
        Entry("1.3.4.0", "2026-12-02", "关于页字体柔化",
            "关于页正文统一使用微软雅黑 UI。",
            "Siua 标题和版本号使用 Arial Rounded MT Bold 圆体，标题降为 Medium，辅助文字改用 Light。"),
        Entry("1.3.3.9", "2026-12-02", "版本更新说明",
            "关于页新增「本版更新」和「更新历史」两个入口。",
            "历史记录覆盖 1.1.0 起的版本。",
            "移除关于页无动作的占位按钮。"),
        Entry("1.3.3.8", "2026-12-02", "任务栏图标修复",
            "补齐 16/24/32/48/64/128 多尺寸图标，修复任务栏白页。",
            "清理旧安装包，仅保留最新版。"),
        Entry("1.3.3.7", "2026-12-02", "专题翻页与停留时间",
            "支持 zt 速课/专题自动翻页，翻到 80% 后等待平台确认。",
            "页面没有明确阅读要求时不再强制停留 60 秒；教材仍按 timing 等待。"),
        Entry("1.3.3.6", "2026-12-02", "填空格式约束",
            "填空按题目要求返回标号、Y/N/NG 或短语，避免整段英文。",
            "专题先按非任务略过；该策略已被 1.3.3.7 取代。"),
        Entry("1.3.3.5", "2026-12-01", "填空格式与卸载图标",
            "填充题提示词加入格式约束。",
            "卸载入口补 UninstallDisplayIcon，应用列表不再白图标。"),
        Entry("1.3.3.4", "2026-12-01", "连线题",
            "题型 11 按两组条目和下拉行解析。",
            "调用平台 setConnLineAnswer() 写入隐藏汇总字段。"),
        Entry("1.3.3.3", "2026-12-01", "连线题首版",
            "按第一组、第二组和 lineOption 解析题型 11，调用 setConnLineAnswer()。",
            "首版写入后汇总字段仍为空，后续由 1.3.3.4 修正。"),
        Entry("1.3.3.2", "2026-12-01", "空答案重试",
            "模型返回空时用同一课程转写再请求一次。",
            "仍限制只能使用课程转写，不凭常识猜。"),
        Entry("1.3.3.1", "2026-12-01", "听力上下文",
            "同一音频跨章节复用时不再跳过转写。",
            "判断题要求先在转写中找支持/反驳原句。"),
        Entry("1.3.3.0", "2026-12-01", "同章换页",
            "接受同章 knowledge/cards?num=0 → num=1 前进。",
            "组题子题截图改为直接截子题容器。"),
        Entry("1.3.2.9", "2026-12-01", "答题策略收敛",
            "学习通/智慧树共用 AutoTest/RandomTest 开关。",
            "ChapterResult 统一章节结果，修复智慧树失败误报。"),
        Entry("1.3.2.8", "2026-12-01", "测验与组题",
            "测验 iframe 接管、题型 15/20 展开。",
            "UEditor 填空直接写编辑器并 sync()；音频进入子 iframe。"),
        Entry("1.3.2.7", "2026-12-01", "跨 iframe 找测验",
            "递归遍历同源 iframe，点击「章节测验 + 待完成」。",
            "课程树诊断写入 CourseTree-*.txt。"),
        Entry("1.3.2.6", "2026-12-01", "任务点面板",
            "从整页任务卡找「章节测验 + 待完成」入口。",
            "同章卡片切换只比较内容 iframe URL。"),
        Entry("1.3.2.5", "2026-12-01", "课程树诊断",
            "命中失败时抓取课程树结构，定位真实选择器。",
            "记录 span[id^=dct] 标签页信息。"),
        Entry("1.3.2.4", "2026-12-01", "PDF 与待完成测验",
            "无 jobid 的 PDF 附件滚动到底后放行。",
            "换节被拦时自动打开待完成测验。"),
        Entry("1.3.2.3", "2026-12-01", "PDF 任务点",
            "以平台 checkJob 状态为准，不只看 jobid。",
            "真任务点继续模拟滚动/翻页，直到平台确认。"),
        Entry("1.3.2.2", "2026-12-01", "阅读理解组题",
            "只取叶子题目，组题外壳不再当独立题。",
            "未知题型结构写入 QuestionDump-*.txt。"),
        Entry("1.3.2.1", "2026-12-01", "浏览型附件",
            "无 jobid 的浏览型内容满足停留即放行。",
            "有 jobid 的教材任务仍严格检测。"),
        Entry("1.3.2.0", "2026-11-30", "听力答题",
            "读取 <audio> 地址，本地 faster-whisper 转写。",
            "首次使用安装本地转写环境与模型。"),
        Entry("1.3.1.2", "2026-11-30", "稳定性",
            "瞬时错误重试耗尽不再伪装完成。",
            "收紧选择题答案匹配，删除模糊兜底。"),
        Entry("1.3.1.1", "2026-11-30", "换章修复",
            "删除整页直跳下一章兜底，换章必须走 checkJob()。",
            "未完成任务弹窗直接停章，不再被重试吞掉。"),
        Entry("1.3.1.0", "2026-11-30", "基础重构",
            "选择题使用网页真实选项标号和正文。",
            "章节结果改为 ChapterResult，文档/视频/测验统一流程。"),
        Entry("1.2.2", "2026-12-13", "上游：Pix2Text 安装修复",
            "修复 Pix2Text 安装问题；新增 AI 用量监测、定时任务、多线程、遮罩拦截、实时字幕听力、更新检查。"),
        Entry("1.1.6", "2026-10-11", "上游基线",
            "本地改版从此版本分出；上游后续发布 1.1.7 / 1.2.x 系列。"),
    ];

    public bool HasHistory => History.Count > 0;


    public string VersionText => _updateCheckService is not null
        ? $"v{_updateCheckService.CurrentVersion.TrimStart('v', 'V')}"
        : "v1.4.0.0";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckForUpdateCommand))]
    [NotifyPropertyChangedFor(nameof(CheckUpdateButtonText))]
    private bool _isCheckingUpdate;

    public string CheckUpdateButtonText => IsCheckingUpdate ? "检查中…" : "检查更新";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasUpdateStatusText))]
    private string _updateStatusText = string.Empty;

    public bool HasUpdateStatusText => !string.IsNullOrWhiteSpace(UpdateStatusText);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAvailableUpdate))]
    [NotifyPropertyChangedFor(nameof(LatestVersionBadgeText))]
    [NotifyPropertyChangedFor(nameof(ReleaseTitleText))]
    [NotifyPropertyChangedFor(nameof(HasReleaseTitle))]
    [NotifyPropertyChangedFor(nameof(ReleaseNotesMarkdown))]
    private AppUpdateInfo? _availableUpdate;

    public bool HasAvailableUpdate => AvailableUpdate is not null;

    public string LatestVersionBadgeText => AvailableUpdate is null
        ? string.Empty
        : $"v{AvailableUpdate.LatestVersion.TrimStart('v', 'V')}";

    public string ReleaseTitleText
    {
        get
        {
            if (AvailableUpdate is null || string.IsNullOrWhiteSpace(AvailableUpdate.ReleaseTitle))
                return string.Empty;

            string title = AvailableUpdate.ReleaseTitle.Trim();
            string bareVersion = AvailableUpdate.LatestVersion.TrimStart('v', 'V');
            if (title.Equals(bareVersion, StringComparison.OrdinalIgnoreCase) ||
                title.Equals($"v{bareVersion}", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return title;
        }
    }

    public bool HasReleaseTitle => !string.IsNullOrWhiteSpace(ReleaseTitleText);

    public string ReleaseNotesMarkdown
    {
        get
        {
            if (AvailableUpdate is null)
                return string.Empty;
            if (!string.IsNullOrWhiteSpace(AvailableUpdate.ReleaseNotesMarkdown))
                return AvailableUpdate.ReleaseNotesMarkdown;
            if (!string.IsNullOrWhiteSpace(AvailableUpdate.ReleaseSummary))
                return AvailableUpdate.ReleaseSummary;
            if (!string.IsNullOrWhiteSpace(AvailableUpdate.ReleaseTitle))
                return AvailableUpdate.ReleaseTitle.Trim();
            return MissingReleaseNotesText;
        }
    }

    /// <summary>记录启动时发现的更新是否已播放过一次正方形到展开卡片的入场动画。</summary>
    public bool HasPlayedInitialReveal { get; set; }

    public AboutViewModel(UpdateCheckService? updateCheckService = null)
        : base("关于", MaterialIconKind.Information, 3)
    {
        _updateCheckService = updateCheckService;
        if (_updateCheckService is not null)
        {
            if (_updateCheckService.LatestAvailableUpdate is { } existing)
            {
                AvailableUpdate = existing;
                UpdateStatusText = $"发现新版本 v{existing.LatestVersion.TrimStart('v', 'V')}";
            }

            _updateCheckService.LatestAvailableUpdateChanged += OnLatestAvailableUpdateChanged;
        }
    }

    private void OnLatestAvailableUpdateChanged(AppUpdateInfo? update)
    {
        if (_disposed)
            return;

        if (Application.Current is not null && !Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => ApplyLatestAvailableUpdate(update));
            return;
        }

        ApplyLatestAvailableUpdate(update);
    }

    private void ApplyLatestAvailableUpdate(AppUpdateInfo? update)
    {
        if (_disposed)
            return;

        AvailableUpdate = update;
        if (update is not null)
        {
            UpdateStatusText = $"发现新版本 v{update.LatestVersion.TrimStart('v', 'V')}";
        }
        else
        {
            HasPlayedInitialReveal = false;
        }
    }

    public void ApplyAvailableUpdateForPreview(AppUpdateInfo? update, bool skipEntranceAnimation = true)
    {
        HasPlayedInitialReveal = update is not null && skipEntranceAnimation;
        AvailableUpdate = update;
        UpdateStatusText = update is not null
            ? $"发现新版本 v{update.LatestVersion.TrimStart('v', 'V')}"
            : string.Empty;
    }

    private bool CanCheckForUpdate() => !IsCheckingUpdate;

    [RelayCommand(CanExecute = nameof(CanCheckForUpdate))]
    private async Task CheckForUpdateAsync()
    {
        if (_updateCheckService is null)
        {
            AvailableUpdate = null;
            HasPlayedInitialReveal = false;
            UpdateStatusText = "当前无法检查更新";
            return;
        }

        IsCheckingUpdate = true;
        UpdateStatusText = string.Empty;
        try
        {
            UpdateCheckResult result = await _updateCheckService.CheckForUpdateWithStatusAsync();
            switch (result.Status)
            {
                case UpdateCheckStatus.UpdateAvailable when result.UpdateInfo is not null:
                    AvailableUpdate = result.UpdateInfo;
                    UpdateStatusText = $"发现新版本 v{result.UpdateInfo.LatestVersion.TrimStart('v', 'V')}";
                    break;
                case UpdateCheckStatus.UpToDate:
                    AvailableUpdate = null;
                    HasPlayedInitialReveal = false;
                    UpdateStatusText = $"当前已是最新版本（{VersionText}）";
                    break;
                default:
                    AvailableUpdate = null;
                    HasPlayedInitialReveal = false;
                    UpdateStatusText = "暂无法连接 GitHub，请稍后重试";
                    break;
            }
        }
        finally
        {
            IsCheckingUpdate = false;
        }
    }

    [RelayCommand]
    private void OpenReleasePage()
    {
        string url = string.IsNullOrWhiteSpace(AvailableUpdate?.ReleaseUrl)
            ? UpdateCheckService.LatestReleaseFallbackUrl
            : AvailableUpdate.ReleaseUrl;
        OpenUrl(url);
    }

    [RelayCommand]
    private void OpenUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Ignore browser launch failures on About links.
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        if (_updateCheckService is not null)
            _updateCheckService.LatestAvailableUpdateChanged -= OnLatestAvailableUpdateChanged;
    }
}
