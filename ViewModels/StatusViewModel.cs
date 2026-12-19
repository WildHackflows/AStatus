using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AStatus.Models;

namespace AStatus.ViewModels;

/// <summary>
/// 状态条的视图模型。只负责展示状态与转发三个用户意图（切换停靠、关闭、打开设置），
/// 不直接读写配置，所有外部行为通过构造函数注入的委托完成。
/// </summary>
public sealed class StatusViewModel : INotifyPropertyChanged
{
    private StatusSnapshot _snapshot = new(StatusKind.Idle, "AStudio 空闲", string.Empty);
    private string _dockText = string.Empty;
    private bool _showTime;

    public StatusViewModel(Action onToggleDock, Action onClose, Action onOpenSettings, bool showTime)
    {
        ToggleDockCommand = new RelayCommand(_ => onToggleDock());
        CloseCommand = new RelayCommand(_ => onClose());
        OpenSettingsCommand = new RelayCommand(_ => onOpenSettings());
        _showTime = showTime;
    }

    public ICommand ToggleDockCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand OpenSettingsCommand { get; }

    /// <summary>当前展示的状态快照。</summary>
    public StatusSnapshot Snapshot
    {
        get => _snapshot;
        set
        {
            if (_snapshot == value) return;
            _snapshot = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Message));
            OnPropertyChanged(nameof(StatusColor));
        }
    }

    public string Message => _snapshot.Message;

    public string DockText
    {
        get => _dockText;
        set => SetField(ref _dockText, value);
    }

    public bool ShowTime
    {
        get => _showTime;
        set => SetField(ref _showTime, value);
    }

    /// <summary>当前状态应显示的时间文本；快照未带时间时为空。</summary>
    public string UpdatedAt => string.IsNullOrEmpty(_snapshot.UpdatedAt)
        ? string.Empty
        : _snapshot.UpdatedAt;

    public Avalonia.Media.Color StatusColor => _snapshot.Color;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        OnPropertyChanged(propertyName);
    }
}

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;

    public RelayCommand(Action<object?> execute) => _execute = execute;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) => _execute(parameter);
}
