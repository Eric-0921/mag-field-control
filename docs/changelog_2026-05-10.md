# Changelog — 2026-05-10 迭代

## Commit 1: `db844ef` — 安全功能 + Bug 修复 + Bilingual UI

### Task 1: Config I/O 提取
- 新建 `app/config_io.py`，从 `app/gui.py` 提取 `load_config`/`save_config`
- 零 PyQt5 依赖，可独立测试
- 测试 import 路径同步更新

### Task 2: 串口通信日志面板
- `instruments/magnet_coil.py`: 新增 `set_raw_log_callback` + `exchange()` 中 TX/RX 回调
- `core/field_controller.py`: 新增 `set_serial_log_callback()` 传播到三轴
- `app/gui.py`: 新增导航页 "串口日志" + `_build_serial_log_page()` + `_on_serial_raw()`

### Task 3: 急停回读确认
- `instruments/magnet_coil.py`: 新增 `get_output_state()` 方法
- `core/field_controller.py`: 新增 `verify_emergency_stop()` 方法
- `app/gui.py`: `_emergency_stop()` + `QTimer.singleShot(500, self._verify_estop)`

### Task 4: 设备身份绑定 (IDN)
- `config.xml` 扩展 `Idn` 属性
- `core/field_controller.py`: 新增 `match_devices_to_axes()` 静态方法
- 自动检测后立即保存 IDN 绑定

### Task 5: 端口扫描回退修复
- `_scan_ports()`: 端口消失时 combo 置空，不 fallback

### Task 6: 一键导出调试包
- 新建 `app/debug_export.py`，打包 config + 日志 + 数据 + 快照

### Bilingual UI 修复
- 导航树宽度: `setFixedWidth(180)` → `setMinimumWidth(200)` + `setMaximumWidth(260)`
- 工具栏按钮缩短文字
- 所有按钮: "中文 / English" → "中文\nEnglish" 双行格式
- 表头重排，向量场描述加 `setWordWrap(True)`

---

## Commit 2: `7fe760c` — Toggle 按钮 + 响应式布局 + 文档

### 1. Toggle 按钮颜色反馈
- `SIEMENS_STYLE` 中为 `#successBtn[checkable="true"]` 和 `#primaryBtn[checkable="true"]` 添加 `:checked` 样式
- 未选中: 灰色 `#b8b8b8` + 深色文字 `#2a2a2a`（对比度 7.5:1）
- 选中: 绿色/蓝色 + 白字
- 用 `[checkable="true"]` 选择器区分 toggle 和普通按钮

### 2. Step 2 数据表格响应式
- 设置列 stretch 因子（数据列 2-3，标签/按钮列 0）
- `field_group.setMinimumHeight(280)` 防止行高压缩

### 3. 笛卡尔输出表格响应式
- 标签列 stretch=0，数值列 stretch=1

### 4. 计算参数表格列宽
- `QHeaderView.Stretch` → `QHeaderView.ResizeToContents`
- `header.setMinimumSectionSize(50)`

### 5. 可视化标签防重叠
- 用 `QFontMetrics.horizontalAdvance()` 动态计算文字宽度
- 第二个标签 x 坐标 = 第一个标签宽度 + 20px 间距

### 6. 页面级 QScrollArea
- 手动控制页和向量场页包裹 `QScrollArea`
- 添加 `QScrollArea` 到 imports

### 7. 数据刷新完善
- 切换输出/锁定零场后立即更新 Step 2 所有字段
- 设置零偏后立即更新 Step 2 零偏显示
- `_on_current_changed` 统一调用 `_update_step2_fields` + `_sync_axis_button_states`

### 8. Bug 修复 (Code Review 发现)
- `_toggle_axis_output`/`_toggle_axis_lock_zero`: 操作失败时也调用 `_sync_axis_button_states`
- 防止按钮状态与硬件状态不一致

### 9. 文档
- 新建 `docs/` 目录
- `docs/changelog_2026-05-10.md`: 迭代 changelog
- `docs/review_checklist.md`: 可复用 code review checklist
- `docs/lessons_learned.md`: 经验教训

---

## 涉及文件

| 文件 | 操作 | Commit |
|------|------|--------|
| `app/config_io.py` | 新建 | db844ef |
| `app/debug_export.py` | 新建 | db844ef |
| `CLAUDE.md` | 新建 | db844ef |
| `app/gui.py` | 大量修改 | db844ef, 7fe760c |
| `config.xml` | 扩展 Idn 属性 + 设备绑定 | db844ef, 7fe760c |
| `core/field_controller.py` | 新增方法 | db844ef |
| `instruments/magnet_coil.py` | 新增方法 | db844ef |
| `tests/test_hardware_core.py` | import 路径更新 | db844ef |
| `docs/changelog_2026-05-10.md` | 新建 | 7fe760c |
| `docs/review_checklist.md` | 新建 | 7fe760c |
| `docs/lessons_learned.md` | 新建 | 7fe760c |

## 测试状态

全部 20 个测试通过，每次修改后均验证。
