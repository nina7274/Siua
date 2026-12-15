using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using Siua.Common;

namespace Siua.ViewModels;

public sealed class VersionEntry
{
    public string Version { get; }
    public string Date { get; }
    public string Title { get; }
    public string Changes { get; }

    public VersionEntry(string version, string date, string title, params string[] changes)
    {
        Version = version;
        Date = date;
        Title = title;
        Changes = string.Join("\n", changes.Select(change => "· " + change));
    }
}

/// <summary>提供关于页面的导航信息和版本更新内容。</summary>
public partial class AboutViewModel : PageBase
{
    public IReadOnlyList<VersionEntry> History { get; } =
    [
        new("1.3.4.1", "2026-12-14", "最后一章任务点漏做修复",
            "进入章节后先等任务点加载稳定再解析，不再把尚未加载的测验当成无任务。",
            "结束日志写明当前章节与目录位置。"),
        new("1.3.4.0", "2026-12-02", "关于页字体柔化",
            "关于页正文统一使用微软雅黑 UI。",
            "Siua 标题和版本号使用 Arial Rounded MT Bold 圆体，标题降为 Medium，辅助文字改用 Light。"),
        new("1.3.3.9", "2026-12-02", "版本更新说明",
            "关于页新增「本版更新」和「更新历史」两个入口。",
            "历史记录覆盖 1.1.0 起的版本。",
            "移除关于页无动作的占位按钮。"),
        new("1.3.3.8", "2026-12-02", "任务栏图标修复",
            "补齐 16/24/32/48/64/128 多尺寸图标，修复任务栏白页。",
            "清理旧安装包，仅保留最新版。"),
        new("1.3.3.7", "2026-12-02", "专题翻页与停留时间",
            "支持 zt 速课/专题自动翻页，翻到 80% 后等待平台确认。",
            "页面没有明确阅读要求时不再强制停留 60 秒；教材仍按 timing 等待。"),
        new("1.3.3.6", "2026-12-02", "填空格式约束",
            "填空按题目要求返回标号、Y/N/NG 或短语，避免整段英文。",
            "专题先按非任务略过；该策略已被 1.3.3.7 取代。"),
        new("1.3.3.5", "2026-12-01", "填空格式与卸载图标",
            "填充题提示词加入格式约束。",
            "卸载入口补 UninstallDisplayIcon，应用列表不再白图标。"),
        new("1.3.3.4", "2026-12-01", "连线题",
            "题型 11 按两组条目和下拉行解析。",
            "调用平台 setConnLineAnswer() 写入隐藏汇总字段。"),
        new("1.3.3.3", "2026-12-01", "连线题首版",
            "按第一组、第二组和 lineOption 解析题型 11，调用 setConnLineAnswer()。",
            "首版写入后汇总字段仍为空，后续由 1.3.3.4 修正。"),
        new("1.3.3.2", "2026-12-01", "空答案重试",
            "模型返回空时用同一课程转写再请求一次。",
            "仍限制只能使用课程转写，不凭常识猜。"),
        new("1.3.3.1", "2026-12-01", "听力上下文",
            "同一音频跨章节复用时不再跳过转写。",
            "判断题要求先在转写中找支持/反驳原句。"),
        new("1.3.3.0", "2026-12-01", "同章换页",
            "接受同章 knowledge/cards?num=0 → num=1 前进。",
            "组题子题截图改为直接截子题容器。"),
        new("1.3.2.9", "2026-12-01", "答题策略收敛",
            "学习通/智慧树共用 AutoTest/RandomTest 开关。",
            "ChapterResult 统一章节结果，修复智慧树失败误报。"),
        new("1.3.2.8", "2026-12-01", "测验与组题",
            "测验 iframe 接管、题型 15/20 展开。",
            "UEditor 填空直接写编辑器并 sync()；音频进入子 iframe。"),
        new("1.3.2.7", "2026-12-01", "跨 iframe 找测验",
            "递归遍历同源 iframe，点击「章节测验 + 待完成」。",
            "课程树诊断写入 CourseTree-*.txt。"),
        new("1.3.2.6", "2026-12-01", "任务点面板",
            "从整页任务卡找「章节测验 + 待完成」入口。",
            "同章卡片切换只比较内容 iframe URL。"),
        new("1.3.2.5", "2026-12-01", "课程树诊断",
            "命中失败时抓取课程树结构，定位真实选择器。",
            "记录 span[id^=dct] 标签页信息。"),
        new("1.3.2.4", "2026-12-01", "PDF 与待完成测验",
            "无 jobid 的 PDF 附件滚动到底后放行。",
            "换节被拦时自动打开待完成测验。"),
        new("1.3.2.3", "2026-12-01", "PDF 任务点",
            "以平台 checkJob 状态为准，不只看 jobid。",
            "真任务点继续模拟滚动/翻页，直到平台确认。"),
        new("1.3.2.2", "2026-12-01", "阅读理解组题",
            "只取叶子题目，组题外壳不再当独立题。",
            "未知题型结构写入 QuestionDump-*.txt。"),
        new("1.3.2.1", "2026-12-01", "浏览型附件",
            "无 jobid 的浏览型内容满足停留即放行。",
            "有 jobid 的教材任务仍严格检测。"),
        new("1.3.2.0", "2026-11-30", "听力答题",
            "读取 <audio> 地址，本地 faster-whisper 转写。",
            "首次使用安装本地转写环境与模型。"),
        new("1.3.1.2", "2026-11-30", "稳定性",
            "瞬时错误重试耗尽不再伪装完成。",
            "收紧选择题答案匹配，删除模糊兜底。"),
        new("1.3.1.1", "2026-11-30", "换章修复",
            "删除整页直跳下一章兜底，换章必须走 checkJob()。",
            "未完成任务弹窗直接停章，不再被重试吞掉。"),
        new("1.3.1.0", "2026-11-30", "基础重构",
            "选择题使用网页真实选项标号和正文。",
            "章节结果改为 ChapterResult，文档/视频/测验统一流程。"),
        new("1.3.0.4", "2026-11-30", "任务点弹窗与换章",
            "修复「当前章节还有任务点未完成」弹窗识别（maskFadeOut / popDiv）。",
            "自动点击弹窗里的「下一节」，不再卡住等待。"),
        new("1.3.0.3", "2026-11-30", "教材停留与 60 秒",
            "无 jobid 教材页不再误报「未浏览」。",
            "默认停留 60 秒，页面要求更长时按更长执行；59 秒留页、60 秒进入；平台未确认完成就停止。"),
        new("1.3.0.2", "2026-11-30", "任务点状态误判",
            "修复空白 ans-job-icon 被误判为永久未完成。",
            "诊断补外层视口、子 iframe 和按钮结构。"),
        new("1.3.0.1", "2026-11-30", "状态来源与诊断",
            "只修状态来源和诊断，不新增功能。",
            "真实未完成时日志带结构化证据，不再只有一句超时。"),
        new("1.3.0.0", "2026-11-30", "章节结果收敛",
            "章节结果明确分为继续、结束、失败；未知任务/解析失败/阅读未完成阻止跳章。",
            "阅读规则优先，OCR 只在说明区域；长文档滚动与分钟级停留不再共用固定 60 秒超时。"),
        new("1.2.3.0", "2026-11-30", "阅读要求与停留",
            "阅读任务失败立即停章；直接读页面说明，无文字时用 Pix2Text 识别。",
            "支持「停留超过 60 秒」「不少于 2 分钟」；实测满 60 秒，停留期间轮询完成状态。"),
        new("1.2.2.0", "2026-11-30", "innerbook 教材",
            "递归查找多层 iframe 中的教材正文，按阅读任务处理。",
            "找不到正文或未完成阅读时明确报错，不再略过或跳章。"),
        new("1.2.1.0", "2026-11-30", "文本滚动与防死循环",
            "未知模块先探测可读长文本，再决定是否略过。",
            "正文改为逐屏滚动，支持内部滚动容器和随滚动加载内容。"),
        new("1.2.0.1", "2026-11-30", "章节身份校验",
            "必须确认章节 ID 变化才算换章；iframe 自己刷新不再当成换章。",
            "同一章节只处理一次，并加连续重复上限，避免无限循环。"),
        new("1.2.0.0", "2026-11-30", "独立分支与选项校验",
            "独立分支 codex/nina-independent；向 AI 提供网页真实选项标号和正文。",
            "越界答案、单选多答在点击前拒绝；答案匹配回归通过。"),
        new("1.1.8.1", "2026-10-19", "本地维护版",
            "判断题回退解析、简答题（题型 4）与 frameText 递归。",
            "设置保存重试、Pix2Text 健康检查；安装包签名与旧包清理。"),
        new("1.1.7", "2026-11-13", "多线程与 WebUI",
            "添加多线程刷课，修复智慧树刷课问题。",
            "修复 Pix2Text 安装缺失，界面改为 WebUI 风格。"),
        new("1.1.6_fix", "2026-10-25", "稳定性修复",
            "修复若干已知问题，补充系统兼容说明。"),
        new("1.1.6", "2026-10-11", "智慧树军事理论",
            "智慧树适配军事理论课程（视频 + 答题），处理答题弹窗。",
            "修复 Pix2Text 安装、学习通随机答题。"),
        new("1.1.5", "2026-09-29", "自动登录与稳定性",
            "学习通支持自动登录（验证码需手动完成）。",
            "修复刷课 frame was detached；优化 Pix2Text 独立 Python/uv 安装。"),
        new("1.1.4", "2026-09-27", "视频与日志",
            "学习通视频改为 JS 播放，绕过答题遮罩。",
            "课程末尾自动关闭浏览器；新增 Log.txt；逐题截图防超时。"),
        new("1.1.3", "2026-09-26", "其他题与 AI 配置",
            "适配学习通「其他题」；删除 AI 识图，保留 OCR。",
            "AI 配置页增加连通检测。"),
        new("1.1.2", "2026-09-20", "随机答题与填空",
            "新增随机答题；AI 答题适配填空。",
            "设置页增加区域截图选项；Pix2Text 安装检测。"),
        new("1.1.0", "2026-07-21", "重构与智慧树",
            "重构底层刷课逻辑，适配智慧树。",
            "支持平台选择；OCR 换为 Pix2Text，支持数学公式。")
    ];

    public VersionEntry CurrentRelease => History[0];

    [ObservableProperty] private bool _isReleaseNotesOpen;
    [ObservableProperty] private bool _isHistoryOpen;

    [RelayCommand]
    private void OpenReleaseNotes()
    {
        IsHistoryOpen = false;
        IsReleaseNotesOpen = true;
    }

    [RelayCommand]
    private void OpenHistory()
    {
        IsReleaseNotesOpen = false;
        IsHistoryOpen = true;
    }

    [RelayCommand]
    private void ClosePanels()
    {
        IsReleaseNotesOpen = false;
        IsHistoryOpen = false;
    }

    public AboutViewModel() : base("关于", MaterialIconKind.Information, 3)
    {
    }
}
