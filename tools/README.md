# 打包 Windows 启动器

`死狱细胞.exe` 不是游戏本体，而是一个 40 行左右的 .NET 启动器：

1. 读取嵌入在自身内部的 `game.html`；
2. 释放到 exe 同目录的 `CellPrison_data\game.html`（失败时回退到 `%LOCALAPPDATA%\CellPrison15\`）；
3. 用 Edge 的 `--app` 模式打开，得到一个无地址栏的独立窗口。

## 编译

需要 Windows 自带的 .NET Framework 4 编译器（`csc.exe`），无需安装 SDK：

```cmd
cd tools
build-exe.cmd
```

脚本会先把 `../index.html` 复制成 `game.html`，再编译出 `CellPrison15.exe`。

手动编译等价于：

```cmd
copy /y ..\index.html game.html
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe ^
  /out:CellPrison15.exe /resource:game.html,game.html CellPrisonLauncher.cs
```

## 使用

```cmd
CellPrison15.exe                 :: 释放并启动游戏
CellPrison15.exe --extract-only  :: 只释放 game.html，不启动（用于校验）
```

发布时把 exe 改名为 `死狱细胞.exe` 即可。首次运行后 `CellPrison_data\game.html` 就是真正的游戏文件，可以用新版本直接替换。

> 注意：exe 内的 HTML 是编译时嵌入的，改了 `index.html` 必须重新编译，否则 exe 仍跑旧版本。
