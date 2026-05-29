## 1. 核心特效系统

- [ ] 1.1 创建 `CombatEffects.cs`：静态方法提供 `PlayParrySuccess(Transform pos)`、`PlayHitReact()`、`PlayScreenShake()`、`PlayScreenFlash(Color)` 接口
- [ ] 1.2 实现屏幕震动：Camera Transform 随机偏移 Coroutine（幅度 0.12，持续 0.2s，频率 0.02s/次）
- [ ] 1.3 实现慢动作：`Time.timeScale` 降至 0.1 持续 0.25s 后 `Time.unscaledDeltaTime` 线性恢复
- [ ] 1.4 实现冲击波：动态创建圆形 GameObject，在 0.4s 内 scale 从 0.3 扩大到 4.0 + alpha 从 0.8 淡出到 0，然后 Destroy
- [ ] 1.5 实现屏幕边框闪烁：在 OnGUI 绘制半透明全屏矩形（红色=受伤 0.5s 淡出，金色=弹反 0.7s 淡出）
- [ ] 1.6 在 GameSetup 中创建 CombatEffects GameObject 并挂载脚本，Camera/CombatManager 引用自动查找

## 2. 敌人攻击前摇优化

- [ ] 2.1 重构 `EnemyAI.UpdateAttackWindup()`：蓄力阶段 scale 从 1.0 渐变到 1.3，color 渐变到红色
- [ ] 2.2 重构 `EnemyAI.PerformAttack()`：命中瞬间 scale 缩小到 0.8 后弹性恢复 + 白色闪烁 0.08s，然后执行伤害判定
- [ ] 2.3 攻击结束后恢复 scale 和颜色到默认值

## 3. 弹反与受伤反馈接入

- [ ] 3.1 修改 `PlayerController.NotifyParrySuccess()`：调用 `CombatEffects.PlayParrySuccess(transform)` 触发慢动作+冲击波+金色边框
- [ ] 3.2 修改 `PlayerController.HandleDeath()` 或在受伤路径：调用 `CombatEffects.PlayHitReact()` 触发屏幕震动+红色边框
- [ ] 3.3 确保 `AttackHitbox.OnTriggerEnter2D()` 中的 hit flash 增强为 `HealthComponent.FlashColor(Color.white)` 持续 0.1s

## 4. 集成测试与调优

- [ ] 4.1 运行场景，测试完整流程：敌蓄力→命中瞬间→玩家弹反成功→慢动作+冲击波→反击
- [ ] 4.2 验证弹反失败：玩家受伤→屏幕震动+红色边框
- [ ] 4.3 调整 Inspector 参数至手感满意（震动幅度、慢动作时长、边框透明度等）
