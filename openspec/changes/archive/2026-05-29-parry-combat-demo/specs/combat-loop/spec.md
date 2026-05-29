## ADDED Requirements

### Requirement: Parry Timing Window
系统 SHALL 在敌人攻击命中前的固定时间窗口内判定弹反是否成功。

#### Scenario: 时间窗口内格挡——弹反成功
- **WHEN** 敌人在攻击前摇后产生攻击命中事件，且玩家格挡键在命中前 0.15-0.25 秒内按下
- **THEN** 判定弹反成功，玩家不受伤害，敌人进入弹反硬直

#### Scenario: 时间窗口外格挡——弹反失败
- **WHEN** 敌人在攻击前摇后产生攻击命中事件，且玩家格挡键不在有效窗口内按下
- **THEN** 判定弹反失败，玩家受到正常伤害

### Requirement: Damage Calculation
系统 SHALL 根据攻击类型计算伤害值。

#### Scenario: 玩家普攻伤害
- **WHEN** 玩家普通攻击命中敌人
- **THEN** 敌人扣除普攻固定伤害值

#### Scenario: 弹反反击伤害
- **WHEN** 玩家在弹反成功后执行反击（自动触发或再次输入攻击）
- **THEN** 敌人扣除弹反反击伤害值（明显高于普攻伤害）

#### Scenario: 敌人攻击伤害
- **WHEN** 敌人攻击命中玩家
- **THEN** 玩家扣除敌人攻击固定伤害值

### Requirement: Health Display
系统 SHALL 在屏幕上显示玩家和敌人的当前生命值。

#### Scenario: 生命值显示
- **WHEN** 游戏进行中
- **THEN** 屏幕上方或角色头顶显示玩家和敌人的 HP 数值或血条

### Requirement: Win and Lose Conditions
系统 SHALL 在特定条件下判定胜负。

#### Scenario: 玩家胜利
- **WHEN** 所有敌人生命值降至 0
- **THEN** 屏幕显示"Victory / 胜利"文字，战斗结束

#### Scenario: 玩家失败
- **WHEN** 玩家生命值降至 0
- **THEN** 屏幕显示"Defeat / 失败"文字，玩家不可操控

### Requirement: Combat Boundaries
系统 SHALL 限制战斗区域范围，角色不可移出。

#### Scenario: 边界限制
- **WHEN** 玩家或敌人试图移出战斗区域边界
- **THEN** 角色被阻挡在边界内，不能超出
