### Requirement: Enemy Patrol
敌人 SHALL 在没有发现玩家时在固定路径点之间来回巡逻。

#### Scenario: 敌人巡逻移动
- **WHEN** 玩家不在敌人侦测范围内
- **THEN** 敌人沿预设路径点来回移动，速度低于追击速度

### Requirement: Enemy Chase
敌人 SHALL 在发现玩家后切换为追击状态，向玩家方向移动。

#### Scenario: 敌人侦测到玩家
- **WHEN** 玩家进入敌人侦测范围（距离阈值）
- **THEN** 敌人停止巡逻，转向玩家并以追击速度靠近

#### Scenario: 敌人失去玩家目标
- **WHEN** 玩家逃离侦测范围且超过一段脱战时间
- **THEN** 敌人回到巡逻状态

### Requirement: Enemy Attack with Telegraph
敌人 SHALL 在攻击前使用两阶段视觉信号：蓄力阶段（渐进缩放+变色）和命中瞬间（爆发闪光），给玩家清晰的时间信息以判断弹反时机。

#### Scenario: 敌人攻击蓄力阶段
- **WHEN** 敌人在攻击范围内且准备攻击
- **THEN** 敌人进入蓄力状态——角色 scale 在 windupDuration 内从 1.0 线性增长至 1.3，SpriteRenderer.color 从默认色渐进变为红色，同时停止移动。该阶段持续 windupDuration 秒。

#### Scenario: 敌人攻击命中瞬间
- **WHEN** 敌人蓄力阶段结束后
- **THEN** 敌人 scale 瞬间缩小至 0.8 后弹性恢复至 1.0，SpriteRenderer 短暂闪烁白色（持续 0.08 秒），同时产生攻击判定

#### Scenario: 敌人攻击命中
- **WHEN** 敌人攻击判定产生且玩家未处于闪避无敌或弹反成功状态
- **THEN** 玩家受到伤害

#### Scenario: 敌人攻击冷却
- **WHEN** 敌人完成一次攻击（无论命中与否）
- **THEN** 敌人进入攻击冷却期，期间不会再次攻击，scale 和颜色恢复默认

### Requirement: Enemy Hurt and Stun
敌人 SHALL 在受击时进入硬直状态，弹反反击造成的硬直时间更长。

#### Scenario: 普通受击
- **WHEN** 敌人受到玩家普通攻击
- **THEN** 敌人生命值扣减，进入短暂硬直（0.2-0.3s），颜色短暂变白

#### Scenario: 弹反反击受击
- **WHEN** 敌人受到玩家弹反成功后的反击
- **THEN** 敌人生命值大幅扣减，进入长硬直（0.5-1.0s），颜色短暂变黄

### Requirement: Enemy Health and Death
敌人 SHALL 拥有生命值，归零时死亡。

#### Scenario: 敌人死亡
- **WHEN** 敌人生命值降至 0
- **THEN** 敌人角色消失，若场景中无剩余敌人则显示"胜利"

### Requirement: Enemy Visual Feedback
敌人 SHALL 在不同状态下有视觉区分。

#### Scenario: 巡逻状态外观
- **WHEN** 敌人处于巡逻或追击状态
- **THEN** 敌人显示默认颜色（如蓝色），scale 为 1.0

#### Scenario: 攻击蓄力外观
- **WHEN** 敌人进入攻击蓄力
- **THEN** 敌人颜色渐进变红，scale 渐进增大至 1.3，给玩家明确的蓄力进度信号

#### Scenario: 攻击命中闪光
- **WHEN** 敌人蓄力结束产生攻击判定
- **THEN** 敌人短暂变白闪烁，scale 先缩小再弹回，视觉效果清晰表明"攻击已发出"

#### Scenario: 硬直状态外观
- **WHEN** 敌人受到弹反反击进入长硬直
- **THEN** 敌人闪烁或颜色变化（如黄色），表明处于可被追击状态
