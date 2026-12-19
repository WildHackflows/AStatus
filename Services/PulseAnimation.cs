namespace AStatus.Services;

/// <summary>
/// 状态点动画的相位计算。纯函数：输入 tick 序号，输出该帧的透明度与脉冲半径。
/// 周期 20 帧 @ 80ms ≈ 1.6s。
/// </summary>
public static class PulseAnimation
{
    public const int PeriodFrames = 20;

    /// <summary>呼吸透明度：0.55 ~ 1.0 正弦波动。</summary>
    public static double DotOpacity(int tick)
    {
        var phase = (tick % PeriodFrames) / (double)PeriodFrames * Math.PI * 2;
        return 0.55 + 0.45 * (0.5 + 0.5 * Math.Sin(phase));
    }

    /// <summary>脉冲环进度 0→1，驱动半径与透明度。</summary>
    public static double PulseProgress(int tick) => (tick % PeriodFrames) / (double)PeriodFrames;

    /// <summary>脉冲环直径（DIP）：从 8 扩散到 18。</summary>
    public static double PulseDiameter(int tick) => 8 + 10 * PulseProgress(tick);

    /// <summary>脉冲环透明度：随进度线性淡出。</summary>
    public static double PulseOpacity(int tick) => 0.55 * (1 - PulseProgress(tick));
}
