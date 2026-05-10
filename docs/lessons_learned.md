# Lessons Learned

## CSS 选择器陷阱

**问题：** 给 `#primaryBtn` 和 `#successBtn` 加 `:checked` 样式时，没有考虑同 objectName 的非 checkable 按钮（如 "设置/Set"、"连接/Connect"）。默认样式改为灰色后，所有按钮都变灰了。

**解决：** 用 `[checkable="true"]` 属性选择器精确匹配只读 toggle 按钮：
```css
QPushButton#primaryBtn[checkable="true"] { ... }  /* 只影响 toggle */
QPushButton#primaryBtn { ... }                      /* 普通按钮保持蓝色 */
```

**教训：** PyQt5 的 CSS 选择器支持属性选择器 `[attr="value"]`，在改样式前先检查 objectName 被哪些控件共用。

---

## 按钮状态同步时机

**问题：** `_toggle_axis_output` 和 `_toggle_axis_lock_zero` 只在操作成功时调用 `_sync_axis_button_states`。失败时按钮停留在 toggled 状态，与硬件状态不一致。

**解决：** 无论成功失败都调用 sync：
```python
if self._fc.set_output(axis, on):
    self._log(...)
self._sync_axis_button_states(axis)  # 总是执行
```

**教训：** toggle 按钮的状态同步必须覆盖所有代码路径，不能只放在 success branch。

---

## QScrollArea 导入遗漏

**问题：** 使用了 `QScrollArea` 但忘记导入，运行时 `NameError`。

**解决：** 添加 `from PyQt5.QtWidgets import ..., QScrollArea, ...`

**教训：** 新增 PyQt5 组件后立即检查 import，不要依赖"运行时发现"。可以 `grep -n "QScroll" app/gui.py` 确认既有使用又有导入。

---

## QFontMetrics 替代硬编码像素

**问题：** `painter.drawText(100, 18, "回读估算 / Estimated")` 中 x=100 是硬编码，不同字体/DPI 下 "目标场 / Target" 宽度不同，导致重叠。

**解决：** 用 `QFontMetrics.horizontalAdvance(text)` 动态计算：
```python
fm = painter.fontMetrics()
est_x = 12 + fm.horizontalAdvance(target_text) + 20
```

**教训：** QPainter 中所有文字定位都不应硬编码像素，必须用 QFontMetrics 计算。

---

## QHeaderView.Stretch vs ResizeToContents

**问题：** 9 列 QTableWidget 用 `Stretch` 模式，窄窗口时所有列等比缩小，表头文字截断。

**解决：** 改为 `ResizeToContents` + `setMinimumSectionSize(50)`，列宽根据内容自适应。

**教训：** 列数 > 6 时不要用 Stretch，用 ResizeToContents 或 Interactive + 预设宽度。

---

## 测试驱动的安全感

**模式：** 每次修改后运行 `python -m unittest tests.test_hardware_core -v`，20 个测试全通过才继续。这让 UI 改动（不影响后端）有了信心保障。

**复用：** 任何涉及 `app/gui.py` 的改动，先跑测试确认 baseline，改完再跑一次确认无回归。

---

## `_update_toggle_button` 的 blockSignals 模式

**模式：** 更新 checkable 按钮的 checked 状态时，必须 `blockSignals(True)` → `setChecked()` → `blockSignals(False)`，否则会触发 `toggled` 信号导致循环调用。

```python
def _update_toggle_button(self, btn, on, on_text, off_text):
    btn.blockSignals(True)
    btn.setChecked(on)
    btn.blockSignals(False)
    btn.setText(on_text if on else off_text)
```

这个模式在所有需要"程序化更新 toggle 状态"的场景下通用。
