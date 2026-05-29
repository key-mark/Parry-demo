## 1. 项目基础设施

- [x] 1.1 创建 `Assets/Scripts/` 目录结构（Player/、Enemy/、Core/ 子目录）
- [x] 1.2 在 TagManager 中添加 Player 和 Enemy 自定义 Layer
- [x] 1.3 在 Physics2D Settings 中禁用 Player-Player、Enemy-Enemy 碰撞

## 2. 战斗核心系统

- [x] 2.1 创建 `CombatManager.cs`：管理 HP 显示（OnGUI 文字）、胜负判定逻辑
- [x] 2.2 创建 `HealthComponent.cs`：生命值、受伤接口、死亡回调、颜色闪烁反馈
- [x] 2.3 在场景中设置 CombatManager GameObject 并挂载脚本

## 3. 玩家角色

- [x] 3.1 创建 `PlayerController.cs`：左右移动（A/D 或方向键）、朝向翻转
- [x] 3.2 实现玩家普通攻击（J 键）：攻击判定框、冷却、命中检测
- [x] 3.3 实现玩家弹反（K 键）：弹反时间窗口、成功/失败判定、冷却
- [x] 3.4 实现玩家闪避（Space 键）：短距离位移、无敌帧、冷却
- [x] 3.5 集成 HealthComponent：受伤逻辑、死亡处理
- [x] 3.6 创建玩家 GameObject：SpriteRenderer（纯色方块）、BoxCollider2D、Rigidbody2D（Kinematic）、PlayerController、HealthComponent

## 4. 敌人 AI

- [x] 4.1 创建 `EnemyAI.cs`：巡逻状态（路径点来回移动）、追击状态（侦测玩家距离）
- [x] 4.2 实现敌人攻击行为：进入攻击范围 → 攻击前摇（变色警告 + 延迟） → 产生攻击判定 → 冷却
- [x] 4.3 实现敌人受击反馈：普通硬直（受普攻）、长硬直（受弹反反击）、颜色变化
- [x] 4.4 集成 HealthComponent：受伤逻辑、死亡移除
- [x] 4.5 创建敌人 GameObject：SpriteRenderer（纯色方块）、BoxCollider2D、Rigidbody2D（Kinematic）、EnemyAI、HealthComponent

## 5. 场景搭建与调试

- [x] 5.1 在 SampleScene 中放置玩家和至少 1 个敌人，调整初始位置
- [x] 5.2 设置战斗边界（空 GameObject + BoxCollider2D 作为墙壁）
- [x] 5.3 在 Inspector 中配置所有 public 参数（速度、伤害、时间窗口、冷却）
- [x] 5.4 运行场景，验证完整的战斗循环：普攻、弹反、闪避、敌人 AI、胜负判定
