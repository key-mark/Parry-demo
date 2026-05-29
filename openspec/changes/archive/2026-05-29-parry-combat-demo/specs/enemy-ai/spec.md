## ADDED Requirements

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
敌人 SHALL 在攻击前有明显的前摇信号（视觉变化 + 延迟），给玩家反应时间。

#### Scenario: 敌人攻击前摇
- **WHEN** 敌人在攻击范围内且准备攻击
- **THEN** 敌人进入前摇状态——角色颜色变为警告色（如红色）、停止移动、持续固定时间（如 0.5-1.0s），然后产生攻击判定

#### Scenario: 敌人攻击命中
- **WHEN** 敌人攻击判定产生且玩家未处于闪避无敌或弹反成功状态
- **THEN** 玩家受到伤害

#### Scenario: 敌人攻击冷却
- **WHEN** 敌人完成一次攻击（无论命中与否）
- **THEN** 敌人进入攻击冷却期，期间不会再次攻击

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
- **THEN** 敌人显示默认颜色（如蓝色）

#### Scenario: 攻击前摇外观
- **WHEN** 敌人进入攻击前摇
- **THEN** 敌人颜色逐渐变为红色（或直接切换为红色），给玩家明确警告信号

#### Scenario: 硬直状态外观
- **WHEN** 敌人受到弹反反击进入长硬直
- **THEN** 敌人闪烁或颜色变化（如黄色），表明处于可被追击状态
