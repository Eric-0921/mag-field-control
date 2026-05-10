# 磁场控制系统 (Mag Field Control)

三轴 Helmholtz 线圈磁场控制软件，基于 Python/PyQt5，逆向自原有 .NET `SimplePowerController.exe` 并扩展。

## 快速启动

```bash
# macOS
./run_mac.command

# Windows
run_win.bat
```

使用 `odmr-gui` conda 环境（与 odmr-control 共享）。

## 硬件协议

通过 RS-232 串口（9600 baud, 8N1）发送 SCPI 风格指令：

| 命令 | 说明 |
|------|------|
| `*IDN?` | 查询设备标识 |
| `CURR {amp:.5f}` | 设置输出总电流，设备侧单位为 A |
| `MEAS:CURR?` | 测量当前总电流，设备返回单位为 A |
| `OUTP 0/1` | 关闭/开启输出 |
| `VOLT {v:.0f}` | 设置电压限值 |
| `SYST:REM` | 切换到远程模式 |
| `SYST:LOC` | 切换到本地模式 |

每条命令以 `\n` 结尾。软件内部和界面统一使用 mA，串口下发时将 mA 转为 A；读取 `MEAS:CURR?` 时将设备返回的 A 转回 mA。

### 磁场换算

```
B(nT) = RecurCurrent(mA) × CoilConstant
TotalCurrent(mA) = ZeroOffset(mA) + RecurCurrent(mA)   # 锁定零场时
```

其中 `RecurCurrent` 是复现磁场电流，`ZeroOffset` 是零场偏置电流。未锁定零场时，输出总电流保持为零场偏置；锁定零场后，输出总电流为零场偏置与复现电流之和。

默认线圈常数 (nT/mA):
- X: 143.26
- Y: 141.77
- Z: 156.15

默认值来自原安装包 `para.xml`。反编译确认原程序使用同一组关系式:

- 目标复现电流: `RecurCurrent(mA) = TargetField(nT) / CoilConstant`
- 回读估算复现电流: `EstimatedRecurCurrent(mA) = ReadbackTotalCurrent(mA) - ZeroOffset(mA)`
- 回读估算磁场: `EstimatedField(nT) = EstimatedRecurCurrent(mA) × CoilConstant`

`EstimatedField` 是由电源电流回读推算得到，不是外部磁强计实测值。

## 架构

```
mag-field-control/
├── main.py                     # 入口
├── app/gui.py                  # 工业风格 GUI (西门子 WinCC 风格)
├── core/
│   ├── field_controller.py     # 统一门面: 三轴控制、轮询、信号
│   ├── sequence_engine.py      # 序列自动化引擎
│   ├── vector_field.py         # 球坐标 ↔ 笛卡尔转换
│   └── presets.py              # 磁场预设管理
├── instruments/
│   └── magnet_coil.py          # 单轴串口驱动
├── workers/
│   └── poll_worker.py          # 后台轮询线程
├── data/
│   └── recorder.py             # CSV 数据记录
├── presets/                    # 用户预设 (JSON)
├── Errors/                     # 错误日志
└── config.xml                  # 系统配置
```

### 层级关系

```
GUI / SequenceEngine
    ↓
FieldController (统一 API 门面)
    ↓
MagnetCoilController × 3 (串口驱动)
    ↑
AxisPollWorker × 3 (后台轮询 + 命令队列)
```

## 操作流程

### 1. 连接

1. 选择各轴对应的串口号和波特率
2. 点击"连接"或"全部连接"
3. 设备自动切换到远程模式并设置电压 75V

### 2. 零场校准

1. 输入各轴的零偏电流值
2. 点击"设置"应用零偏
3. 点击"开启全部输出"
4. 如需锁定零场，点击"锁定全部零场"

### 3. 复现磁场

1. 输入目标磁场值 (nT)，系统自动计算对应电流
2. 也可直接输入电流值 (mA)
3. 点击"设置"应用
4. 实测电流值由轮询自动更新
5. 回读估算磁场仅在输出开启且锁定零场后显示；未锁定零场时不会把零偏电流换算成复现磁场

## 序列自动化

可编程控制磁场序列，支持：

- 多步骤序列（每步设定 X/Y/Z 场值）
- 可配置建立时间 (settle time) 和保持时间
- 三种触发方式: immediate / delay / manual
- 循环执行（有限次或无限循环）
- 完成后自动归零
- 实时数据记录到 CSV
- CSV 记录显式区分目标磁场、回读总电流、估算复现电流和估算磁场

序列以 JSON 格式保存/加载。

## 向量场工具

NV 中心实验常用球坐标描述磁场方向。内置计算器支持：

- 球坐标 (B, θ, φ) → 笛卡尔 (Bx, By, Bz)
- 笛卡尔 → 球坐标反向计算
- XY/XZ/YZ 三视图方向预览
- 目标场与回读估算场双向量对比
- 只读计算参数面板: 线圈常数、零偏、目标复现电流、回读总电流、回读估算复现电流、电流余量
- 一键填入控制面板

物理学约定: θ 为与 Z 轴的极角 (0°–180°)，φ 为 XY 平面内与 X 轴的方位角 (0°–360°)。

## 预设管理

内置预设:
- 零场
- 地磁补偿 (北京)
- 沿 X/Y/Z 轴 10μT

可自定义保存/加载任意磁场配置，预设存储在 `presets/` 目录。

## 安全特性

- 电流安全限值 0–5000 mA（负值请求会被阻止）
- 紧急停止按钮（一键关闭所有输出）
- 序列执行完自动归零
- 线程安全的电流缓存（`threading.Lock`）
- 可中断的延时机制（停止序列无需等待）

## 配置文件

`config.xml` 兼容原 `para.xml` 格式：

```xml
<Root>
  <Commports>
    <PortX Port="COM3" BaudRate="9600"/>
    <PortY Port="COM4" BaudRate="9600"/>
    <PortZ Port="COM5" BaudRate="9600"/>
  </Commports>
  <CoilConstant X="143.26" Y="141.77" Z="156.15"/>
  <ZeroOffset X="0.00000" Y="0.00000" Z="0.00000"/>
  <DataSaveDir>./data</DataSaveDir>
  <PollIntervalMs>500</PollIntervalMs>
</Root>
```

`PollIntervalMs` 为三轴电流轮询间隔，范围 100–5000 ms。修改后会重启已连接轴的轮询 worker，但不会改变输出状态、目标电流或命令队列。

## CSV 数据语义

手动记录和序列记录使用同一套字段语义：

- `*_target_field_nT`: 目标复现磁场
- `*_total_current_mA`: 电源回读总电流
- `*_estimated_recur_current_mA`: 由回读总电流减去零偏得到的估算复现电流
- `*_estimated_field_nT`: 由估算复现电流和线圈常数计算的磁场

当输出未开启或未锁定零场时，`estimated_*` 字段留空，表示当前无法从总电流可靠估算复现磁场。

## 依赖

- Python 3.9+
- PyQt5
- pyserial
