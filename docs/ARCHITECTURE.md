# 代码地图

整个游戏在 `index.html` 的一个 `<script>` 里。搜索函数名或常量名即可定位。行号会随修改漂移，以名字为准。

## 数据表

| 名称 | 作用 |
| --- | --- |
| `PALETTES` | 30 套配色：天空、砖、石、高光、强调色、火把、雾 |
| `LEVEL_NAMES` | 30 层关卡名 |
| `LEVEL_LAYOUTS` | 每层地形规则：`floor`（continuous / gaps / islands）、平台模式、密度、危险类型、冰面 |
| `BIOMES` | 每层生态：`backdrop` 背景风格、`weather` 天气、`hazards` 机关池、`decors` 大型装饰、`props` 地面小物件 |
| `BOSS_DEFS` | 30 个 Boss 的造型部件（body / weapon / head）、配色、血量、攻击列表、二阶段 |
| `BOSS_ASPECTS` | 4 种形态：额外攻击、附加特效与强调色 |
| `ENEMY_KINDS` / `LEVEL_FAUNA` | 怪物定义与每层群落 |
| `WEAPONS` / `UPGRADES` / `MUTATIONS` / `AFFIXES` / `ENDLESS_AFFIXES` | 武器、永久强化、变异、词缀 |
| `SHRINE_BLESSINGS` / `ROUTES` / `SKINS` | 神龛祝福、路线门、皮肤 |
| `BIND_ACTIONS` | 可重绑动作与默认键位 |
| `DIFFS` | 三档难度的血量 / 伤害 / 速度 / 细胞倍率 |

## 生成与流程

- `generateLevel(level)` —— 关卡生成：地形段、断崖、浮岛、石柱、平台、尖刺与生态机关、火把、装饰、商人、宝箱、神龛、试炼、传送门。返回的 `G.levelData` 供绘制与 AI 使用。
- `startLevel(n)` —— 进入关卡、重置实体、播放关卡标题。
- `newRun()` / `continueSavedRun()` / `saveRun()` —— 新游戏、继续、中途存档。
- `spawnEnemies` / `makeEnemy` / `maybeMakeElite` / `makeBoss` —— 刷怪、怪物初始化、精英化、Boss 初始化。
- `updatePlaying(dt)` —— 主更新循环（输入、玩家、敌人、投射物、机关、拾取、相机、流程判定）。

## 战斗

- `updateEnemy(e, dt)` —— 按 `e.type` 分派的 AI；`updateBoss(e, dt)` 处理 Boss 的攻击轮转、阶段转换与位移。
- `chooseBossAttack` / `startBossAttack` —— 选择并启动 Boss 招式（slam / shockwave / charge / summon / bomb / rain / volley / teleport / radial / dash / beam / spiral / meteor / sweep）。
- `hitEnemy` / `killEnemy` / `hurtPlayer` —— 伤害结算、掉落、死亡效果。
- `updateHazards(dt)` —— 所有地图机关的状态与命中判定（尖刺、锯轮、酸池、喷火、落石、冰锥、裂隙）。

## 绘制

- `render()` —— 主渲染入口。
- `drawBackground` / `drawLevelWorld` / `drawForeground` —— 背景视差、世界、前景与暗角。
- `drawEnemies` / `drawBoss` —— 怪物与 Boss（按 body 分发的身体、武器、头部、形态特效）。
- `drawHazards` —— 每种机关独立绘制。
- `drawHUD` / `drawMinimap` / `drawPause` / `drawBestiary` / `drawMerchantShop` / `drawRouteChoice` —— 界面。

## 常见扩展

**加一种怪物**
1. 在 `ENEMY_KINDS` 加定义，或直接在 `makeEnemy` 里加 `else if(type === 'xxx')` 分支。
2. 在 `updateEnemy` 加 AI 分支（参考 leaper / bomber）。
3. 在 `drawEnemies` 加绘制分支。
4. 把类型加进 `spawnEnemies` 的刷怪池或 `LEVEL_FAUNA`。

**加一个 Boss**
在 `BOSS_DEFS` 追加一项即可（名字、体型、武器、头、配色、血量、攻击列表）。新招式需要同时改 `startBossAttack` 与绘制。

**加一种地图机关**
1. 在 `BIOMES[i].hazards` 里加入类型名。
2. 在 `generateLevel` 的机关生成段加该类型的字段。
3. 在 `updateHazards` 加状态与命中判定。
4. 在 `drawHazards` 加绘制。

**加一层新生态**
`PALETTES` / `LEVEL_NAMES` / `LEVEL_LAYOUTS` / `BIOMES` / `LEVEL_FAUNA` / `BOSS_DEFS` 各加一项（按 `(level-1) % 30` 循环取用）。
