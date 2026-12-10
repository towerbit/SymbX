# SymbX

这是一个在 Window 环境下创建符号连接的小工具，可以方便地使用鼠标拖拽或者复制粘贴的方式，快速地在任何想要的位置创建软连接。为了避免误操作，可删除的对象仅限符号连接。

这个工具编写的初衷，是为了方便我为收藏的众多电影文件，存储到多个分类检索目录下，避免重复占用磁盘空间。因为我觉得使用文件目录，而不是媒体管理系统，更方便也更简单。尤其是符号连接的多媒体文件在 FTP 中可以直接播放，一切都太方便了。


This is a small utility designed for creating symbolic links on Windows. It enables users to easily create symbolic links wherever they want by using drag-and-drop or copy-paste actions . To avoid accidental deletions, only symbolic links can be removed in it.

The tool was initially created to help me manage my large collection of movie files by organizing them into multiple categorized directories without duplicating disk space. I prefer using file directories over media management systems because it feels more convenient and simpler to me. Especially since symbolic link multimedia files can be played directly over FTP, everything is incredibly convenient.

## SymbM (跨平台桌面版)

SymbM 是使用 [Mufiy](https://www.mufiy.com/) 框架将 SymbX 移植到桌面的版本，目标框架为 `net10.0`，支持 Windows、Linux 与 macOS。它保留了双栏浏览、拖拽/复制粘贴创建软连接、仅删除软连接等核心体验，但做了关键简化：

- 不再启动提权的 `SymbX.Core.exe`，不再使用命名管道与 JSON 跨进程通信。
- 软连接直接在 SymbM 进程内通过 `Process` 创建，并按运行平台动态切换命令：
  - Linux / macOS：`ln -s -n <目标> <链接>`
  - Windows：`cmd.exe /c mklink [/D] <链接> <目标>`（目录链接加 `/D`）
- Windows 特有的 P/Invoke（`kernel32` / `shell32`）改为跨平台的 `FileSystemInfo.LinkTarget`；打开文件或目录分别使用 `xdg-open` / `open` / `explorer.exe`。
- 菜单栏默认显示，按 `Alt` 或源栏的 `≡` 按钮切换显示/隐藏（状态会保存）。菜单包含 File（Show Log / Show Target / Exit）与 Help（About）；`Show Log` 显示操作日志面板，`Show Target` 显示/隐藏“链接目标”列。

注意：Windows 创建符号链接需要管理员权限，或启用「开发者模式」后以普通用户运行。`mklink` 是 `cmd.exe` 内置命令，不能直接作为可执行文件启动；Linux/macOS 无此限制。

构建与运行：

```bash
dotnet build SymbM/SymbM.csproj -c Release -f net10.0
dotnet run --project SymbM/SymbM.csproj -f net10.0

# 按目标平台发布
dotnet publish SymbM/SymbM.csproj -c Release -f net10.0 -r linux-x64 --self-contained false
dotnet publish SymbM/SymbM.csproj -c Release -f net10.0 -r osx-arm64 --self-contained false
dotnet publish SymbM/SymbM.csproj -c Release -f net10.0 -r win-x64 --self-contained false
```

工程同时包含 `net10.0-windows` 目标，仅用于在 Visual Studio 中用 WinForms 设计器打开 `MainForm`；界面控件定义在 `MainForm.Designer.cs` 中，可直接可视化调整。运行与跨平台发布请始终指定 `-f net10.0`。

`SymbM/nuget.config` 已包含 Mufiy 包源；Linux 运行需要 glibc 2.28+。
