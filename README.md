# AStatus

AStudio 工作状态条 —— 一个固定在屏幕顶端或底部状态栏的置顶悬浮条，使用 .NET 8 + Avalonia 11 构建，界面严格遵循 **Fluent 2** 设计规范。

## Fluent 2 设计要点

- **设计令牌**：文本三级色阶（TextFillPrimary / Secondary / Tertiary）、CardBackgroundFill、CardStroke、StrokeDivider，深浅色双主题
- **圆角刻度**：控件 4px、卡片 8px、状态条 8px，符合 Fluent 2 的 4px 网格
- **Type Ramp**：Caption 12 / Body 12 / BodyStrong 14，标题 28，字重 SemiBold
- **图标**：Segoe Fluent Icons 字形（设置、置顶/置底、关闭、时钟、导航）
- **层级与反馈**：1px 描边 + 环境影/关键影双层阴影，悬停/按下分层背景，选中项左侧 3px 强调色指示条
- **材质**：状态条 AcrylicBlur 半透明 + 上缘 1px 玻璃高光 + 左上角柔光源；设置窗口使用主题底色（见下方说明）
- **动效**：页面切换淡入、卡片悬停投影、状态条悬停增亮、working 状态扩散脉冲光环
- **设置窗口**：自定义标题栏（可拖动、双击最大化）、左侧品牌卡片、Fluent 2 标题栏关闭按钮

> 说明：设置窗口在离屏截图（`--snapshot`）时若启用 Mica / Acrylic 透明级别会出现文字重影，因此默认使用主题纯色背景；状态条因内容简单不受影响，保留 Acrylic 材质。

## 效果

- Fluent 2 风格 Acrylic 毛玻璃卡片：半透明深色底、1px 描边、弥散阴影、8px 圆角
- 三层文字层级：白色粗体标题、浅灰状态说明、等宽字体时间胶囊
- 状态点带同色光晕，`working` 状态下正弦呼吸闪烁
- 始终置顶（`Topmost`），不占用任务栏、无窗口边框
- 自动停靠屏幕顶端或底部状态栏，水平居中；也可拖到任意位置自由摆放，坐标会被记住
- 拖动松手时，靠近屏幕上下边缘会自动吸附；放在中间则保持自由位置
- 右侧按钮可在「置顶 → 置底 → 自由位置」之间循环切换
- 鼠标移到状态条上时自动透明并让鼠标穿透，底下的窗口可直接点击
- 操作按钮（设置、置顶/置底切换、关闭）仅在鼠标悬停时出现，平时保持极简

### 实际运行效果

状态条置顶在 AStudio 窗口上方，显示当前任务标题与工作时长：

![状态条运行效果 - 上传仓库任务](docs/screenshots/status-working-upload.png)

![状态条运行效果 - Fluent 2 美化任务](docs/screenshots/status-working-fluent2.png)

![状态条运行效果 - 工作区调优任务](docs/screenshots/status-working-workspace.png)

![状态条运行效果 - 安装技能任务](docs/screenshots/status-working-skills.png)

## 设置页面

鼠标移到状态条上，点击右侧的 ⚙ 图标即可打开设置窗口。

| 分类 | 设置项 |
| --- | --- |
| 外观 | 主题（深色 / 浅色 / 跟随系统）、背景不透明度、圆角半径 |
| 位置 | 停靠位置（顶端 / 底部 / 自由位置）、状态条宽度、离屏幕边缘距离 |
| 行为 | 鼠标悬停自动透明、状态点呼吸动画、显示时间、开机自启动 |
| 状态 | 状态轮询间隔（250ms ~ 5000ms） |
| 关于 | 版本信息、打开配置目录、重置所有设置 |

设置保存在 `%USERPROFILE%\.astatus\settings.json`，修改后立即生效。

## 运行

```powershell
cd outputs/astatus-fluent2-7c1e4b0d9a52
dotnet run -c Release
```

需要 .NET 8 SDK。首次运行会自动还原 NuGet 依赖。

调试时可直接打开设置窗口：

```powershell
dotnet run -c Release -- --settings
```

生成界面预览截图（写入 `bin\Release\net8.0-windows\`）：

```powershell
dotnet run -c Release -- --snapshot
dotnet run -c Release -- --settings --snapshot
```

## 更新状态

状态条按设定间隔轮询 `%USERPROFILE%\.astatus\status.json`，格式如下：

```json
{ "status": "working", "message": "正在编译项目", "updatedAt": "14:30:05" }
```

`status` 取值：`idle` / `working` / `waiting` / `error`。

推荐使用附带脚本：

```powershell
.\set-status.ps1 -Status working -Message "正在编译项目"
.\set-status.ps1 -Status waiting -Message "等待用户确认方案"
.\set-status.ps1 -Status idle
```

CMD 环境：

```bat
set-status.cmd working "正在编译项目"
```

## 与 AStudio 集成

在 AStudio 集成或钩子中调用 `set-status.ps1`，即可让状态条实时反映 AStudio 的工作状态。

## 项目结构

```
AStatus.csproj              项目文件（net8.0-windows, Avalonia 11.1）
Program.cs                  应用入口
App.axaml / .cs             应用定义、Fluent 2 设计令牌与主题切换
MainWindow.axaml / .cs      状态条窗口（薄协调层：把各模块输出应用到控件）
SettingsWindow.axaml / .cs  设置窗口（外观/位置/行为/状态/关于）
Models/Enums.cs             DockMode / StatusKind / ThemeMode 枚举与配置字符串映射
Models/AppSettings.cs       设置数据模型（含 Normalize 合法性收敛）
Models/StatusInfo.cs        状态快照（StatusSnapshot，自带颜色与标签）
Services/Placement.cs       停靠几何：位置计算、吸附判定、边界收敛（纯函数）
Services/StatusFile.cs      状态文件读写
Services/StatusPoller.cs    定时轮询与快照发布
Services/HoverPassThrough.cs 悬停透明度检测（Win32 光标位置）
Services/PulseAnimation.cs  状态点呼吸/脉冲相位计算（纯函数）
Services/SettingsService.cs 配置读写入口（Update 原子修改 + 通知）
Services/AutoStartService.cs 开机自启动
ViewModels/                 MVVM 视图模型与命令
set-status.ps1/.cmd         状态更新脚本
app.manifest                DPI 感知清单
```

### 架构说明

后端按“深模块”原则划分，每个模块只有一个小接口：

| 模块 | 接口 | 职责 |
| --- | --- | --- |
| `Placement` | `Resolve` / `SnapDecision` / `ClampToWorkArea` | 所有停靠几何计算，纯函数，无 UI 依赖 |
| `StatusPoller` | `Snapshot` / `Changed` / `IntervalMs` | 定时读取状态文件并发布快照 |
| `HoverPassThrough` | `Update(enabled, opacity)` | 判断光标是否在窗口内，返回应有透明度 |
| `SettingsService` | `Update(mutate)` / `Changed` / `Reset` | 原子修改配置、持久化、通知订阅者 |
| `StatusFile` | `Load()` / `Save()` | 状态文件 I/O 与 DTO 映射 |

`MainWindow` 不再包含任何几何计算或文件 I/O，只负责把上述模块的输出应用到控件。
配置修改必须经过 `SettingsService.Update`，保证“改了就存、存了就通知”。

> 设计取舍：早期版本的“悬停时鼠标完全穿透”与“可拖动”互斥——窗口一旦穿透就收不到鼠标按下。
> 现改为只降低视觉透明度、不穿透，两个行为得以共存。
