## ADDED Requirements

### Requirement: Screen Shake on Damage
系统 SHALL 在玩家受到伤害时产生屏幕震动效果（Camera 随机偏移）。

#### Scenario: 玩家被击中时屏幕震动
- **WHEN** 玩家 HealthComponent 收到伤害
- **THEN** Main Camera Transform 在 0.15-0.25 秒内产生幅度 0.1-0.2 单位的随机抖动，然后恢复原位

### Requirement: Slow Motion on Parry Success
系统 SHALL 在弹反成功瞬间触发短暂全局慢动作效果。

#### Scenario: 弹反成功慢动作
- **WHEN** 玩家弹反成功（NotifyParrySuccess 被调用）
- **THEN** `Time.timeScale` 降至 0.1，持续 0.2-0.3 秒后线性恢复至 1.0

### Requirement: Shockwave on Parry Success
系统 SHALL 在弹反成功时在玩家位置产生一个径向扩散的冲击波视觉效果。

#### Scenario: 冲击波扩散
- **WHEN** 玩家弹反成功
- **THEN** 玩家位置出现一个白色半透明圆环 GameObject，在 0.3-0.5 秒内从半径 0.5 扩大到 3.0，同时透明度从 0.8 线性降至 0，然后自动销毁

### Requirement: Screen Flash Overlay
系统 SHALL 在弹反成功/失败时在屏幕边缘显示颜色边框闪烁。

#### Scenario: 弹反成功金色边框
- **WHEN** 玩家弹反成功
- **THEN** 屏幕四边显示金色半透明矩形边框，在 0.5-1.0 秒内从透明度 0.6 线性淡出至 0

#### Scenario: 受伤红色边框
- **WHEN** 玩家受到伤害
- **THEN** 屏幕四边显示红色半透明矩形边框，在 0.3-0.5 秒内从透明度 0.5 线性淡出至 0

### Requirement: Hit Flash on Enemy
系统 SHALL 在玩家普攻命中敌人时产生更明显的白色击打闪烁。

#### Scenario: 普攻命中闪烁
- **WHEN** 玩家普攻击中敌人
- **THEN** 敌人 SpriteRenderer 短暂变为纯白色（持续 0.1 秒）后恢复原色，闪烁幅度比当前更强
