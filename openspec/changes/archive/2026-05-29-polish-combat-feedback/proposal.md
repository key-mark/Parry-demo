## Why

当前弹反战斗 demo 的反馈信号过于隐晦：敌人攻击前仅靠变红提示，玩家无法判断攻击何时真正命中；弹反成功/失败缺少清晰的视觉区分（成功仅金色闪烁，幅度太小）。玩家在战斗中难以形成"看信号→反应→获得反馈"的闭环，体验感差。

## What Changes

- 敌人攻击前摇改为**两阶段**：蓄力阶段（渐进式红色加深/缩放变化）→ 闪光命中瞬间（短暂白色爆发），让玩家明确知道"什么时候被打"
- 弹反成功：增加**全屏慢动作 + 大范围冲击波效果**，让成功感强烈
- 弹反失败/被击中：增加**屏幕震动 + 红色边框闪屏**，区分于弹反成功
- 新增攻击命中反馈：普攻命中敌人时的白色击打闪烁效果
- 所有反馈效果使用纯代码实现（无需额外资源文件）

## Capabilities

### New Capabilities
- `combat-visual-fx`: 战斗视觉特效系统——屏幕震动、慢动作、边框闪屏、冲击波效果，纯代码实现

### Modified Capabilities
- `enemy-ai`: 敌人攻击前摇规格变更——从单阶段变红改为两阶段（蓄力渐进 + 命中闪光）
- `player-combat`: 玩家弹反反馈规格变更——弹反成功增加全屏特效，弹反失败增加屏幕震动区分

## Impact

- `Assets/Scripts/Core/`：新增 `CombatEffects.cs`（视觉特效管理器）
- `Assets/Scripts/Enemy/EnemyAI.cs`：修改攻击前摇逻辑，分离蓄力和命中阶段
- `Assets/Scripts/Player/PlayerController.cs`：修改弹反回调，接入 CombatEffects
- `Assets/Scripts/Core/CombatManager.cs`：可能接入全局特效引用
- `Assets/Scripts/Core/GameSetup.cs`：创建 CombatEffects GameObject
