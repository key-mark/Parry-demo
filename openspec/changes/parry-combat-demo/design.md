## Context

Unity 2022.3 LTS 2D 项目，全新空项目，无现有代码。使用内置渲染管线（非 URP），2D Physics2D，旧版 Input Manager（非 Input System 包）。不使用任何美术资源，所有视觉表现用 Unity 内置 Sprite/Square 几何体 + 颜色区分。

## Goals / Non-Goals

**Goals:**
- 玩家可控制角色左右移动、攻击、格挡（弹反）、闪避
- 敌人有巡逻/追击行为，攻击有明显前摇信号
- 弹反机制：在敌人攻击命中前的精确时间窗口内格挡，成功则反击并造成高额伤害，失败则玩家受伤
- 简单的 HP 系统 + 胜负条件
- 纯几何体视觉，无需美术资源
- 单场景即可运行完整对战

**Non-Goals:**
- 不涉及动画系统（Animator/Animation）
- 不涉及音效
- 不支持手柄（仅键盘）
- 不做 UI 菜单/暂停/设置
- 不涉及多种敌人类型（本次仅一种敌人）
- 不做关卡/场景切换

## Decisions

### 1. 输入方案：使用旧版 Input Manager
**选择**：`Input.GetAxis` / `Input.GetKeyDown`  
**替代方案**：Unity Input System Package  
**理由**：项目已配置旧版 Input Manager，无需额外安装包、无需创建 Input Action Asset。对于 demo 级别的键盘输入完全够用。若后续需要手柄支持再迁移。

### 2. 视觉方案：Sprite + 纯色方块
**选择**：`Sprite.Create` 运行时创建纯色 1x1 像素 sprite，通过 Transform 缩放拉伸  
**替代方案**：Unity UI Canvas、Mesh + Material.SetColor  
**理由**：Sprite 方式直接在世界空间渲染，与 2D 物理碰撞器配合自然，无需 Canvas 层级管理。运行时生成无需任何导入资源。

### 3. 碰撞检测：2D 物理触发器
**选择**：`BoxCollider2D` + `Rigidbody2D`（Kinematic）+ `OnTriggerEnter2D`  
**替代方案**：手动距离检测（Vector3.Distance）、Raycast  
**理由**：Unity 2D 物理已内置、支持 Layer 过滤、碰撞回调方便。对于近战攻击/格挡判定足够精确。

### 4. 弹反计时机制：攻击命中前固定帧窗口
**选择**：敌人在攻击动画固定时间点产生攻击判定，玩家需在此前一个窄窗口（~0.2s）内按下格挡键  
**替代方案**：基于动画事件（AnimationEvent）、基于碰撞体进入  
**理由**：纯代码驱动的时序控制最直接，不依赖动画系统，调试方便，参数可调。

### 5. 状态管理：简单 if-else / 状态变量
**选择**：用 `enum` + `switch/time` 管理玩家和敌人状态  
**替代方案**：State Machine Behaviour、完整 FSM 框架  
**理由**：3-4 个状态（player: idle/move/attack/parry/parry_stun；enemy: patrol/chase/attack_windup/attack/hurt/die），直接写 switch 比引入 FSM 库更轻量，demo 规模足够。

### 6. 架构：MonoBehaviour 直连
**选择**：PlayerController、EnemyAI、CombatManager 三个 MonoBehaviour，通过序列化字段或 FindObjectOfType 引用  
**替代方案**：ScriptableObject 事件系统、依赖注入  
**理由**：demo 规模不需要解耦层，直连最快出效果。三个脚本职责清晰，修改方便。

## Risks / Trade-offs

- **弹反手感调优依赖参数试错** → 将所有时间窗、伤害值、速度等暴露为 public 序列化字段，可在 Inspector 中实时调整
- **旧版 Input 不支持热插拔/手柄** → 明确限定 demo 仅支持键盘，写在 Non-Goals 中
- **FindObjectOfType 在单场景下没问题** → 仅一个场景，不会出现多实例冲突
- **硬编码的数值平衡可能偏差** → 公开所有参数到 Inspector，方便调整
