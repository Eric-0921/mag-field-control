# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

三轴 Helmholtz 线圈磁场控制软件。基于 Python/PyQt5，通过 RS-232 串口（9600 baud, 8N1）控制三台电源，驱动 X/Y/Z 三轴线圈产生精密磁场。逆向自原有 .NET `SimplePowerController.exe` 并扩展了序列自动化、向量场计算、数据记录等功能。

## Common Commands

```bash
# Run the application
python main.py

# Run tests (no hardware required — uses FakeSerial stubs)
python -m unittest tests.test_hardware_core

# Run a single test class
python -m unittest tests.test_hardware_core.MagnetCoilControllerTests

# Run a single test method
python -m unittest tests.test_hardware_core.FieldControllerTests.test_lock_zero_adds_reproduction_current_to_zero_offset

# Install dependencies
pip install -r requirements.txt   # PyQt5, pyserial, pyqtgraph, numpy
```

On macOS the project uses the `odmr-gui` conda environment (shared with `odmr-control`). On Windows, `run_win.bat` is the launch wrapper.

## Architecture

### Layer hierarchy

```
GUI (app/gui.py)  /  SequenceEngine (core/sequence_engine.py)
    ↓
FieldController (core/field_controller.py)  — unified facade for 3-axis control
    ↓
MagnetCoilController × 3 (instruments/magnet_coil.py)  — per-axis serial driver
    ↑
AxisPollWorker × 3 (workers/poll_worker.py)  — background polling + command queues
```

- **FieldController** is the single entry point for all hardware operations. GUI and SequenceEngine never talk to `MagnetCoilController` directly.
- Each axis has its own `queue.Queue`. `FieldController` enqueues commands; `AxisPollWorker` drains them during its polling loop. This keeps the UI thread responsive.
- `AxisPollWorker` lives in a `QThread` and emits `current_read` signals back to `FieldController`, which updates cached state and re-emits to the GUI.

### Key design invariants

- **Units**: UI and internal logic use **mA** for current and **nT** for magnetic field. Serial protocol uses **A**; conversion happens inside `MagnetCoilController`.
- **Zero-offset vs reproduction current**: `TotalCurrent = ZeroOffset + RecurCurrent` **only when zero-field is locked**. When unlocked, output stays at `ZeroOffset` regardless of requested `RecurCurrent`. This is critical for correct field estimation from readback.
- **Field estimation from readback** (`estimated_recur_current_mA`, `estimated_field_nT`) is only meaningful when output is ON **and** zero-field is locked. The tests enforce this (`test_unlocked_readback_does_not_estimate_field_from_zero_offset`).
- **Safety limits**: Current clamped to 0–5000 mA. Negative values are rejected at `FieldController` level without touching serial.
- **Thread-safe current cache**: `MagnetCoilController._cached_current` is protected by `threading.Lock` because `AxisPollWorker` writes it while GUI may read it.

### Config & persistence

- `config.xml` stores serial ports, coil constants, zero offsets, data save dir, and poll interval. Compatible with original `para.xml` format.
- `PollIntervalMs` range: 100–5000 ms. Changing it restarts connected axes' poll workers without altering output state.
- Presets are JSON files in `presets/`. `core/presets.py` manages them.
- CSV records use explicit columns: `*_target_field_nT`, `*_total_current_mA`, `*_estimated_recur_current_mA`, `*_estimated_field_nT`.

### Serial protocol (SCPI-style)

Commands end with `\n`:

| Command | Description |
|---------|-------------|
| `*IDN?` | Query device ID |
| `CURR {amp:.5f}` | Set total current in **A** |
| `MEAS:CURR?` | Read total current in **A** |
| `OUTP 0/1` | Disable/enable output |
| `VOLT {v:.0f}` | Set voltage limit |
| `SYST:REM` / `SYST:LOC` | Remote / local mode |

### Testing strategy

`tests/test_hardware_core.py` uses a pure-Python `FakeSerial` and a minimal `PyQt5.QtCore` stub (see `install_qtcore_stub`) so tests can run **without PyQt5 installed** and **without real hardware**. It validates:
- Unit conversions (mA ↔ A)
- Zero-offset lock/unlock arithmetic
- Clamp and rejection logic
- Config save/load round-trip
- CSV recorder semantics (empty string for unavailable estimates)
