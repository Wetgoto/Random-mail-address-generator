# TempMail

本地离线的临时邮箱地址生成器（WinForms，.NET Framework 4.8），主窗口标题为“随机邮箱生成器”。不联网，不提供收件功能。

## 已实现的功能

- 顶部原生菜单：`文件(F)`、`帮助(H)`
  - 文件：打开、保存、保存为...、退出
  - 帮助：项目链接（暂为占位）、关于
- 生成：数量范围 1–100；`comboBox1` 既可选择也可手动输入邮箱后缀（例如 `@gmail.com` 或 `gmail.com`）；本地随机生成，不连接任何网络服务。
- 查看历史：打开 `HistoryForm`。`history` 列表支持 Ctrl / Shift 多选，`Ctrl+A` 会全选当前筛选结果中显示的条目。`filterComboBox` 固定包含“全部”，并动态列出历史记录中实际出现过的所有邮箱后缀（包括手动输入的自定义后缀）；选择后缀会筛选历史列表。`textBox1` + `搜索` 按地址文本进一步筛选。`删除选中` 和 `标记无效` 会作用于全部选中项，并同步当前列表与历史记录保存；`完成` 关闭窗口。
- 删除：从当前列表和历史记录中同时删除选中地址。
- 标记无效：给选中地址写入/取消无效标记，同时影响当前列表和历史记录。无效地址保持原地址文本，以红色字体加删除线显示。
- 清空列表：只清空 `Result` 当前列表，不影响历史记录。
- 历史窗口的“清空”：确认后清空全部历史记录，同时清空主窗口当前列表；再次点击 `标记无效` 可批量恢复有效。
- 单击快速复制：勾选 `ClickToCopy` 后，左键单击 `Result` 中的条目会复制原始地址；未勾选时不复制。

所有生成的地址都会进入历史记录。地址生成时会检查当前列表与历史记录，避免出现重复。

主窗口使用固定大小边框并禁用了最大化；`HistoryForm` 使用固定对话框边框，不能被拖成只剩标题栏。

## 数据文件

程序启动时会在可执行文件所在目录创建并加载 `data.json`（发布后就是项目根目录的 `data.json`）。如果文件已存在则恢复上次状态。

保存的内容包括：

- 生成参数：数量、邮箱服务商、单击快速复制开关
- `CurrentResults`：`Result` 列表里的当前地址
- `History`：所有历史地址，以及无效标记和生成时间

每次修改都会自动保存。文件菜单的“打开/保存/保存为...”操作的就是这个 JSON 数据文件。在 Visual Studio 中按 `F5` 调试时，exe 位于 `bin\Debug`，对应的 `data.json` 也在该目录。

## 历史窗口

- `HistoryForm`：已接好历史列表多选、邮箱后缀筛选、搜索、批量删除、批量标记无效、清空、完成。

## 设计器

- 目标框架：.NET Framework 4.8
- 类型：经典 WinForms 项目（非 SDK 风格）
- 主窗体：`MainForm.cs` / `MainForm.Designer.cs`
- 历史窗口：`HistoryForm.cs` / `HistoryForm.Designer.cs`
- 状态与保存逻辑：`ProjectState.cs`

当前的 `*.resx` 均设置了 `GenerateResource=false`。这是为了避开 VS 2026 / MSBuild 18.11 对设计器写入的类型化资源的 MSB3821 误报；目前窗体不需要编译资源。以后若要在窗体上使用图标、图片，需要重新处理这一项。

## 构建

在 `Source Code` 目录执行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

脚本会使用本机 Visual Studio 的 MSBuild 编译 Release 版本，并把 `TempMail.exe` 复制到项目根目录。
