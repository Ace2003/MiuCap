# Miu Cap

[English](README.md) | **简体中文**

**记录每一个小胜利。**

Miu Cap 是一款围绕米乌角色制作的轻量级 Windows 桌面截图与录制工具。当前版本支持真实截图、区域录制、上下文批注、截图/录制水印以及米乌交互动画。

## 当前功能

开发版输出位于 `dist/MiaoCap`：

- 直接使用用户提供的 `Miu1.png`：透明背景、冰蓝色虫身、黑色设备框、原始 UI 配色与细节，截屏和录制按钮嵌入画面，环形配饰用于打开设置
- 应用图标和托盘图标由 `icon.png` 生成
- 米乌本体可直接拖动
- 截屏悬停动画参考 `MiuAct1.gif`：冰蓝弧光扫过并闪光
- 录制悬停动画参考 `MiuAct2.gif`：冷雾向左飘动，最后红色录制按钮脉冲亮起
- 内置截屏、录制、停止和错误提示音，可在设置中试听
- 支持全局快捷键和系统托盘恢复
- 真实矩形区域截图，支持 PNG 保存、剪贴板复制和右上角米乌水印
- 截屏后直接显示约占屏幕 75% 的无边框快照；默认是移动模式，点击工具后才开始批注
- 快照下方为半透明浅蓝白组件栏：移动、箭头、画笔、方框、文字、遮盖、撤销、复制、另存为
- 画图风格文本框：细红色边框、四角控制点、稳定拖动、回车固定、空文本回车或右键取消
- 无边框浅蓝色关闭 X，仅悬停时变红
- 录制快速启动：编码器异步初始化，与 360ms 反馈动画并行，并使用软件 H.264 路径避免硬件探测延迟
- 录制控制条仅保留红色状态点、批注、取消和结束
- 实时录制批注栏位于屏幕顶部中央，可沿顶部左右拖动，失去焦点立即收起，鼠标再次碰到原位置时弹出
- 录制控制窗紧凑、可拖动、半透明
- 支持箭头、方框、文字、画笔、不透明遮盖、撤销、清除和完成
- 控制窗位于录制区域之外，不会进入视频画面
- 紧凑的冰蓝深色设置界面，支持保存目录、快捷键、动画、音效、开机启动、置顶、组件大小、语言、水印和退出
- 支持简体中文和英文，默认简体中文

尚未完成：音频录制、社交美化、性能指标测量，以及迁移到 Windows Graphics Capture。

## 安装

请前往 [GitHub Releases](https://github.com/Ace2003/MiuCap/releases) 下载最新 Windows 安装包。

**支持环境**

- Windows 10 或 Windows 11
- 64 位 x64
- 无需单独安装 .NET、插件或服务
- 自包含运行环境，可离线使用

**安装步骤**

1. 下载 `MiuCap-0.2.0-win-x64-setup.exe`。
2. 运行安装程序并选择安装目录。
3. 根据需要创建桌面快捷方式。
4. 从开始菜单、桌面快捷方式或安装完成页面启动 Miu Cap。

也可以下载便携 ZIP，解压到任意目录后直接运行 `MiuCap.exe`。

## 构建

```powershell
.\scripts\build.ps1
```

脚本使用 `.tools/dotnet` 下的便携 .NET 10 SDK，构建到独立输出目录，运行 Core、WPF UI 和编码回归测试，并将开发版文件复制到 `dist/MiaoCap`。

构建自包含 Windows 安装包和便携 ZIP：

```powershell
.\scripts\package-release.ps1 -Version 0.2.0
```

需要安装 Inno Setup 6，发布文件输出到 `artifacts/installer`。

## 运行

```powershell
.\scripts\run.ps1
```

也可以直接双击：

```text
dist\MiaoCap\Run-MiuCap.cmd
```

可执行文件：

```text
dist\MiaoCap\MiuCap.exe
```

开发版输出依赖 `.tools/dotnet` 中的便携运行环境。通过 `scripts/package-release.ps1` 生成的 Windows 安装包和便携 ZIP 是自包含版本，用户无需安装 .NET。

## 快捷键

- `Ctrl + Shift + 1` — 截屏
- `Ctrl + Shift + 2` — 录制 / 停止录制
- `Ctrl + Shift + 3` — 截图批注 / 切换实时批注
- `Ctrl + Shift + M` — 隐藏 / 显示米乌
- `Esc` — 取消选择、关闭预览或完成批注

截图默认保存到 `Pictures\Miu Cap`，格式为 PNG；录制文件为 MP4。

## 验证

- Release 构建：0 警告、0 错误
- Core smoke：39/39 通过
- WPF UI smoke：126/126 通过
- 编码方向、异步启动和取消测试：4/4 通过
- 已验证真实桌面截图、剪贴板、PNG 导出、录制和批注
- 米乌嵌入按钮、直接拖动和环形配饰设置入口已验证
- 截屏和录制悬停动画已生成运行证据并检查
- 设置提示音和截图/录制水印开关已验证
- 截图快照和录制控制条均提供可用的批注工具栏
- 已在实时 WPF 宿主中验证移动/批注模式、工具启用、画图风格文字、回车固定、撤销和关闭按钮悬停效果
- 已在实时 WPF 宿主中验证录制批注栏顶部居中、自动收放、半透明和取消功能；取消录制会删除未完成文件
- 已验证截图和录制共用的文本框可拖到画布左上角和右下角，提交后文字位置保持对齐
- 最终自包含安装包已静默安装，并在移除 `DOTNET_ROOT` 后成功启动
- 详细证据位于 `docs/evidence`，开发记录位于 `docs/PROGRESS.md`

## 项目结构

- `src/MiaoCap.Core` — 状态机、设置、快捷键、几何和批注文档
- `src/MiaoCap` — WPF 界面、米乌素材与动画、Windows 互操作、截图、录制和批注
- `src/MiaoCap/Assets/Miao` — 米乌插画、水印、控件和图标资源
- `tests/MiaoCap.Smoke` — 无依赖 Core smoke 测试
- `tests/MiaoCap.UiSmoke` — WPF 控件、批注按钮、水印、语言和另存为测试
- `tests/MiaoCap.EncodingSmoke` — 录制方向、异步启动和取消测试
- `installer` — Inno Setup 安装包定义
- `dist/MiaoCap` — 当前开发版文件
- `docs` — 进度、设计系统、公开构建日志、证据、发布说明和计划

## 技术说明

Phase 3 使用 GDI `BitBlt` 截图，并通过 Vortice.MediaFoundation 的 Media Foundation Sink Writer 编码；没有声称使用 Windows Graphics Capture。录制控制窗和批注栏位于所选区域之外，因此不会出现在编码视频中。

## 许可证

MIT，详见 `LICENSE`。米乌插画和 GIF 为用户提供、经所有者授权随项目公开；发布衍生作品前请确认再分发权限。

## Buy Miu a ICE or Chat ≧▽≦

请米乌吃根冰，或者和米乌聊聊天。扫描下方二维码，感谢你对项目的支持！

<p align="center">
  <img src="money.png" width="260" alt="微信收款码">
  &nbsp;&nbsp;
  <img src="wechat.png" width="260" alt="微信二维码">
</p>
