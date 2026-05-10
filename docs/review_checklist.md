# Code Review Checklist — mag-field-control

## UI / PyQt5 专项

### Toggle 按钮 (checkable QPushButton)
- [ ] CSS 是否定义了 `:checked` 伪状态？没有则按钮无颜色反馈
- [ ] 是否用 `[checkable="true"]` 选择器区分 toggle 和普通按钮？否则同 objectName 的非 checkable 按钮会被误改样式
- [ ] 未选中状态的文字颜色对比度是否 ≥ 4.5:1？灰色背景 + 白字是常见陷阱
- [ ] 操作失败时是否调用 `_sync_axis_button_states`？否则按钮状态与硬件不一致
- [ ] `blockSignals(True/False)` 是否正确包裹？防止信号循环触发

### 响应式布局
- [ ] QGridLayout 是否设置了 `setColumnStretch`？否则列宽由 widget min/max 决定，缩小时重叠
- [ ] 数据表格是否有最小高度 `setMinimumHeight`？否则行高被压缩
- [ ] QHeaderView 是否用 `ResizeToContents` 而非 `Stretch`？9+ 列用 Stretch 会截断表头
- [ ] 硬编码像素位置 (painter.drawText) 是否用 `QFontMetrics` 动态计算？否则不同 DPI/字体下重叠
- [ ] 页面内容较多时是否包裹 `QScrollArea`？否则窗口缩小时内容被裁剪
- [ ] `QScrollArea` 是否已导入？

### 信号与数据刷新
- [ ] 改变状态后是否立即更新所有相关 UI 字段？不要只依赖 poll 回调
- [ ] `_on_current_changed` 是否更新了所有 Step 2 字段？
- [ ] 设置零偏/锁定零场后是否立即刷新 Step 2？输出关闭时 poll 不触发 current_changed

## 线程安全

- [ ] `MagnetCoilController._cached_current` 的读写是否都在 `_current_lock` 保护下？
- [ ] GUI 线程调用 `get_status()` 读取多个属性时，是否存在 TOCTOU 竞态？（可接受：显示用途）
- [ ] 回调函数是否用 `try/except` 包裹？串口通信不能因日志回调崩溃

## 配置与持久化

- [ ] `config.xml` 扩展是否向后兼容？缺省属性用 `node.get("attr", default)`
- [ ] 自动检测后是否立即保存 IDN 绑定？否则重启后丢失匹配
- [ ] `save_config()` 是否在连接成功后调用？

## 测试

- [ ] 每次修改后是否运行 `python -m unittest tests.test_hardware_core -v`？
- [ ] 20 个测试是否全部通过？
- [ ] UI 改动是否影响后端逻辑？（通常不影响，但需确认 import 路径）

## 提交前检查

- [ ] `git diff --stat` 确认改动范围正确
- [ ] 无敏感信息泄露（COM 端口号、设备序列号等属于正常配置）
- [ ] 新文件是否已 `git add`？
