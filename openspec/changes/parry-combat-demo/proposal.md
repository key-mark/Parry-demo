## Why

需要一个可快速验证的"弹反战斗"核心玩法原型，用于测试精准格挡/反击手感是否达到预期。不依赖任何美术资源，纯几何体即可完成，便于快速迭代。

## What Changes

- 新增玩家角色：基础移动 + 攻击 + 格挡（弹反）+ 闪避
- 新增敌人 AI：巡逻/追击 + 攻击前摇（可读信号）+ 受弹反硬直
- 新增战斗核心循环：敌攻击判定 → 玩家格挡时机窗 → 弹反成功反击 / 失败受伤
- 新增简单 UI：玩家血量、敌人血量、弹反提示
- 使用 Unity 内置几何体（Square/Sprite 方块）代替美术资源

## Capabilities

### New Capabilities
- `player-combat`: 玩家角色的移动、攻击、格挡（弹反）、闪避、生命值管理
- `enemy-ai`: 敌人的巡逻、追击、攻击前摇信号、受击反馈、生命值管理
- `combat-loop`: 战斗核心规则——弹反判定时机窗、伤害计算、反击窗口、胜负条件

### Modified Capabilities
<!-- 无现有 spec，无需修改 -->

## Impact

- `Assets/Scripts/`：新增所有 C# 脚本（PlayerController、EnemyAI、CombatManager 等）
- `Assets/Scenes/SampleScene.unity`：修改场景，放入玩家和敌人对象
- `Packages/manifest.json`：可能需要添加 Input System（若沿用旧版则无需改动）
- `ProjectSettings/TagManager.asset`：可能需要添加自定义 Layer（Player、Enemy）
