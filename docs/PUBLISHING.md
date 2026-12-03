# 发布清单

把 `cell-prison` 推上 GitHub 需要的东西，按顺序做一遍即可。下面假设 GitHub 用户名是 **Jelx-Liu**、仓库名是 **cell-prison**，用到了就替换成你自己的。

## 0. 需要准备的材料

| 材料 | 说明 | 状态 |
| --- | --- | --- |
| `index.html` | 整个游戏，单文件 | ✅ 已就绪 |
| `README.md` | 项目门面，含截图与玩法说明 | ✅ 已就绪 |
| `LICENSE` | MIT | ✅ 已就绪 |
| `CHANGELOG.md` | 版本记录 | ✅ 已就绪 |
| `screenshots/` | 8 张 1280×720 截图 | ✅ 已就绪 |
| 社交预览图 | 1280×640，建议由 `screenshots/title.jpg` 裁切 | ⬜ 按需生成 |
| Release zip | Windows 版 exe 压缩包 | ⬜ 可选 |
| 仓库描述 + topics | 见第 4 步 | ⬜ 在网页上填 |

## 1. 本地首次提交

```bash
cd cell-prison
git init -b main
git add .
git commit -m "feat: 死狱细胞 v1.0.0 — 单文件 HTML5 动作 roguelite"
```

确认 `.gitignore` 生效：`git status` 里不应出现 `CellPrison_data/`、`game.html`、`*.exe`、`*.zip`、`cap/`。

## 2. 在 GitHub 建空仓库

- 打开 <https://github.com/new>
- Repository name：`cell-prison`
- 可见性：**Public**
- **不要**勾选 Add a README / .gitignore / license（本地已经有了，勾了会冲突）

然后推送：

```bash
git remote add origin https://github.com/Jelx-Liu/cell-prison.git
git push -u origin main
```

## 3. 开启 GitHub Pages（网页试玩）

仓库 → **Settings → Pages** → Source 选 **Deploy from a branch** → Branch 选 `main`、目录 `/ (root)` → Save。

一分钟后可访问：

```
https://jelx-liu.github.io/cell-prison/
```

因为游戏就是根目录的 `index.html`，不需要任何构建配置。

## 4. 填写仓库信息

**About（右上角齿轮）**

- Description：`单文件 HTML5 横版动作 roguelite：30 层地牢、30 个多阶段 Boss、12 种怪物、元素联动与永久成长。`
- Website：`https://jelx-liu.github.io/cell-prison/`
- Topics：

```
html5-game  canvas  javascript  roguelite  platformer  action-game
indie-game  single-file  procedural-generation  dead-cells-like  game
```

**Social preview**：Settings → General → Social preview → 上传一张 1280×640 的图。可以直接用 `screenshots/title.jpg` 居中裁切。

## 5. 打包 Release（可选，但推荐）

在任意 Windows 机器上编译启动器：

```cmd
cd tools
build-exe.cmd
```

得到 `CellPrison15.exe`，改名为 `死狱细胞.exe`，与一份 `说明.txt` 一起压缩：

```powershell
Compress-Archive -Path .\死狱细胞.exe, .\说明.txt -DestinationPath .\CellPrison-win64.zip
```

然后：仓库 → **Releases → Draft a new release**

- Tag：`v1.0.0`
- Title：`死狱细胞 v1.0.0`
- 说明：直接复制 `CHANGELOG.md` 的 v1.0.0 段落
- 附件：`CellPrison-win64.zip`
- 勾选 `Set as the latest release`

`说明.txt` 建议内容：

```text
死狱细胞 · Cell Prison v1.0.0
双击「死狱细胞.exe」开始游戏。
首次运行会在同目录生成 CellPrison_data\game.html，请勿删除。
需要 Windows 10/11 与 Microsoft Edge。
```

## 6. 可选：itch.io

如果想让更多人玩到，可以在 itch.io 建一个 HTML 项目，上传 `index.html`（或整个 zip 并设置 `index.html` 为入口），封面用 `screenshots/title.jpg`。GitHub 继续作为源码与 Release 的主站。

## 检查表

- [ ] 首页能看到标题截图与玩法 GIF/截图
- [ ] Pages 链接能直接开玩
- [ ] Release 里的 exe 能双击运行
- [ ] About 有 description、website、topics
- [ ] 社交预览图不是默认灰图
- [ ] LICENSE 与 README 里的署名一致
