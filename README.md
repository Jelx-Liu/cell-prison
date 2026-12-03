# 死狱细胞 · Cell Prison

> 死亡只是一次重来。逃出三十层牢笼。

**《死狱细胞》** 是一款单文件 HTML5 横版动作 roguelite。纯 Canvas 2D 程序化绘制，**没有任何外部资源、依赖或网络请求** —— 一个 `index.html` 打开即玩，也可以直接部署到 GitHub Pages。

<p align="center">
  <a href="https://jelx-liu.github.io/cell-prison/"><img src="https://img.shields.io/badge/%E2%96%B6_%E5%9C%A8%E7%BA%BF%E7%8E%A9-%E5%85%8D%E5%AE%89%E8%A3%85%EF%BC%8C%E7%82%B9%E5%8D%B3%E5%BC%80%E5%A7%8B-2fe0c0?style=for-the-badge&labelColor=0d1117" alt="在线游玩"></a>
  <a href="https://github.com/Jelx-Liu/cell-prison/releases/latest"><img src="https://img.shields.io/badge/%E2%87%93_%E4%B8%8B%E8%BD%BD-Windows_%E7%89%88-6ea8ff?style=for-the-badge&labelColor=0d1117" alt="下载 Windows 版"></a>
  <img src="https://img.shields.io/badge/HTML5-Canvas_2D-9aa7b8?style=flat-square&labelColor=0d1117" alt="HTML5 Canvas">
  <img src="https://img.shields.io/badge/dependencies-0-9aa7b8?style=flat-square&labelColor=0d1117" alt="零依赖">
  <img src="https://img.shields.io/badge/license-MIT-9aa7b8?style=flat-square&labelColor=0d1117" alt="MIT">
</p>

<p align="center">
  <img src="screenshots/title.jpg" alt="标题界面" width="860">
</p>

<p align="center">
  <img src="screenshots/gameplay7.jpg" alt="战斗" width="420">
  <img src="screenshots/boss30.jpg" alt="Boss 战" width="420">
</p>

---

## 内容一览

| 系统 | 规模 |
| --- | --- |
| 关卡 | 30 层，30 套生物群系与调色板，程序化拼接的地面 / 断崖 / 浮岛 / 塔楼 |
| Boss | 30 个独立 Boss，5 种体型 × 武器 / 头部组合，4 种「形态」（炽焰 / 霜噬 / 腐毒 / 虚空），血量低于 50% / 25% 进入二、三阶段 |
| 怪物 | 12 种敌人 AI：狱卒、冲锋者、跃袭者、爆破者、猎犬、孢囊、哨兵、喷酸者、术士、飞行体、幽魂、巫火 |
| 精英 | 9 种精英词缀：护甲、迅捷、易爆、巨化、分裂、护盾、召唤、荆棘、冰壳 |
| 武器 | 7 把武器，各有独立动作模组与技能；商店支持词缀与数值对比 |
| 成长 | 12 种变异、7 项永久强化、神龛祝福、精英核心、武器技能 |
| 地图 | 10 种机关（尖刺 / 水 / 岩浆 / 虚空 / 锯轮 / 酸池 / 喷火 / 落石 / 冰锥 / 裂隙）、9 种天气、30 组生态装饰 |
| 玩法 | 元素联动（燃烧 / 中毒 / 冻结 / 感电）、连杀评级、盾牌弹反、路线门、限时门、挑战试炼、无尽词缀 |
| 体验 | 中途存档、怪物图鉴、小地图标记、死亡回放统计、手柄支持、全键位重绑、色弱 / 低特效 / 闪烁 / 震动 / 伤害数字开关 |

<p align="center">
  <img src="screenshots/merchant.jpg" alt="流浪商人" width="420">
  <img src="screenshots/route.jpg" alt="路线选择" width="420">
  <img src="screenshots/bestiary.jpg" alt="怪物图鉴" width="420">
  <img src="screenshots/settings.jpg" alt="设置" width="420">
</p>

---

## 立即游玩

### 方式一：在线直接玩（推荐）

**https://jelx-liu.github.io/cell-prison/** —— 电脑浏览器打开就能玩，无需下载、无需安装。

> 需要键盘或手柄：目前没有触屏操作，手机 / 平板打开只能看画面，等后续版本。

### 方式二：本地打开 `index.html`

下载或克隆仓库后双击 `index.html`，或用任意静态服务器托管：

```bash
python -m http.server 8000
# 浏览器打开 http://localhost:8000
```

> 推荐使用本地服务器或 GitHub Pages：`file://` 下部分浏览器会限制 localStorage，导致存档与设置无法保存。

### 方式三：Windows 独立 exe

从 [最新 Release](https://github.com/Jelx-Liu/cell-prison/releases/latest) 下载 `CellPrison-win64.zip`（约 123 KB），解压后双击 `死狱细胞.exe`。
exe 是一个极小的 .NET 启动器：把内嵌的 `game.html` 释放到同目录 `CellPrison_data\`，再用 Edge 的 `--app` 模式打开，无需安装运行时。

---

## 操作

| 动作 | 键盘 | 手柄 |
| --- | --- | --- |
| 移动 | `A` / `D` | 左摇杆 / 十字键 |
| 奔跑 | 双击 `A` 或 `D` | 推满摇杆 |
| 跳跃 | `空格` | A |
| 跳下平台 | `S` + `空格` | 下 + A |
| 攻击 | `J` / 鼠标左键 | X |
| 冲刺 | `K` / `Shift` | B |
| 火球术 | `L` | Y |
| 治疗血瓶 | `Q` | RB |
| 副手格挡 | `H` | LB |
| 武器技能 | `R` | RT |
| 切换武器 | `Tab` | LT |
| 互动 / 献祭 | `E` | — |
| 暂停 | `Esc` / `P` | Start |
| 怪物图鉴 | `B` | — |
| 全屏 / 静音 | `F` / `M` | — |

所有键位都可以在 **暂停 → 设置 → 辅助与操作 → 键位设置** 中重绑，手柄接入后自动生效。
设置页还提供：主音量、震动强度、闪白强度、伤害数字、色弱模式、低特效模式、帧率显示。

---

## 项目结构

```
cell-prison/
├─ index.html                 # 整个游戏（HTML + CSS + JS，约 490 KB）
├─ screenshots/               # README 与商店页截图
├─ tools/
│  ├─ CellPrisonLauncher.cs   # Windows 启动器源码（内嵌 HTML → Edge app 窗口）
│  ├─ build-exe.cmd           # 一键编译 exe（使用系统自带 csc.exe）
│  └─ README.md               # 打包说明
├─ docs/
│  ├─ ARCHITECTURE.md         # 代码地图：想改内容从哪里下手
│  └─ PUBLISHING.md           # 发布到 GitHub 的完整清单
├─ CHANGELOG.md
└─ LICENSE
```

**没有构建步骤。** 改完 `index.html` 刷新浏览器即可；`.cs` 与 `.cmd` 只用于生成 Windows 启动器。

---

## 修改与扩展

游戏所有内容都写在 `index.html` 的脚本里，主要数据表（搜索这些名字即可定位）：

- `PALETTES` / `LEVEL_NAMES` / `LEVEL_LAYOUTS` / `BIOMES` —— 每层配色、名字、地形规则、生态与天气
- `BOSS_DEFS` / `BOSS_ASPECTS` —— Boss 数值、造型部件与形态
- `ENEMY_KINDS` / `makeEnemy` / `updateEnemy` —— 怪物种类、AI 与绘制
- `WEAPONS` / `UPGRADES` / `MUTATIONS` / `AFFIXES` —— 武器、永久强化、变异、词缀
- `generateLevel` —— 关卡生成（地形、机关、装饰、商人、祭坛、传送门）

更细的代码地图见 [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)。

---

## 发布

想把这个仓库发到 GitHub（含 Pages 试玩、Release 打包、社交预览图），照着 [docs/PUBLISHING.md](docs/PUBLISHING.md) 走一遍即可。

---

## 许可与声明

- 代码与美术均为程序化原创，以 [MIT License](LICENSE) 开源。
- 本作是受《Dead Cells》启发的同人风格作品，与 Motion Twin / Evil Empire 无任何关联。
- 游戏内不含任何外部素材、字体文件或联网请求。

---

## English

**Cell Prison** is a single-file HTML5 action roguelite rendered entirely with Canvas 2D — no assets, no dependencies, no network. Thirty procedurally assembled floors, thirty bosses with multiple phases and aspects, twelve enemy types, elemental combos, mutations, meta-progression, gamepad support, full key rebinding and accessibility options.

Open `index.html` and play, or deploy it to GitHub Pages as-is.
