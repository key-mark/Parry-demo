## ADDED Requirements

### Requirement: Player Movement
玩家 SHALL 能使用键盘左右方向键（或 A/D 键）控制角色在水平方向上移动。

#### Scenario: 玩家向左移动
- **WHEN** 玩家按下 A 键或左方向键
- **THEN** 玩家角色以固定速度向左移动

#### Scenario: 玩家向右移动
- **WHEN** 玩家按下 D 键或右方向键
- **THEN** 玩家角色以固定速度向右移动

#### Scenario: 玩家无输入时静止
- **WHEN** 玩家未按下任何移动键
- **THEN** 玩家角色保持当前位置不动

### Requirement: Player Attack
玩家 SHALL 能按下攻击键（J 键）对前方敌人造成伤害。

#### Scenario: 普通攻击命中敌人
- **WHEN** 玩家按下 J 键且在攻击命中帧时攻击判定框与敌人碰撞体重叠
- **THEN** 敌人受到普攻伤害（预设数值），敌人进入短暂受击硬直

#### Scenario: 普通攻击未命中
- **WHEN** 玩家按下 J 键但攻击判定框未与敌人重叠
- **THEN** 攻击动作播放完成，无伤害产生

#### Scenario: 攻击冷却限制
- **WHEN** 玩家在一次攻击动作进行中再次按下 J 键
- **THEN** 新攻击指令被忽略，需等当前攻击动作完成

### Requirement: Player Parry (弹反)
玩家 SHALL 能按下格挡键（K 键）进入弹反状态，在弹反窗口内若受到敌人攻击则触发弹反成功。

#### Scenario: 弹反成功
- **WHEN** 玩家在敌人攻击命中前的弹反时间窗口内按下 K 键
- **THEN** 敌人攻击被格挡，玩家不受伤害，敌人进入长硬直状态，随后玩家可进行高伤害反击

#### Scenario: 弹反失败——过早
- **WHEN** 玩家在弹反窗口之前按下 K 键（提前格挡）
- **THEN** 弹反窗口未覆盖到敌人攻击时机，玩家受到正常伤害

#### Scenario: 弹反失败——过晚
- **WHEN** 玩家在敌人攻击已命中后才按下 K 键
- **THEN** 玩家已受到伤害，格挡无效

#### Scenario: 弹反冷却
- **WHEN** 玩家一次弹反（无论成功失败）结束后
- **THEN** 弹反进入冷却期，期间再次按下 K 键无效

### Requirement: Player Dodge (闪避)
玩家 SHALL 能按下闪避键（Space 键）进行一次快速位移，闪避期间无敌。

#### Scenario: 闪避躲过攻击
- **WHEN** 玩家在敌人攻击命中前按下 Space 键进入闪避状态
- **THEN** 敌人攻击判定对玩家无效，玩家位移一小段距离

#### Scenario: 闪避冷却
- **WHEN** 玩家一次闪避动作结束后
- **THEN** 闪避进入冷却期，期间再次按下 Space 键无效

### Requirement: Player Health
玩家 SHALL 拥有生命值，受到伤害时扣减，归零时游戏失败。

#### Scenario: 玩家受伤
- **WHEN** 玩家受到敌人攻击伤害
- **THEN** 玩家生命值扣减对应数值

#### Scenario: 玩家死亡
- **WHEN** 玩家生命值降至 0
- **THEN** 玩家角色消失或变为不可控，屏幕显示"失败"文字

### Requirement: Player Visual Feedback
玩家 SHALL 在不同状态下有不同的视觉反馈（用颜色或缩放变化区分）。

#### Scenario: 弹反成功时视觉反馈
- **WHEN** 玩家弹反成功
- **THEN** 玩家角色短暂闪烁或变色（如变成金色），以区分正常状态

#### Scenario: 受伤时视觉反馈
- **WHEN** 玩家受到伤害
- **THEN** 玩家角色短暂闪烁红色
