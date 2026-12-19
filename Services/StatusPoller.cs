using Avalonia.Threading;
using AStatus.Models;

namespace AStatus.Services;

/// <summary>
/// 定时读取状态文件并发布快照。
/// 接口：<see cref="Snapshot"/> 当前快照；<see cref="Changed"/> 快照变化时触发；
/// <see cref="IntervalMs"/> 调整轮询间隔。读取失败时保持上一次快照。
/// </summary>
public sealed class StatusPoller : IDisposable
{
    private readonly DispatcherTimer _timer;
    private readonly Action _tick;

    public StatusPoller(int intervalMs, Action onChanged)
    {
        ArgumentNullException.ThrowIfNull(onChanged);

        _tick = () =>
        {
            var next = StatusFile.Load();
            if (next == Snapshot) return;
            Snapshot = next;
            onChanged();
        };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(NormalizeInterval(intervalMs)) };
        _timer.Tick += (_, _) => _tick();
        Snapshot = StatusFile.Load();
    }

    /// <summary>当前快照。首次构造时同步读取一次。</summary>
    public StatusSnapshot Snapshot { get; private set; }

    public int IntervalMs
    {
        get => (int)_timer.Interval.TotalMilliseconds;
        set => _timer.Interval = TimeSpan.FromMilliseconds(NormalizeInterval(value));
    }

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();

    /// <summary>立即刷新一次（忽略间隔）。</summary>
    public void RefreshNow() => _tick();

    public void Dispose() => _timer.Stop();

    private static int NormalizeInterval(int ms) => Math.Clamp(ms, 250, 5000);
}
