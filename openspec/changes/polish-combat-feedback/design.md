## Context

当前 demo 已实现基础弹反战斗循环。问题是反馈信号弱：
- 敌人攻击前摇只用 `spriteRenderer.color = red` 无法传递"何时命中"的时间信息
- 弹反成功仅金色闪烁，容易被忽略
- 普攻命中无任何视觉反馈

本设计在不引入外部资源的前提下，用纯代码实现一套有层次感的战斗视觉反馈系统。

## Goals / Non-Goals

**Goals:**
- 敌人攻击：两阶段可视化——蓄力（渐进）→ 命中闪光（瞬间爆发）
- 弹反成功：全屏慢动作 + 径向冲击波 + 屏幕边框金色闪烁
- 弹反失败/被击：屏幕震动 + 红色边框闪屏
- 普攻命中：目标白色闪烁（已有基础，增强幅度）
- 所有效果纯代码，零外部资源

**Non-Goals:**
- 不引入粒子系统（ParticleSystem）
- 不引入 Animator/Animation
- 不引入 Shader 修改
- 不增加音频

## Decisions

### 1. 攻击两阶段：蓄力缩放 + 命中白闪
**选择**：蓄力阶段用 `transform.localScale` 从 1.0 渐变到 1.3，SpriteRenderer.color 从白色渐变到红色；命中瞬间 Scale 弹回 0.8 再恢复 + 白色闪烁  
**替代方案**：仅颜色变化、进度条 UI  
**理由**：缩放变化传递"蓄力完成=即将命中"的时间信息，玩家可据此判断弹反时机。实现简单，不需要额外 GameObject。

### 2. 弹反成功：慢动作 + 冲击波
**选择**：`Time.timeScale` 临时降至 0.1 持续 0.3 秒 → 恢复；冲击波用 expanding circle（动态创建的 GameObject + SpriteRenderer + 缩放动画）  
**替代方案**：仅颜色闪烁、全屏闪白  
**理由**：慢动作是格斗游戏经典的"击中停顿"效果，冲击波提供空间上的满足感。两者结合让弹反成功有"爽感"。`Time.timeScale` 是 Unity 内置功能，零成本。

### 3. 屏幕震动：Camera 偏移
**选择**：在 Main Camera 的 Transform 上做 perlin-noise 式随机偏移，持续 0.2s  
**替代方案**：Cinemachine Impulse、仅角色震动  
**理由**：Camera 震动直接操作 Transform，不依赖任何包。2D 游戏中常用，简单有效。

### 4. 屏幕边框闪屏：OnGUI 绘制
**选择**：在 CombatManager.OnGUI 中绘制全屏半透明矩形（Color.Lerp 淡出），红色=受伤，金色=弹反成功  
**替代方案**：Canvas/Image overlay、全屏 Sprite  
**理由**：已有 OnGUI 逻辑（血条），在此扩展最轻量。无需额外 Canvas/GameObject。

### 5. 特效架构：CombatEffects 单例
**选择**：新增 `CombatEffects.cs` MonoBehaviour，提供静态方法 `PlayParrySuccess()`、`PlayHitReact()`、`PlayScreenShake()` 等  
**替代方案**：在各脚本中内联特效代码  
**理由**：特效逻辑集中管理，方便调参和禁用。PlayerController/EnemyAI 只需调用一行。

## Risks / Trade-offs

- **Time.timeScale 影响全局** → 只调 0.1 持续 0.3s，且仅在弹反成功时触发（频率低），影响可接受
- **OnGUI 性能** → 仅绘制几个矩形，帧率影响可忽略
- **冲击波 GameObject 动态创建/销毁** → 用对象池或及时 Destroy 避免泄漏
- **Camera 震动可能让玩家头晕** → 震动幅度很小（0.1-0.2 单位），持续时间短
