from __future__ import annotations

import datetime
import logging
import math
import xml.etree.ElementTree as ET
from pathlib import Path
from typing import Dict, Optional

from PyQt5.QtCore import Qt, QTimer, QPointF
from PyQt5.QtGui import QDoubleValidator, QFont, QKeySequence, QPainter, QPen, QColor, QPolygonF
from PyQt5.QtWidgets import (
    QAction,
    QAbstractItemView,
    QApplication,
    QCheckBox,
    QComboBox,
    QDoubleSpinBox,
    QFileDialog,
    QGridLayout,
    QGroupBox,
    QHBoxLayout,
    QHeaderView,
    QInputDialog,
    QLabel,
    QLineEdit,
    QMainWindow,
    QMenu,
    QMenuBar,
    QMessageBox,
    QProgressBar,
    QPushButton,
    QScrollArea,
    QShortcut,
    QSizePolicy,
    QSlider,
    QSpinBox,
    QSplitter,
    QStackedWidget,
    QStatusBar,
    QTableWidget,
    QTableWidgetItem,
    QTextEdit,
    QToolBar,
    QTreeWidget,
    QTreeWidgetItem,
    QVBoxLayout,
    QWidget,
)

try:
    import serial
    import serial.tools.list_ports
except ImportError:
    serial = None  # type: ignore[assignment]

from app.config_io import DEFAULT_CONFIG_PATH, load_config, save_config
from app.keyboard_shortcuts import ACTION_SHORTCUTS, PAGE_SHORTCUTS, shortcut_for
from core.field_controller import AXES, FieldController
from core.presets import FieldPreset, PresetManager
from core.sequence_engine import FieldSequence, FieldStep, SequenceEngine
from core.vector_field import CartesianField, SphericalField, cartesian_to_spherical, spherical_to_cartesian
from data.recorder import MagnetFieldRecorder

# ---------------------------------------------------------------------------
# Siemens-style industrial stylesheet
# ---------------------------------------------------------------------------

SIEMENS_STYLE = """
    QMainWindow, QWidget {
        background-color: #f0f0f0;
        color: #1a1a1a;
        font-family: "Segoe UI", "Microsoft YaHei", "PingFang SC", sans-serif;
        font-size: 12px;
    }
    QMenuBar {
        background-color: #e8e8e8; border-bottom: 1px solid #c0c0c0;
        padding: 2px; color: #1a1a1a;
    }
    QMenuBar::item:selected { background-color: #cce4f7; }
    QMenu { background-color: #ffffff; border: 1px solid #c0c0c0; }
    QMenu::item:selected { background-color: #cce4f7; }
    QToolBar {
        background-color: #e8e8e8; border-bottom: 1px solid #c0c0c0;
        padding: 3px; spacing: 6px;
    }
    QToolBar QToolButton {
        padding: 4px 10px; border: 1px solid transparent; border-radius: 3px;
        color: #1a1a1a;
    }
    QToolBar QToolButton:hover { background-color: #cce4f7; border-color: #99c9e8; }
    QToolBar QToolButton:pressed { background-color: #99c9e8; }
    QTreeWidget {
        background-color: #ffffff; border: 1px solid #c0c0c0;
        outline: none; font-size: 13px;
    }
    QTreeWidget::item {
        padding: 8px 6px; border-bottom: 1px solid #e8e8e8;
    }
    QTreeWidget::item:selected { background-color: #cce4f7; color: #1a1a1a; }
    QTreeWidget::item:hover { background-color: #e5f0fb; }
    QGroupBox {
        font-weight: 600; border: 1px solid #c0c0c0; border-radius: 3px;
        margin-top: 14px; padding: 16px 12px 12px 12px;
        background-color: #ffffff; color: #1a1a1a;
    }
    QGroupBox::title {
        subcontrol-origin: margin; left: 12px; padding: 0 8px;
        color: #005c8a; background-color: #f0f0f0;
    }
    QLabel { color: #1a1a1a; }
    QLabel#sectionTitle {
        font-size: 15px; font-weight: 700; color: #005c8a;
        padding: 4px 0; border-bottom: 2px solid #0080c8;
    }
    QLabel#shortcutHint {
        color: #555; background-color: #eef5fa; border: 1px solid #c5d9e6;
        border-radius: 3px; padding: 5px 8px; font-size: 11px;
    }
    QLabel#axisData {
        font-family: Consolas, "Courier New", monospace;
        font-size: 16px; font-weight: 700; color: #005c8a;
        padding: 8px; border: 1px solid #c0c0c0; border-radius: 3px;
        background-color: #f8f8f8;
    }
    QLabel#statusLed {
        min-width: 14px; min-height: 14px; max-width: 14px; max-height: 14px;
        border-radius: 7px; border: 1px solid #999;
    }
    QLabel#statusLed[on="true"] { background-color: #00a651; border-color: #008a44; }
    QLabel#statusLed[on="false"] { background-color: #e04040; border-color: #c03030; }
    QPushButton {
        min-height: 28px; padding: 5px 14px; border-radius: 3px; font-weight: 600;
        border: 1px solid #b0b0b0; background-color: #e0e0e0; color: #1a1a1a;
    }
    QPushButton:hover { background-color: #d0d0d0; border-color: #999; }
    QPushButton:pressed { background-color: #c0c0c0; }
    QPushButton:disabled { background-color: #e8e8e8; color: #999; border-color: #d0d0d0; }
    QPushButton#primaryBtn {
        background-color: #0080c8; color: #ffffff; border: 1px solid #006ba0;
    }
    QPushButton#primaryBtn:hover { background-color: #0070b0; }
    QPushButton#primaryBtn:pressed { background-color: #005c8a; }
    QPushButton#primaryBtn[checkable="true"] {
        background-color: #b8b8b8; color: #2a2a2a; border: 1px solid #999;
    }
    QPushButton#primaryBtn[checkable="true"]:hover { background-color: #aaa; }
    QPushButton#primaryBtn[checkable="true"]:checked {
        background-color: #0080c8; color: #ffffff; border: 1px solid #006ba0;
    }
    QPushButton#primaryBtn[checkable="true"]:checked:hover { background-color: #0070b0; }
    QPushButton#dangerBtn {
        background-color: #e04040; color: #ffffff; border: 1px solid #c03030;
    }
    QPushButton#dangerBtn:hover { background-color: #d03030; }
    QPushButton#successBtn {
        background-color: #00a651; color: #ffffff; border: 1px solid #008a44;
    }
    QPushButton#successBtn:hover { background-color: #009040; }
    QPushButton#successBtn[checkable="true"] {
        background-color: #b8b8b8; color: #2a2a2a; border: 1px solid #999;
    }
    QPushButton#successBtn[checkable="true"]:hover { background-color: #aaa; }
    QPushButton#successBtn[checkable="true"]:checked {
        background-color: #00a651; color: #ffffff; border: 1px solid #008a44;
    }
    QPushButton#successBtn[checkable="true"]:checked:hover { background-color: #009040; }
    QLineEdit, QComboBox {
        padding: 5px 7px; border: 1px solid #b0b0b0; border-radius: 3px;
        background-color: #ffffff; color: #1a1a1a;
        selection-background-color: #0080c8; selection-color: #ffffff;
    }
    QLineEdit:focus, QComboBox:focus { border: 1px solid #0080c8; }
    QLineEdit:read-only { background-color: #f0f0f0; color: #555; }
    QCheckBox { spacing: 8px; color: #1a1a1a; }
    QCheckBox::indicator {
        width: 16px; height: 16px; border: 1px solid #888;
        border-radius: 3px; background-color: #ffffff;
    }
    QCheckBox::indicator:checked { background-color: #0080c8; border-color: #006ba0; }
    QTableWidget {
        background-color: #ffffff; alternate-background-color: #f5f5f5;
        gridline-color: #d0d0d0; border: 1px solid #c0c0c0;
    }
    QHeaderView::section {
        background-color: #e0e0e0; color: #1a1a1a; padding: 6px;
        border: 1px solid #c0c0c0; font-weight: 600;
    }
    QTextEdit {
        font-family: Consolas, "Courier New", monospace; font-size: 11px;
        background-color: #ffffff; border: 1px solid #c0c0c0; color: #1a1a1a;
    }
    QProgressBar {
        border: 1px solid #c0c0c0; border-radius: 3px; text-align: center;
        background-color: #e8e8e8; min-height: 22px; color: #1a1a1a;
    }
    QProgressBar::chunk { background-color: #0080c8; border-radius: 2px; }
    QStatusBar {
        background-color: #e0e0e0; border-top: 1px solid #c0c0c0;
        color: #1a1a1a; font-size: 12px;
    }
    QStatusBar QLabel { padding: 0 12px; }
"""


# ---------------------------------------------------------------------------
# Vector field visualization widget
# ---------------------------------------------------------------------------

class VectorFieldVizWidget(QWidget):
    """3-axis field projection for target and current-estimated vectors."""

    def __init__(self, parent: Optional[QWidget] = None) -> None:
        super().__init__(parent)
        self._target = {"X": 0.0, "Y": 0.0, "Z": 0.0}
        self._estimated: Optional[Dict[str, float]] = None
        self.setMinimumSize(360, 360)
        self.setSizePolicy(QSizePolicy.Expanding, QSizePolicy.Expanding)

    def set_field(self, bx: float, by: float, bz: float) -> None:
        self.set_fields({"X": bx, "Y": by, "Z": bz}, None)

    def set_fields(self, target: Dict[str, float], estimated: Optional[Dict[str, float]] = None) -> None:
        self._target = {axis: float(target.get(axis, 0.0)) for axis in AXES}
        if estimated is None:
            self._estimated = None
        else:
            self._estimated = {axis: float(estimated.get(axis, 0.0)) for axis in AXES}
        self.update()

    def paintEvent(self, _event) -> None:  # type: ignore[override]
        painter = QPainter(self)
        painter.setRenderHint(QPainter.Antialiasing)

        w = self.width()
        h = self.height()

        # background
        painter.fillRect(self.rect(), QColor("#f8f8f8"))

        left_margin = 44
        right_margin = 16
        top_margin = 34
        row_h = max(92, (h - top_margin - 40) // 3)
        cx = (left_margin + w - right_margin) // 2
        scale = min((w - left_margin - right_margin) * 0.34, row_h * 0.34)
        views = [
            ("XY Plane", top_margin + row_h * 0 + row_h // 2, "X", "Y"),
            ("XZ Plane", top_margin + row_h * 1 + row_h // 2, "X", "Z"),
            ("YZ Plane", top_margin + row_h * 2 + row_h // 2, "Y", "Z"),
        ]

        axis_pen = QPen(QColor("#c0c0c0"), 1)
        target_pen = QPen(QColor("#0080c8"), 2.5)
        estimated_pen = QPen(QColor("#00a651"), 2.5)
        components = [abs(v) for v in self._target.values()]
        if self._estimated is not None:
            components.extend(abs(v) for v in self._estimated.values())
        max_component = max(1.0, *components)

        painter.setFont(QFont("Segoe UI", 9))
        fm = painter.fontMetrics()
        painter.setPen(QColor("#0080c8"))
        target_text = "目标场 / Target"
        painter.drawText(12, 18, target_text)
        painter.setPen(QColor("#00a651"))
        est_x = 12 + fm.horizontalAdvance(target_text) + 20
        painter.drawText(est_x, 18, "回读估算 / Estimated")

        for label, vcy, ax_name, ay_name in views:
            # axes
            painter.setPen(axis_pen)
            painter.drawLine(cx - int(scale), vcy, cx + int(scale), vcy)
            painter.drawLine(cx, vcy - int(scale), cx, vcy + int(scale))

            # axis labels
            painter.setFont(QFont("Segoe UI", 9))
            painter.setPen(QColor("#555"))
            painter.drawText(cx + int(scale) + 4, vcy + 4, ax_name)
            painter.drawText(cx + 4, vcy - int(scale) - 4, ay_name)
            painter.drawText(8, vcy - int(scale) + 14, label)

            self._draw_projection_arrow(
                painter, cx, vcy, scale, max_component,
                self._target[ax_name], self._target[ay_name], target_pen, QColor("#0080c8")
            )
            if self._estimated is not None:
                self._draw_projection_arrow(
                    painter, cx, vcy, scale, max_component,
                    self._estimated[ax_name], self._estimated[ay_name], estimated_pen, QColor("#00a651")
                )

        painter.end()

    def _draw_projection_arrow(
        self,
        painter: QPainter,
        cx: int,
        cy: int,
        scale: float,
        max_component: float,
        ax_val: float,
        ay_val: float,
        pen: QPen,
        color: QColor,
    ) -> None:
        B = math.sqrt(ax_val ** 2 + ay_val ** 2)
        if B <= 0:
            return
        ex = cx + int((ax_val / max_component) * scale)
        ey = cy - int((ay_val / max_component) * scale)
        painter.setPen(pen)
        painter.drawLine(cx, cy, ex, ey)

        angle = math.atan2(-(ey - cy), ex - cx)
        hl = 9
        ha = 0.42
        x1 = ex - hl * math.cos(angle - ha)
        y1 = ey + hl * math.sin(angle - ha)
        x2 = ex - hl * math.cos(angle + ha)
        y2 = ey + hl * math.sin(angle + ha)
        painter.setBrush(color)
        painter.drawPolygon(QPolygonF([QPointF(ex, ey), QPointF(x1, y1), QPointF(x2, y2)]))


# ---------------------------------------------------------------------------
# Main Window
# ---------------------------------------------------------------------------

class MagnetFieldControlGUI(QMainWindow):

    def __init__(self) -> None:
        super().__init__()
        self.setWindowTitle("磁场控制系统 / Mag Field Control v2")
        self.setMinimumSize(1100, 720)

        # config
        self._cfg = load_config()

        # core
        self._fc = FieldController(self)
        self._fc.set_poll_interval_ms(int(self._cfg.get("poll_interval_ms", 500)))
        self._fc.set_serial_log_callback(self._on_serial_raw)
        self._seq_engine = SequenceEngine(self._fc, self)
        self._recorder = MagnetFieldRecorder()
        self._preset_mgr = PresetManager()
        self._recording = False
        self._record_count = 0

        # error logger
        self._setup_error_logger()

        # apply config to controllers
        for a in AXES:
            self._fc.set_coil_constant(a, self._cfg["coil_constant"][a])  # type: ignore[index]
            self._fc.set_zero_offset(a, self._cfg["zero_offset"][a])  # type: ignore[index]

        # connect signals
        self._fc.current_changed.connect(self._on_current_changed)
        self._fc.connection_changed.connect(self._on_connection_changed)
        self._fc.error_occurred.connect(self._on_error)
        self._fc.log_requested.connect(self._log)
        self._seq_engine.step_started.connect(self._on_seq_step_started)
        self._seq_engine.sequence_finished.connect(self._on_seq_finished)
        self._seq_engine.progress.connect(self._on_seq_progress)
        self._seq_engine.error_occurred.connect(lambda m: self._log(f"[序列] 错误 / Sequence error: {m}"))

        # build UI
        self.setStyleSheet(SIEMENS_STYLE)
        self._build_menu()
        self._build_toolbar()
        self._build_central()
        self._build_statusbar()

        # recording timer
        self._record_timer = QTimer(self)
        self._record_timer.timeout.connect(self._on_record_tick)

        self._setup_keyboard_shortcuts()

    # -----------------------------------------------------------------------
    # Menu bar
    # -----------------------------------------------------------------------

    def _build_menu(self) -> None:
        menubar = self.menuBar()

        file_menu = menubar.addMenu("文件 / File (&F)")
        act_save_cfg = QAction("保存配置 / Save Config", self)
        act_save_cfg.setShortcut(QKeySequence(shortcut_for("save_config")))
        act_save_cfg.triggered.connect(self._save_config)
        file_menu.addAction(act_save_cfg)
        file_menu.addSeparator()
        act_quit = QAction("退出 / Quit (&Q)", self)
        act_quit.triggered.connect(self.close)
        file_menu.addAction(act_quit)

        conn_menu = menubar.addMenu("连接 / Connection (&C)")
        act_scan = QAction("扫描串口 / Scan Ports", self)
        act_scan.setShortcut(QKeySequence(shortcut_for("scan_ports")))
        act_scan.triggered.connect(self._scan_ports)
        conn_menu.addAction(act_scan)
        conn_menu.addSeparator()
        act_conn_all = QAction("全部连接 / Connect All", self)
        act_conn_all.setShortcut(QKeySequence(shortcut_for("connect_all")))
        act_conn_all.triggered.connect(self._confirm_connect_all)
        conn_menu.addAction(act_conn_all)
        act_disconn_all = QAction("全部断开 / Disconnect All", self)
        act_disconn_all.setShortcut(QKeySequence(shortcut_for("disconnect_all")))
        act_disconn_all.triggered.connect(self._confirm_disconnect_all)
        conn_menu.addAction(act_disconn_all)

        seq_menu = menubar.addMenu("序列 / Sequence (&S)")
        act_start_seq = QAction("启动序列 / Start Sequence", self)
        act_start_seq.setShortcut(QKeySequence(shortcut_for("seq_start")))
        act_start_seq.triggered.connect(self._confirm_seq_start)
        seq_menu.addAction(act_start_seq)
        act_stop_seq = QAction("停止序列 / Stop Sequence", self)
        act_stop_seq.setShortcut(QKeySequence(shortcut_for("seq_stop")))
        act_stop_seq.triggered.connect(self._seq_stop)
        seq_menu.addAction(act_stop_seq)
        seq_menu.addSeparator()
        act_load_seq = QAction("加载序列 / Load...", self)
        act_load_seq.triggered.connect(self._load_sequence_file)
        seq_menu.addAction(act_load_seq)
        act_save_seq = QAction("保存序列 / Save...", self)
        act_save_seq.triggered.connect(self._save_sequence_file)
        seq_menu.addAction(act_save_seq)

    # -----------------------------------------------------------------------
    # Toolbar
    # -----------------------------------------------------------------------

    def _build_toolbar(self) -> None:
        tb = QToolBar("工具栏 / Toolbar")
        tb.setMovable(False)
        self.addToolBar(tb)

        scan_btn = QPushButton("扫描 / Scan")
        scan_btn.setToolTip(f"扫描串口 / Scan Ports ({shortcut_for('scan_ports')})")
        scan_btn.clicked.connect(self._scan_ports)
        tb.addWidget(scan_btn)

        conn_all_btn = QPushButton("连接 / Connect")
        conn_all_btn.setObjectName("primaryBtn")
        conn_all_btn.setToolTip(f"全部连接 / Connect All ({shortcut_for('connect_all')})")
        conn_all_btn.clicked.connect(self._connect_all)
        tb.addWidget(conn_all_btn)

        disconn_all_btn = QPushButton("断开 / Disconnect")
        disconn_all_btn.setToolTip(f"全部断开 / Disconnect All ({shortcut_for('disconnect_all')})")
        disconn_all_btn.clicked.connect(self._disconnect_all)
        tb.addWidget(disconn_all_btn)

        tb.addSeparator()

        estop_btn = QPushButton("急停 / E-Stop")
        estop_btn.setObjectName("dangerBtn")
        estop_btn.setToolTip(f"紧急停止 / Emergency Stop ({shortcut_for('estop')})")
        estop_btn.clicked.connect(self._emergency_stop)
        tb.addWidget(estop_btn)

        tb.addSeparator()

        check_btn = QPushButton("自检 / Self-Test")
        check_btn.clicked.connect(self._check_hardware)
        tb.addWidget(check_btn)

        tb.addSeparator()

        export_btn = QPushButton("导出 / Export")
        export_btn.setToolTip(f"导出诊断包 / Export Debug Package ({shortcut_for('debug_export')})")
        export_btn.clicked.connect(self._export_debug_package)
        tb.addWidget(export_btn)

    # -----------------------------------------------------------------------
    # Central: left nav tree + right stacked pages
    # -----------------------------------------------------------------------

    def _build_central(self) -> None:
        splitter = QSplitter(Qt.Horizontal)

        # left: navigation tree
        self._nav = QTreeWidget()
        self._nav.setHeaderHidden(True)
        self._nav.setMinimumWidth(200)
        self._nav.setMaximumWidth(260)
        nav_items = [
            ("连接配置 / Connection", 0),
            ("手动控制 / Manual Control", 1),
            ("向量场 / Vector Field", 2),
            ("序列自动化 / Sequence", 3),
            ("参数设置 / Settings", 4),
            ("数据记录 / Data Log", 5),
            ("日志 / Log", 6),
            ("串口日志 / Serial Log", 7),
        ]
        for label, idx in nav_items:
            item = QTreeWidgetItem([label])
            item.setData(0, Qt.UserRole, idx)
            self._nav.addTopLevelItem(item)
        self._nav.currentItemChanged.connect(self._on_nav_changed)
        splitter.addWidget(self._nav)

        # right: stacked pages
        self._stack = QStackedWidget()
        self._stack.addWidget(self._build_connection_page())
        self._stack.addWidget(self._build_manual_page())
        self._stack.addWidget(self._build_vector_field_page())
        self._stack.addWidget(self._build_sequence_page())
        self._stack.addWidget(self._build_settings_page())
        self._stack.addWidget(self._build_record_page())
        self._stack.addWidget(self._build_log_page())
        self._stack.addWidget(self._build_serial_log_page())
        splitter.addWidget(self._stack)

        splitter.setStretchFactor(0, 0)
        splitter.setStretchFactor(1, 1)
        self.setCentralWidget(splitter)

        # select first item
        self._nav.setCurrentItem(self._nav.topLevelItem(0))

    def _on_nav_changed(self, current, _previous) -> None:
        if current is not None:
            idx = current.data(0, Qt.UserRole)
            self._stack.setCurrentIndex(idx)

    # -----------------------------------------------------------------------
    # Status bar
    # -----------------------------------------------------------------------

    def _build_statusbar(self) -> None:
        sb = QStatusBar()
        self.setStatusBar(sb)

        self._status_current: Dict[str, QLabel] = {}
        for axis in AXES:
            lbl = QLabel(f"{axis}: 总 --- mA / 复现 --- mA / B --- nT")
            lbl.setMinimumWidth(260)
            sb.addWidget(lbl)
            self._status_current[axis] = lbl

        self._status_conn = QLabel("连接 / Connected: 0/3")
        sb.addPermanentWidget(self._status_conn)

        self._status_seq = QLabel("序列 / Sequence: 空闲 / Idle")
        sb.addPermanentWidget(self._status_seq)

        self._status_rec = QLabel("记录 / Record: 关 / Off")
        sb.addPermanentWidget(self._status_rec)

        self._status_keyboard = QLabel("键盘 / Keyboard: Ready")
        sb.addPermanentWidget(self._status_keyboard)

    def _make_shortcut_hint(self, text: str) -> QLabel:
        hint = QLabel(text)
        hint.setObjectName("shortcutHint")
        hint.setWordWrap(True)
        return hint

    def _set_keyboard_status(self, text: str) -> None:
        if hasattr(self, "_status_keyboard"):
            self._status_keyboard.setText(text)

    def _setup_keyboard_shortcuts(self) -> None:
        self._shortcuts = []
        for spec in PAGE_SHORTCUTS:
            shortcut = QShortcut(QKeySequence(spec.keys), self)
            shortcut.activated.connect(lambda idx=spec.page_index, label=spec.label: self._switch_page_by_shortcut(idx, label))
            self._shortcuts.append(shortcut)

        action_map = {
            "auto_detect": self._auto_detect_devices,
            "estop": self._emergency_stop,
            "debug_export": self._export_debug_package,
            "clear_log": self._clear_current_log,
            "submit_page": self._submit_current_page,
            "seq_add_step": self._seq_add_step_from_keyboard,
            "seq_delete_step": self._seq_del_step_from_keyboard,
            "seq_move_up": self._seq_move_up_from_keyboard,
            "seq_move_down": self._seq_move_down_from_keyboard,
        }
        for spec in ACTION_SHORTCUTS:
            if spec.action_id in {
                "scan_ports", "save_config", "connect_all", "disconnect_all", "seq_start", "seq_stop"
            }:
                continue
            shortcut = QShortcut(QKeySequence(spec.keys), self)
            shortcut.activated.connect(action_map[spec.action_id])
            self._shortcuts.append(shortcut)

    def _switch_page_by_shortcut(self, idx: Optional[int], label: str) -> None:
        if idx is None:
            return
        item = self._nav.topLevelItem(idx)
        if item is not None:
            self._nav.setCurrentItem(item)
        self._stack.setCurrentIndex(idx)
        self._set_keyboard_status(f"页面 / Page: {label}")

    def _confirm_action(self, title: str, message: str) -> bool:
        return QMessageBox.question(
            self,
            title,
            message,
            QMessageBox.Yes | QMessageBox.No,
            QMessageBox.No,
        ) == QMessageBox.Yes

    def _confirm_connect_all(self) -> None:
        if self._confirm_action(
            "确认全部连接 / Confirm Connect All",
            "将按当前串口映射连接所有未连接轴。\nConnect all disconnected axes using the current port mapping?",
        ):
            self._connect_all()
            self._set_keyboard_status("快捷键 / Shortcut: Connect All")

    def _confirm_disconnect_all(self) -> None:
        if self._confirm_action(
            "确认全部断开 / Confirm Disconnect All",
            "全部断开会关闭输出并释放串口。\nDisconnect all axes and release serial ports?",
        ):
            self._disconnect_all()
            self._set_keyboard_status("快捷键 / Shortcut: Disconnect All")

    def _confirm_seq_start(self) -> None:
        if self._confirm_action(
            "确认启动序列 / Confirm Start Sequence",
            "序列会按表格步骤改变磁场输出。\nStart the sequence and change magnetic field output?",
        ):
            self._seq_start()
            self._set_keyboard_status("快捷键 / Shortcut: Start Sequence")

    def _submit_current_page(self) -> None:
        idx = self._stack.currentIndex()
        if idx == 1:
            self._submit_all_manual_targets()
        elif idx == 2:
            self._vf_fill_to_manual()
            self._set_keyboard_status("向量场已填入手动页 / Vector field applied")
        elif idx == 4:
            self._save_config()
            self._set_keyboard_status("配置已保存 / Config saved")
        else:
            self._set_keyboard_status("当前页没有成组提交动作 / No page-level submit here")

    def _clear_current_log(self) -> None:
        idx = self._stack.currentIndex()
        if idx == 6 and hasattr(self, "_log_text"):
            self._log_text.clear()
            self._set_keyboard_status("系统日志已清空 / System log cleared")
        elif idx == 7 and hasattr(self, "_serial_log_text"):
            self._serial_log_text.clear()
            self._set_keyboard_status("串口日志已清空 / Serial log cleared")

    def _seq_add_step_from_keyboard(self) -> None:
        if self._stack.currentIndex() == 3:
            self._seq_add_step()
            self._set_keyboard_status("序列步骤已添加 / Sequence step added")

    def _seq_del_step_from_keyboard(self) -> None:
        if self._stack.currentIndex() == 3:
            self._seq_del_step()
            self._set_keyboard_status("序列步骤已删除 / Sequence step deleted")

    def _seq_move_up_from_keyboard(self) -> None:
        if self._stack.currentIndex() == 3:
            self._seq_move_up()
            self._set_keyboard_status("序列步骤已上移 / Sequence step moved up")

    def _seq_move_down_from_keyboard(self) -> None:
        if self._stack.currentIndex() == 3:
            self._seq_move_down()
            self._set_keyboard_status("序列步骤已下移 / Sequence step moved down")

    # -----------------------------------------------------------------------
    # Page 1: Connection
    # -----------------------------------------------------------------------

    def _build_connection_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("连接配置 / Connection")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)
        layout.addWidget(self._make_shortcut_hint(
            "F5: 扫描串口 / Scan | Ctrl+D: 自动检测 / Auto Detect | "
            "Ctrl+Alt+C: 全部连接 / Connect All | Ctrl+Alt+E: 急停 / E-Stop"
        ))

        group = QGroupBox("设备连接 / Device Connection")
        grid = QGridLayout(group)

        headers = ["轴 / Axis", "串口 / Port", "波特率 / Baud", "状态 / Status", ""]
        for col, h in enumerate(headers):
            grid.addWidget(QLabel(h), 0, col)

        self._conn_widgets: Dict[str, dict] = {}
        for row, axis in enumerate(AXES, start=1):
            lbl = QLabel(axis)
            lbl.setAlignment(Qt.AlignCenter)
            lbl.setFont(QFont("Segoe UI", 14, QFont.Bold))
            grid.addWidget(lbl, row, 0)

            port_combo = QComboBox()
            port_combo.setEditable(True)
            port_combo.setMinimumWidth(160)
            grid.addWidget(port_combo, row, 1)

            baud_combo = QComboBox()
            baud_combo.addItems(["9600", "19200", "38400", "57600", "115200"])
            baud_combo.setCurrentText(str(self._cfg["baudrate"]))
            grid.addWidget(baud_combo, row, 2)

            led = QLabel()
            led.setObjectName("statusLed")
            led.setProperty("on", "false")
            grid.addWidget(led, row, 3, alignment=Qt.AlignCenter)

            btn = QPushButton("连接\nConnect")
            btn.setObjectName("primaryBtn")
            btn.setToolTip("连接或断开当前轴 / Connect or disconnect this axis")
            btn.clicked.connect(lambda _, a=axis: self._toggle_connect(a))
            grid.addWidget(btn, row, 4)

            self._conn_widgets[axis] = {
                "port": port_combo, "baud": baud_combo, "led": led, "btn": btn,
            }

        layout.addWidget(group)

        scan_btn = QPushButton("扫描串口\nScan Ports")
        scan_btn.setToolTip(f"扫描串口 / Scan Ports ({shortcut_for('scan_ports')})")
        scan_btn.clicked.connect(self._scan_ports)
        layout.addWidget(scan_btn)

        detect_btn = QPushButton("自动检测设备\nAuto Detect Devices")
        detect_btn.setObjectName("primaryBtn")
        detect_btn.setToolTip(f"自动检测设备 / Auto Detect Devices ({shortcut_for('auto_detect')})")
        detect_btn.clicked.connect(self._auto_detect_devices)
        layout.addWidget(detect_btn)

        # status summary
        status_group = QGroupBox("状态总览 / Status Summary")
        status_layout = QHBoxLayout(status_group)
        self._status_labels: Dict[str, QLabel] = {}
        for axis in AXES:
            pill = QLabel(f"{axis}: 未连接 / Disconnected")
            pill.setAlignment(Qt.AlignCenter)
            pill.setStyleSheet(
                "padding: 10px; border-radius: 3px; font-weight: 700;"
                "background-color: #e8e8e8; border: 1px solid #c0c0c0;"
            )
            status_layout.addWidget(pill)
            self._status_labels[axis] = pill
        layout.addWidget(status_group)

        layout.addStretch()
        return page

    # -----------------------------------------------------------------------
    # Page 2: Manual control (workflow: zero → output → lock → set field)
    # -----------------------------------------------------------------------

    def _build_manual_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("手动控制 / Manual Control")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)
        layout.addWidget(self._make_shortcut_hint(
            "Enter: 提交当前输入 / Submit current field | Ctrl+Enter: 提交三轴目标 / Submit XYZ | "
            "Ctrl+Alt+E: 急停 / E-Stop"
        ))

        # -- Step 1: Zero calibration
        zero_group = QGroupBox("步骤1: 零场校准 / Step 1: Zero Calibration")
        zg = QGridLayout(zero_group)
        self._zero_widgets: Dict[str, dict] = {}
        # Per-axis: zero offset input + output toggle + lock zero toggle
        for row, axis in enumerate(AXES):
            zg.addWidget(QLabel(f"{axis}轴 零偏电流\nZero Offset:"), row, 0)
            zero_edit = QLineEdit(f"{self._cfg['zero_offset'][axis]:.5f}")  # type: ignore[index]
            zero_edit.setValidator(QDoubleValidator(-99999, 99999, 5))
            zero_edit.setMaximumWidth(140)
            zero_edit.setToolTip("Enter: 设置当前轴零偏 / Set this axis zero offset")
            zero_edit.returnPressed.connect(lambda a=axis: self._submit_zero_from_keyboard(a))
            zg.addWidget(zero_edit, row, 1)
            zg.addWidget(QLabel("mA"), row, 2)
            set_btn = QPushButton("设置 / Set")
            set_btn.setToolTip("设置当前轴零偏 / Set this axis zero offset (Enter in field)")
            set_btn.clicked.connect(lambda _, a=axis: self._on_set_zero(a))
            zg.addWidget(set_btn, row, 3)

            out_btn = QPushButton("输出\nOutput ON")
            out_btn.setObjectName("successBtn")
            out_btn.setCheckable(True)
            out_btn.setToolTip("切换当前轴输出 / Toggle this axis output")
            out_btn.setMinimumWidth(90)
            out_btn.toggled.connect(lambda checked, a=axis: self._toggle_axis_output(a, checked))
            zg.addWidget(out_btn, row, 4)

            lock_btn = QPushButton("锁定零场\nLock Zero")
            lock_btn.setObjectName("primaryBtn")
            lock_btn.setCheckable(True)
            lock_btn.setToolTip("切换当前轴零场锁定 / Toggle this axis zero lock")
            lock_btn.setMinimumWidth(90)
            lock_btn.toggled.connect(lambda checked, a=axis: self._toggle_axis_lock_zero(a, checked))
            zg.addWidget(lock_btn, row, 5)

            led = QLabel()
            led.setObjectName("statusLed")
            led.setProperty("on", "false")
            zg.addWidget(led, row, 6)

            self._zero_widgets[axis] = {"edit": zero_edit, "out_btn": out_btn, "lock_btn": lock_btn, "led": led}

        # Global control buttons
        ctrl_row = QHBoxLayout()

        self._out_all_btn = QPushButton("开启全部输出\nAll Output ON")
        self._out_all_btn.setObjectName("successBtn")
        self._out_all_btn.setCheckable(True)
        self._out_all_btn.setToolTip("开启/关闭全部已连接轴输出 / Toggle all connected outputs")
        self._out_all_btn.toggled.connect(self._all_output_toggle)
        ctrl_row.addWidget(self._out_all_btn)

        self._lock_all_btn = QPushButton("锁定全部零场\nLock All Zero")
        self._lock_all_btn.setObjectName("primaryBtn")
        self._lock_all_btn.setCheckable(True)
        self._lock_all_btn.setToolTip("锁定/解锁全部零场 / Toggle all zero locks")
        self._lock_all_btn.toggled.connect(self._all_lock_zero)
        ctrl_row.addWidget(self._lock_all_btn)

        zero_field_btn = QPushButton("零场 / Zero")
        zero_field_btn.setToolTip("将已连接轴目标磁场设为 0 / Set connected axes to zero field")
        zero_field_btn.clicked.connect(self._set_all_zero_field)
        ctrl_row.addWidget(zero_field_btn)

        ctrl_row.addStretch()

        zg.addLayout(ctrl_row, len(AXES), 0, 1, 7)
        layout.addWidget(zero_group)

        # -- Step 2: Set field
        field_group = QGroupBox("步骤2: 复现磁场 / Step 2: Reproduce Field")
        fg = QGridLayout(field_group)
        # Column headers
        fg.addWidget(QLabel(""), 0, 0)  # spacer
        fg.addWidget(QLabel("零偏电流\nOffset (mA)"), 0, 1)
        fg.addWidget(QLabel("目标磁场\nTarget (nT)"), 0, 2)
        fg.addWidget(QLabel("复现电流\nRecur (mA)"), 0, 3)
        fg.addWidget(QLabel("复现回读\nEst.Recur (mA)"), 0, 4)
        fg.addWidget(QLabel("总电流回读\nTotal (mA)"), 0, 5)
        fg.addWidget(QLabel("估算磁场\nEst.Field (nT)"), 0, 6)
        fg.addWidget(QLabel(""), 0, 7)

        self._field_widgets: Dict[str, dict] = {}
        for row, axis in enumerate(AXES, start=1):
            fg.addWidget(QLabel(f"{axis}轴:"), row, 0)

            # Zero offset display (read-only)
            zero_lbl = QLabel("---")
            zero_lbl.setObjectName("axisData")
            zero_lbl.setMinimumWidth(100)
            fg.addWidget(zero_lbl, row, 1)

            mag_edit = QLineEdit("0.00")
            mag_edit.setValidator(QDoubleValidator(-9999999, 9999999, 2))
            mag_edit.setMaximumWidth(120)
            mag_edit.setToolTip("Enter: 设置当前轴目标磁场 / Set this axis target field")
            mag_edit.textChanged.connect(self._update_negative_field_warning)
            mag_edit.returnPressed.connect(lambda a=axis: self._submit_field_from_keyboard(a))
            fg.addWidget(mag_edit, row, 2)

            curr_edit = QLineEdit("0.00000")
            curr_edit.setValidator(QDoubleValidator(-99999, 99999, 5))
            curr_edit.setMaximumWidth(120)
            curr_edit.setToolTip("Enter: 设置当前轴复现电流 / Set this axis reproduction current")
            curr_edit.returnPressed.connect(lambda a=axis: self._submit_current_from_keyboard(a))
            fg.addWidget(curr_edit, row, 3)

            est_recur_lbl = QLabel("---")
            est_recur_lbl.setObjectName("axisData")
            est_recur_lbl.setMinimumWidth(100)
            fg.addWidget(est_recur_lbl, row, 4)

            meas_lbl = QLabel("---")
            meas_lbl.setObjectName("axisData")
            meas_lbl.setMinimumWidth(120)
            fg.addWidget(meas_lbl, row, 5)

            est_lbl = QLabel("---")
            est_lbl.setObjectName("axisData")
            est_lbl.setMinimumWidth(120)
            fg.addWidget(est_lbl, row, 6)

            set_btn = QPushButton("设置 / Set")
            set_btn.setObjectName("primaryBtn")
            set_btn.setToolTip("设置当前轴目标磁场 / Set this axis target field (Enter in Target)")
            set_btn.clicked.connect(lambda _, a=axis: self._on_set_field(a))
            fg.addWidget(set_btn, row, 7)

            self._field_widgets[axis] = {
                "zero": zero_lbl, "mag": mag_edit, "curr": curr_edit,
                "est_recur": est_recur_lbl, "meas": meas_lbl, "est": est_lbl,
            }

        # Column stretch: data columns get more space than labels/buttons
        fg.setColumnStretch(0, 0)  # axis label
        fg.setColumnStretch(1, 2)  # zero offset
        fg.setColumnStretch(2, 2)  # target field
        fg.setColumnStretch(3, 2)  # recur current
        fg.setColumnStretch(4, 2)  # est. recur
        fg.setColumnStretch(5, 3)  # total readback
        fg.setColumnStretch(6, 3)  # est. field
        fg.setColumnStretch(7, 0)  # set button
        field_group.setMinimumHeight(280)

        # coil constants display
        cc_row = QHBoxLayout()
        cc_row.addWidget(QLabel("线圈常数 / Coil Const:  "))
        for axis in AXES:
            cc = self._cfg["coil_constant"][axis]  # type: ignore[index]
            cc_row.addWidget(QLabel(f"{axis}={cc:.2f} nT/mA"))
        cc_row.addStretch()
        fg.addLayout(cc_row, len(AXES) + 1, 0, 1, 8)

        self._negative_field_warning = QLabel("")
        self._negative_field_warning.setStyleSheet("color: #b00020; font-weight: 700; padding: 4px 0;")
        self._negative_field_warning.setWordWrap(True)
        fg.addWidget(self._negative_field_warning, len(AXES) + 2, 0, 1, 8)

        layout.addWidget(field_group)

        # -- Presets
        preset_group = QGroupBox("快捷操作 / Presets")
        pg = QHBoxLayout(preset_group)
        pg.addWidget(QLabel("预设 / Preset:"))
        self._preset_combo = QComboBox()
        self._preset_combo.setMinimumWidth(180)
        self._refresh_presets()
        pg.addWidget(self._preset_combo)

        load_preset_btn = QPushButton("加载 / Load")
        load_preset_btn.setObjectName("primaryBtn")
        load_preset_btn.clicked.connect(self._load_preset)
        pg.addWidget(load_preset_btn)

        save_preset_btn = QPushButton("保存 / Save")
        save_preset_btn.clicked.connect(self._save_preset)
        pg.addWidget(save_preset_btn)

        del_preset_btn = QPushButton("删除 / Del")
        del_preset_btn.clicked.connect(self._delete_preset)
        pg.addWidget(del_preset_btn)

        pg.addStretch()

        layout.addWidget(preset_group)

        layout.addStretch()
        self._setup_manual_tab_order()
        scroll = QScrollArea()
        scroll.setWidgetResizable(True)
        scroll.setFrameShape(QScrollArea.NoFrame)
        scroll.setWidget(page)
        return scroll

    # -----------------------------------------------------------------------
    # Page 3: Sequence automation
    # -----------------------------------------------------------------------

    def _build_sequence_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("序列自动化 / Sequence Automation")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)
        layout.addWidget(self._make_shortcut_hint(
            "Ctrl+N: 添加 / Add | Delete: 删除 / Delete | Ctrl+Up/Down: 移动 / Move | "
            "Ctrl+Alt+R: 启动 / Start | Ctrl+Alt+T: 停止 / Stop"
        ))

        # sequence table
        self._seq_table = QTableWidget(0, 8)
        self._seq_table.setHorizontalHeaderLabels([
            "步骤名\nStep", "X (nT)", "Y (nT)", "Z (nT)",
            "保持/s\nHold", "建立/s\nSettle", "触发\nTrigger", "延时/s\nDelay"
        ])
        self._seq_table.horizontalHeader().setSectionResizeMode(QHeaderView.Stretch)
        layout.addWidget(self._seq_table)

        # edit buttons
        edit_row = QHBoxLayout()
        add_btn = QPushButton("添加 / Add")
        add_btn.setToolTip(f"添加步骤 / Add Step ({shortcut_for('seq_add_step')})")
        add_btn.clicked.connect(self._seq_add_step)
        edit_row.addWidget(add_btn)
        del_btn = QPushButton("删除 / Del")
        del_btn.setToolTip(f"删除选中步骤 / Delete Selected Step ({shortcut_for('seq_delete_step')})")
        del_btn.clicked.connect(self._seq_del_step)
        edit_row.addWidget(del_btn)
        up_btn = QPushButton("上移 / Up")
        up_btn.setToolTip(f"上移选中步骤 / Move Step Up ({shortcut_for('seq_move_up')})")
        up_btn.clicked.connect(self._seq_move_up)
        edit_row.addWidget(up_btn)
        down_btn = QPushButton("下移 / Down")
        down_btn.setToolTip(f"下移选中步骤 / Move Step Down ({shortcut_for('seq_move_down')})")
        down_btn.clicked.connect(self._seq_move_down)
        edit_row.addWidget(down_btn)
        edit_row.addStretch()

        # loop settings
        edit_row.addWidget(QLabel("循环次数 / Loops:"))
        self._seq_loop_count = QComboBox()
        self._seq_loop_count.addItems(["1", "2", "3", "5", "10", "无限"])
        self._seq_loop_count.setCurrentText("1")
        self._seq_loop_count.setMaximumWidth(80)
        edit_row.addWidget(self._seq_loop_count)

        edit_row.addWidget(QLabel("循环间隔 / Loop Delay (s):"))
        self._seq_loop_delay = QLineEdit("0")
        self._seq_loop_delay.setMaximumWidth(60)
        self._seq_loop_delay.setToolTip("Enter: 确认循环间隔 / Confirm loop delay")
        self._seq_loop_delay.returnPressed.connect(lambda: self._set_keyboard_status("循环间隔已确认 / Loop delay confirmed"))
        edit_row.addWidget(self._seq_loop_delay)

        self._seq_return_zero = QCheckBox("完成后归零 / Return to Zero")
        self._seq_return_zero.setChecked(True)
        edit_row.addWidget(self._seq_return_zero)

        layout.addLayout(edit_row)

        # file operations
        file_row = QHBoxLayout()
        load_btn = QPushButton("加载 / Load")
        load_btn.clicked.connect(self._load_sequence_file)
        file_row.addWidget(load_btn)
        save_btn = QPushButton("保存 / Save")
        save_btn.clicked.connect(self._save_sequence_file)
        file_row.addWidget(save_btn)
        file_row.addStretch()

        self._seq_name_edit = QLineEdit("Untitled")
        self._seq_name_edit.setMaximumWidth(200)
        self._seq_name_edit.setToolTip("Enter: 确认序列名 / Confirm sequence name")
        self._seq_name_edit.returnPressed.connect(lambda: self._set_keyboard_status("序列名已确认 / Sequence name confirmed"))
        file_row.addWidget(QLabel("序列名 / Name:"))
        file_row.addWidget(self._seq_name_edit)
        layout.addLayout(file_row)

        # execution controls
        exec_group = QGroupBox("执行控制 / Execution Control")
        eg = QHBoxLayout(exec_group)

        self._seq_start_btn = QPushButton("开始 / Start")
        self._seq_start_btn.setObjectName("successBtn")
        self._seq_start_btn.setToolTip(f"启动序列 / Start Sequence ({shortcut_for('seq_start')})")
        self._seq_start_btn.clicked.connect(self._seq_start)
        eg.addWidget(self._seq_start_btn)

        self._seq_pause_btn = QPushButton("暂停 / Pause")
        self._seq_pause_btn.setToolTip("暂停/继续序列 / Pause or resume sequence")
        self._seq_pause_btn.clicked.connect(self._seq_pause)
        eg.addWidget(self._seq_pause_btn)

        self._seq_stop_btn = QPushButton("停止 / Stop")
        self._seq_stop_btn.setObjectName("dangerBtn")
        self._seq_stop_btn.setToolTip(f"停止序列 / Stop Sequence ({shortcut_for('seq_stop')})")
        self._seq_stop_btn.clicked.connect(self._seq_stop)
        eg.addWidget(self._seq_stop_btn)

        self._seq_advance_btn = QPushButton("单步 / Step")
        self._seq_advance_btn.setToolTip("手动触发下一步 / Advance manual step")
        self._seq_advance_btn.clicked.connect(self._seq_advance)
        eg.addWidget(self._seq_advance_btn)

        eg.addStretch()

        eg.addStretch()

        self._seq_progress = QProgressBar()
        self._seq_progress.setFormat("步骤 / Step %v / %m")
        self._seq_progress.setMaximumWidth(300)
        eg.addWidget(self._seq_progress)

        self._seq_status = QLabel("空闲 / Idle")
        self._seq_status.setStyleSheet("font-weight: 700; color: #555;")
        eg.addWidget(self._seq_status)

        layout.addWidget(exec_group)
        layout.addStretch()
        return page

    # -----------------------------------------------------------------------
    # Page 4: Settings
    # -----------------------------------------------------------------------

    def _build_settings_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("参数设置 / Settings")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)

        group = QGroupBox("系统参数 / System Parameters")
        grid = QGridLayout(group)
        row = 0

        self._setting_widgets: Dict[str, dict] = {}
        for axis in AXES:
            grid.addWidget(QLabel(f"{axis}轴 线圈常数\nCoil Constant (nT/mA):"), row, 0)
            cc_edit = QLineEdit(f"{self._cfg['coil_constant'][axis]:.2f}")  # type: ignore[index]
            cc_edit.setValidator(QDoubleValidator(0, 99999, 2))
            grid.addWidget(cc_edit, row, 1)
            row += 1

            grid.addWidget(QLabel(f"{axis}轴 零偏电流\nZero Offset (mA):"), row, 0)
            zo_edit = QLineEdit(f"{self._cfg['zero_offset'][axis]:.5f}")  # type: ignore[index]
            zo_edit.setValidator(QDoubleValidator(-99999, 99999, 5))
            grid.addWidget(zo_edit, row, 1)
            row += 1

            grid.addWidget(QLabel(f"{axis}轴 电压\nVoltage (V):"), row, 0)
            volt_edit = QLineEdit("75")
            volt_edit.setValidator(QDoubleValidator(0, 999, 0))
            grid.addWidget(volt_edit, row, 1)
            row += 1

            self._setting_widgets[axis] = {"cc": cc_edit, "zo": zo_edit, "volt": volt_edit}

        grid.addWidget(QLabel("数据保存目录\nSave Dir:"), row, 0)
        dir_row = QHBoxLayout()
        self._dir_edit = QLineEdit(str(self._cfg["data_save_dir"]))
        dir_row.addWidget(self._dir_edit)
        browse_btn = QPushButton("浏览 / Browse")
        browse_btn.clicked.connect(self._browse_save_dir)
        dir_row.addWidget(browse_btn)
        grid.addLayout(dir_row, row, 1)
        row += 1

        grid.addWidget(QLabel("轮询间隔\nPoll Interval (ms):"), row, 0)
        self._poll_interval_spin = QSpinBox()
        self._poll_interval_spin.setRange(100, 5000)
        self._poll_interval_spin.setValue(int(self._cfg.get("poll_interval_ms", 500)))
        self._poll_interval_spin.setSingleStep(100)
        self._poll_interval_spin.setSuffix(" ms")
        grid.addWidget(self._poll_interval_spin, row, 1)
        row += 1

        save_btn = QPushButton("保存配置\nSave Config")
        save_btn.setObjectName("primaryBtn")
        save_btn.setToolTip(f"保存配置 / Save Config ({shortcut_for('save_config')})")
        save_btn.clicked.connect(self._save_config)
        grid.addWidget(save_btn, row, 0, 1, 2)

        layout.addWidget(group)
        layout.addStretch()
        return page

    # -----------------------------------------------------------------------
    # Page 5: Data recording
    # -----------------------------------------------------------------------

    def _build_record_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("数据记录 / Data Recording")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)

        group = QGroupBox("记录控制 / Record Control")
        grid = QGridLayout(group)

        grid.addWidget(QLabel("文件名 / Filename:"), 0, 0)
        self._record_file_edit = QLineEdit(MagnetFieldRecorder.timestamp_filename())
        grid.addWidget(self._record_file_edit, 0, 1)

        grid.addWidget(QLabel("记录间隔 / Interval (ms):"), 1, 0)
        self._record_interval_combo = QComboBox()
        self._record_interval_combo.addItems(["500", "1000", "2000", "5000"])
        self._record_interval_combo.setCurrentText("1000")
        grid.addWidget(self._record_interval_combo, 1, 1)

        self._record_btn = QPushButton("开始记录\nStart Recording")
        self._record_btn.setObjectName("successBtn")
        self._record_btn.clicked.connect(self._toggle_recording)
        grid.addWidget(self._record_btn, 2, 0, 1, 2)

        self._record_status = QLabel("未在记录 / Not Recording")
        grid.addWidget(self._record_status, 3, 0, 1, 2)

        self._record_progress = QProgressBar()
        self._record_progress.setFormat("已记录 / Recorded %v 行 / rows")
        self._record_progress.setValue(0)
        self._record_progress.setMaximum(0)
        grid.addWidget(self._record_progress, 4, 0, 1, 2)

        layout.addWidget(group)
        layout.addStretch()
        return page

    # -----------------------------------------------------------------------
    # Page 6: Log
    # -----------------------------------------------------------------------

    def _build_log_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("系统日志 / System Log")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)

        self._log_text = QTextEdit()
        self._log_text.setReadOnly(True)
        layout.addWidget(self._log_text)

        clear_btn = QPushButton("清空日志\nClear Log")
        clear_btn.setToolTip(f"清空当前日志 / Clear current log ({shortcut_for('clear_log')})")
        clear_btn.clicked.connect(self._log_text.clear)
        layout.addWidget(clear_btn)

        return page

    def _build_serial_log_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("串口通信日志\nSerial Communication Log")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)

        self._serial_log_text = QTextEdit()
        self._serial_log_text.setReadOnly(True)
        self._serial_log_text.setFont(QFont("Consolas", 9))
        layout.addWidget(self._serial_log_text)

        clear_btn = QPushButton("清空串口日志\nClear Serial Log")
        clear_btn.setToolTip(f"清空当前日志 / Clear current log ({shortcut_for('clear_log')})")
        clear_btn.clicked.connect(self._serial_log_text.clear)
        layout.addWidget(clear_btn)

        return page

    def _on_serial_raw(self, axis: str, direction: str, data: bytes) -> None:
        ts = datetime.datetime.now().strftime("%H:%M:%S.%f")[:-3]
        text = data.decode("ascii", errors="replace").strip()
        self._serial_log_text.append(f"[{ts}] [{axis}] [{direction}] {text}")
        # Auto-truncate to prevent memory bloat
        if self._serial_log_text.document().blockCount() > 5000:
            cursor = self._serial_log_text.textCursor()
            cursor.movePosition(cursor.Start)
            cursor.movePosition(cursor.Down, cursor.KeepAnchor, 500)
            cursor.removeSelectedText()

    # -----------------------------------------------------------------------
    # Page 3 (new): Vector field calculator
    # -----------------------------------------------------------------------

    def _build_vector_field_page(self) -> QWidget:
        page = QWidget()
        layout = QVBoxLayout(page)

        title = QLabel("向量场计算器 / Vector Field Calculator")
        title.setObjectName("sectionTitle")
        layout.addWidget(title)

        desc = QLabel("球坐标 (B, θ, φ) ↔ 笛卡尔 (Bx, By, Bz) 转换。物理学约定: θ 从 Z 轴量起。\nSpherical ↔ Cartesian conversion. Physics convention: θ measured from Z-axis.")
        desc.setWordWrap(True)
        desc.setStyleSheet("color: #555; padding: 4px 0;")
        layout.addWidget(desc)

        main_row = QHBoxLayout()

        # --- Left: input controls ---
        left_col = QVBoxLayout()

        # Spherical input
        sph_group = QGroupBox("球坐标输入 / Spherical Input")
        sg = QGridLayout(sph_group)

        sg.addWidget(QLabel("场强 B / Magnitude (nT):"), 0, 0)
        self._vf_mag_spin = QDoubleSpinBox()
        self._vf_mag_spin.setRange(0, 9999999)
        self._vf_mag_spin.setDecimals(2)
        self._vf_mag_spin.setSingleStep(1000)
        self._vf_mag_spin.setValue(0)
        sg.addWidget(self._vf_mag_spin, 0, 1)
        self._vf_mag_slider = QSlider(Qt.Horizontal)
        self._vf_mag_slider.setRange(0, 1000000)  # 1 nT resolution, max 1MT
        self._vf_mag_slider.setValue(0)
        sg.addWidget(self._vf_mag_slider, 0, 2)

        sg.addWidget(QLabel("极角 θ / Polar (°):"), 1, 0)
        self._vf_theta_spin = QDoubleSpinBox()
        self._vf_theta_spin.setRange(0, 180)
        self._vf_theta_spin.setDecimals(1)
        self._vf_theta_spin.setSingleStep(5)
        self._vf_theta_spin.setValue(0)
        sg.addWidget(self._vf_theta_spin, 1, 1)
        self._vf_theta_slider = QSlider(Qt.Horizontal)
        self._vf_theta_slider.setRange(0, 1800)  # 0.1° resolution
        self._vf_theta_slider.setValue(0)
        sg.addWidget(self._vf_theta_slider, 1, 2)

        sg.addWidget(QLabel("方位角 φ / Azimuthal (°):"), 2, 0)
        self._vf_phi_spin = QDoubleSpinBox()
        self._vf_phi_spin.setRange(0, 360)
        self._vf_phi_spin.setDecimals(1)
        self._vf_phi_spin.setSingleStep(5)
        self._vf_phi_spin.setValue(0)
        sg.addWidget(self._vf_phi_spin, 2, 1)
        self._vf_phi_slider = QSlider(Qt.Horizontal)
        self._vf_phi_slider.setRange(0, 3600)  # 0.1° resolution
        self._vf_phi_slider.setValue(0)
        sg.addWidget(self._vf_phi_slider, 2, 2)

        # sync spin ↔ slider
        self._vf_mag_spin.valueChanged.connect(lambda v: self._vf_mag_slider.setValue(int(v)))
        self._vf_mag_slider.valueChanged.connect(lambda v: self._vf_mag_spin.setValue(v))
        self._vf_theta_spin.valueChanged.connect(lambda v: self._vf_theta_slider.setValue(int(v * 10)))
        self._vf_theta_slider.valueChanged.connect(lambda v: self._vf_theta_spin.setValue(v / 10.0))
        self._vf_phi_spin.valueChanged.connect(lambda v: self._vf_phi_slider.setValue(int(v * 10)))
        self._vf_phi_slider.valueChanged.connect(lambda v: self._vf_phi_spin.setValue(v / 10.0))

        # recalculate on any change
        self._vf_mag_spin.valueChanged.connect(self._vf_recalculate)
        self._vf_theta_spin.valueChanged.connect(self._vf_recalculate)
        self._vf_phi_spin.valueChanged.connect(self._vf_recalculate)

        left_col.addWidget(sph_group)

        # Cartesian output
        cart_group = QGroupBox("笛卡尔输出 / Cartesian Output")
        cg = QGridLayout(cart_group)

        self._vf_cart_labels: Dict[str, QLabel] = {}
        for i, (axis, name) in enumerate([("X", "Bx"), ("Y", "By"), ("Z", "Bz")]):
            cg.addWidget(QLabel(f"{name} (nT):"), i, 0)
            lbl = QLabel("0.00")
            lbl.setObjectName("axisData")
            lbl.setMinimumWidth(120)
            cg.addWidget(lbl, i, 1)
            cg.addWidget(QLabel(f"{name} (μT):"), i, 2)
            lbl_ut = QLabel("0.000")
            lbl_ut.setObjectName("axisData")
            lbl_ut.setMinimumWidth(100)
            cg.addWidget(lbl_ut, i, 3)
            self._vf_cart_labels[axis] = lbl
            self._vf_cart_labels[f"{axis}_ut"] = lbl_ut

        fill_btn = QPushButton("填入控制面板\nApply to Manual")
        fill_btn.setObjectName("primaryBtn")
        fill_btn.setToolTip("填入手动控制页 / Apply to Manual (Ctrl+Enter on this page)")
        fill_btn.clicked.connect(self._vf_fill_to_manual)
        cg.addWidget(fill_btn, 3, 0, 1, 4)

        cg.setColumnStretch(0, 0)  # label
        cg.setColumnStretch(1, 1)  # nT value
        cg.setColumnStretch(2, 0)  # label
        cg.setColumnStretch(3, 1)  # μT value

        left_col.addWidget(cart_group)

        # Reverse: Cartesian → Spherical
        rev_group = QGroupBox("反向计算 / Reverse (笛卡尔 → 球坐标)")
        rg = QGridLayout(rev_group)
        for i, axis in enumerate(AXES):
            rg.addWidget(QLabel(f"{axis} (nT):"), 0, i * 2)
            rev_edit = QLineEdit("0.00")
            rev_edit.setValidator(QDoubleValidator(-9999999, 9999999, 2))
            rev_edit.setMaximumWidth(120)
            rg.addWidget(rev_edit, 0, i * 2 + 1)
            if not hasattr(self, "_vf_rev_edits"):
                self._vf_rev_edits: Dict[str, QLineEdit] = {}
            self._vf_rev_edits[axis] = rev_edit

        rev_btn = QPushButton("计算球坐标\nCalculate Spherical")
        rev_btn.clicked.connect(self._vf_reverse_calc)
        rg.addWidget(rev_btn, 1, 0, 1, 6)

        self._vf_rev_result = QLabel("B = 0 nT, θ = 0°, φ = 0°")
        self._vf_rev_result.setStyleSheet("font-weight: 600; color: #005c8a; padding: 4px;")
        rg.addWidget(self._vf_rev_result, 2, 0, 1, 6)

        left_col.addWidget(rev_group)
        left_col.addStretch()

        main_row.addLayout(left_col)

        # --- Right: visualization ---
        viz_group = QGroupBox("联动磁场可视化 / Field Visualization")
        viz_layout = QVBoxLayout(viz_group)
        self._vf_viz = VectorFieldVizWidget()
        viz_layout.addWidget(self._vf_viz)

        self._vf_summary = QLabel("目标场 |B|=0.00 nT, θ=0.0°, φ=0.0°    回读估算: 不可用")
        self._vf_summary.setStyleSheet("font-weight: 600; color: #005c8a; padding: 4px;")
        viz_layout.addWidget(self._vf_summary)

        param_group = QGroupBox("计算参数 (只读) / Calculation Parameters")
        param_layout = QVBoxLayout(param_group)
        self._field_param_table = QTableWidget(3, 9)
        self._field_param_table.setHorizontalHeaderLabels([
            "轴\nAxis", "C\nnT/mA", "零偏\nOffset", "目标复现\nTarget", "回读总\nReadback",
            "估算复现\nEst.Recur", "目标磁场\nTarget nT", "估算磁场\nEst. nT", "余量\nMargin",
        ])
        self._field_param_table.verticalHeader().setVisible(False)
        header = self._field_param_table.horizontalHeader()
        header.setSectionResizeMode(QHeaderView.ResizeToContents)
        header.setMinimumSectionSize(50)
        self._field_param_table.setEditTriggers(QAbstractItemView.NoEditTriggers)
        self._field_param_table.setMaximumHeight(150)
        param_layout.addWidget(self._field_param_table)
        viz_layout.addWidget(param_group)

        main_row.addWidget(viz_group, stretch=1)

        layout.addLayout(main_row)
        self._refresh_field_visualization()
        scroll = QScrollArea()
        scroll.setWidgetResizable(True)
        scroll.setFrameShape(QScrollArea.NoFrame)
        scroll.setWidget(page)
        return scroll

    # -----------------------------------------------------------------------
    # Connection actions
    # -----------------------------------------------------------------------

    def _scan_ports(self) -> None:
        if serial is None:
            return
        ports = [p.device for p in serial.tools.list_ports.comports()]
        for axis in AXES:
            combo = self._conn_widgets[axis]["port"]
            current = combo.currentText()
            combo.clear()
            combo.addItems(ports)
            if current in ports:
                combo.setCurrentText(current)
            else:
                combo.setCurrentText("")
        self._log(f"扫描到 {len(ports)} 个串口 / Found {len(ports)} port(s): {', '.join(ports) if ports else '无 / none'}")
        self._set_keyboard_status(f"扫描完成 / Scan complete: {len(ports)} port(s)")

    def _auto_detect_devices(self) -> None:
        """Scan COM ports for devices that respond to *IDN? and populate dropdowns."""
        self._log("正在自动检测设备... / Auto-detecting devices...")
        baud = int(self._conn_widgets["X"]["baud"].currentText())
        devices = FieldController.scan_device_ports(baudrate=baud)
        if not devices:
            QMessageBox.information(
                self, "检测结果 / Detection Result",
                "未检测到设备。请检查连接和电源。\nNo devices detected. Check connections and power."
            )
            self._log("自动检测: 未找到设备 / No devices found")
            self._set_keyboard_status("自动检测未找到设备 / Auto detect found no devices")
            return
        # Match devices to axes using stored IDN bindings
        bindings = self._cfg.get("idn", {"X": "", "Y": "", "Z": ""})
        matched = FieldController.match_devices_to_axes(devices, bindings)
        # Populate combo boxes
        detected_ports = [d["port"] for d in devices]
        idn_by_port = {d["port"]: d["idn"] for d in devices}
        unmatched_axes = []
        for axis in AXES:
            combo = self._conn_widgets[axis]["port"]
            combo.clear()
            combo.addItems(detected_ports)
            port = matched.get(axis)
            if port:
                combo.setCurrentText(port)
            else:
                combo.setCurrentText("")
                unmatched_axes.append(axis)
        # Save matched IDN bindings to config immediately
        if "idn" not in self._cfg:
            self._cfg["idn"] = {"X": "", "Y": "", "Z": ""}
        for axis in AXES:
            port = matched.get(axis)
            if port and port in idn_by_port:
                self._cfg["idn"][axis] = idn_by_port[port]  # type: ignore[index]
                self._cfg["ports"][axis] = port  # type: ignore[index]
        save_config(self._cfg)
        # Log results
        self._log(f"检测到 {len(devices)} 个设备 / Found {len(devices)} device(s):")
        for d in devices:
            self._log(f"  {d['port']}: {d['idn']}")
        # Show confirmation dialog
        detail = "\n".join(f"  {d['port']}: {d['idn']}" for d in devices)
        msg = f"检测到 {len(devices)} 个设备 / Found {len(devices)} device(s):\n\n{detail}\n\n"
        if unmatched_axes:
            msg += f"以下轴未匹配到绑定设备，请手动选择: {', '.join(unmatched_axes)}\n"
            msg += f"Unmatched axes (no binding found): {', '.join(unmatched_axes)}\n"
        else:
            msg += "已按设备身份自动匹配轴向。\nAxes matched by device identity.\n"
        msg += "\n请确认轴向映射后点击连接。\nVerify axis mapping then connect."
        QMessageBox.information(self, "检测结果 / Detection Result", msg)
        self._set_keyboard_status(f"自动检测完成 / Auto detect: {len(devices)} device(s)")

    def _toggle_connect(self, axis: str) -> None:
        if self._fc.is_connected(axis):
            self._disconnect_axis(axis)
        else:
            self._connect_axis(axis)

    def _connect_axis(self, axis: str) -> None:
        w = self._conn_widgets[axis]
        port = w["port"].currentText()
        baud = int(w["baud"].currentText())
        if not port:
            msg = f"[{axis}] 未选择串口 / No port selected"
            self._log(msg)
            QMessageBox.warning(self, "串口未选择 / No Port", msg)
            self._set_keyboard_status(msg)
            return
        try:
            idn = self._fc.connect_axis(axis, port, baud)
            self._log(f"[{axis}] 已连接 / Connected {port}: {idn}")
            # auto-save connection config with device identity
            self._cfg["ports"][axis] = port  # type: ignore[index]
            self._cfg["baudrate"] = baud
            if "idn" not in self._cfg:
                self._cfg["idn"] = {"X": "", "Y": "", "Z": ""}
            self._cfg["idn"][axis] = idn  # type: ignore[index]
            save_config(self._cfg)
            self._set_keyboard_status(f"{axis} 已连接 / {axis} connected")
        except Exception as exc:
            QMessageBox.critical(
                self, "连接失败 / Connection Failed",
                f"[{axis}] 无法连接 {port}: {exc}\nCannot connect to {port}: {exc}"
            )
            self._log(f"[{axis}] 连接失败 / Connection failed: {exc}")
            self._set_keyboard_status(f"{axis} 连接失败 / {axis} connection failed")

    def _disconnect_axis(self, axis: str) -> None:
        self._fc.disconnect_axis(axis)
        self._log(f"[{axis}] 已断开 / Disconnected")

    def _connect_all(self) -> None:
        selected_ports = [
            self._conn_widgets[axis]["port"].currentText()
            for axis in AXES
            if self._conn_widgets[axis]["port"].currentText()
        ]
        duplicates = sorted({p for p in selected_ports if selected_ports.count(p) > 1})
        if duplicates:
            msg = f"重复串口已阻止 / Duplicate COM blocked: {', '.join(duplicates)}"
            self._log(msg)
            QMessageBox.warning(self, "串口重复 / Duplicate Port", msg)
            return
        for axis in AXES:
            if self._fc.is_connected(axis):
                continue
            p = self._conn_widgets[axis]["port"].currentText()
            if not p:
                continue
            baud = int(self._conn_widgets[axis]["baud"].currentText())
            try:
                idn = self._fc.connect_axis(axis, p, baud)
                self._log(f"[{axis}] 已连接 / Connected {p}: {idn}")
                self._cfg["ports"][axis] = p  # type: ignore[index]
                self._cfg["baudrate"] = baud
                if "idn" not in self._cfg:
                    self._cfg["idn"] = {"X": "", "Y": "", "Z": ""}
                self._cfg["idn"][axis] = idn  # type: ignore[index]
            except Exception as exc:
                self._log(f"[{axis}] 连接失败 / Failed: {exc}")
        save_config(self._cfg)
        self._set_keyboard_status("全部连接动作完成 / Connect all completed")

    def _disconnect_all(self) -> None:
        self._fc.disconnect_all()
        self._log("全部断开 / All disconnected")
        self._set_keyboard_status("全部断开 / All disconnected")

    def _emergency_stop(self) -> None:
        self._fc.all_output_off()
        if self._seq_engine.is_running:
            self._seq_engine.stop()
        for axis in AXES:
            self._sync_axis_button_states(axis)
        self._log("紧急停止: 所有输出已关闭 / E-Stop: all outputs OFF")
        self._set_keyboard_status("急停已触发 / E-Stop triggered")
        QTimer.singleShot(500, self._verify_estop)

    def _verify_estop(self) -> None:
        results = self._fc.verify_emergency_stop()
        all_ok = True
        for axis, info in results.items():
            if not info.get("ok", False):
                all_ok = False
                self._log(f"[警告] E-Stop 后 {axis} 轴输出未关闭! output_on={info.get('output_on')}, current={info.get('current_mA', -1):.2f} mA")
        if all_ok:
            self._log("E-Stop verified: all outputs OFF")

    # -----------------------------------------------------------------------
    # Signal callbacks
    # -----------------------------------------------------------------------

    def _on_current_changed(self, axis: str, ma: float) -> None:
        status = self._fc.get_status(axis)
        est_recur = status["estimated_recur_current_mA"]
        est_field = status["estimated_field_nT"]
        # status bar
        self._status_current[axis].setText(
            f"{axis}: 总 {ma:.3f} mA / 复现 {self._format_optional(est_recur, 3)} mA / "
            f"B {self._format_optional(est_field, 1)} nT"
        )
        # update all Step 2 fields
        self._update_step2_fields(axis, status)
        # sync per-axis toggle button states
        self._sync_axis_button_states(axis)
        self._refresh_field_visualization()

    def _on_connection_changed(self, axis: str, connected: bool) -> None:
        w = self._conn_widgets[axis]
        led = w["led"]
        btn = w["btn"]
        led.setProperty("on", "true" if connected else "false")
        led.style().unpolish(led)
        led.style().polish(led)
        btn.setText("断开\nDisconnect" if connected else "连接\nConnect")
        btn.setObjectName("dangerBtn" if connected else "primaryBtn")
        btn.style().unpolish(btn)
        btn.style().polish(btn)
        # status pill
        if connected:
            self._status_labels[axis].setText(f"{axis}: 已连接 / Connected")
            self._status_labels[axis].setStyleSheet(
                "padding: 10px; border-radius: 3px; font-weight: 700;"
                "background-color: #c8f0d8; border: 1px solid #00a651; color: #005c8a;"
            )
        else:
            self._status_labels[axis].setText(f"{axis}: 未连接 / Disconnected")
            self._status_labels[axis].setStyleSheet(
                "padding: 10px; border-radius: 3px; font-weight: 700;"
                "background-color: #e8e8e8; border: 1px solid #c0c0c0;"
            )
        self._update_status_conn()
        self._sync_axis_button_states(axis)
        self._refresh_field_visualization()

    def _on_error(self, axis: str, msg: str) -> None:
        self._log(f"[{axis}] {msg}")

    def _update_status_conn(self) -> None:
        n = len(self._fc.connected_axes())
        self._status_conn.setText(f"连接 / Connected: {n}/3")

    def _manual_target_field_values(self) -> Dict[str, float]:
        target: Dict[str, float] = {}
        if not hasattr(self, "_field_widgets"):
            return {axis: 0.0 for axis in AXES}
        for axis in AXES:
            try:
                target[axis] = float(self._field_widgets[axis]["mag"].text())
            except (KeyError, ValueError):
                target[axis] = 0.0
        return target

    def _update_negative_field_warning(self, *_args) -> None:
        if not hasattr(self, "_negative_field_warning"):
            return
        negative_axes = [
            axis
            for axis, value in self._manual_target_field_values().items()
            if value < 0
        ]
        if negative_axes:
            axes = "/".join(negative_axes)
            self._negative_field_warning.setText(
                f"提示 / Note: {axes} 轴目标磁场为负。单极性输出会阻止下发，仅用于预览。\n"
                f"Negative field on {axes} axis. Unipolar output blocks it — preview only."
            )
        else:
            self._negative_field_warning.setText("")

    def _format_optional(self, value: Optional[float], digits: int = 2) -> str:
        if value is None:
            return "---"
        return f"{value:.{digits}f}"

    def _refresh_field_visualization(self, target_override: Optional[Dict[str, float]] = None) -> None:
        if not hasattr(self, "_vf_viz"):
            return

        snapshot = self._fc.get_field_snapshot()
        target = target_override if target_override is not None else self._manual_target_field_values()
        estimated = snapshot["estimated_field_nT"]
        self._vf_viz.set_fields(target, estimated)

        target_s = cartesian_to_spherical(CartesianField(
            x_nT=target["X"],
            y_nT=target["Y"],
            z_nT=target["Z"],
        ))
        if estimated is None:
            estimated_text = "回读估算: 不可用"
        else:
            est_s = cartesian_to_spherical(CartesianField(
                x_nT=estimated["X"],
                y_nT=estimated["Y"],
                z_nT=estimated["Z"],
            ))
            estimated_text = (
                f"回读估算 |B|={est_s.magnitude_nT:.2f} nT, "
                f"θ={est_s.theta_deg:.1f}°, φ={est_s.phi_deg:.1f}°"
            )
        self._vf_summary.setText(
            f"目标场 |B|={target_s.magnitude_nT:.2f} nT, "
            f"θ={target_s.theta_deg:.1f}°, φ={target_s.phi_deg:.1f}°    {estimated_text}"
        )

        if hasattr(self, "_field_param_table"):
            axes = snapshot["axes"]
            self._field_param_table.setRowCount(len(AXES))
            for row, axis in enumerate(AXES):
                status = axes[axis]
                cc = status["coil_constant"]
                target_field = target[axis]
                target_recur = target_field / cc if cc else 0.0
                values = [
                    axis,
                    f"{cc:.2f}",
                    f"{status['zero_offset_mA']:.5f}",
                    f"{target_recur:.5f}",
                    f"{status['total_current_mA']:.5f}",
                    self._format_optional(status["estimated_recur_current_mA"], 5),
                    f"{target_field:.2f}",
                    self._format_optional(status["estimated_field_nT"], 2),
                    f"{status['current_margin_mA']:.2f}",
                ]
                for col, value in enumerate(values):
                    item = QTableWidgetItem(value)
                    item.setTextAlignment(Qt.AlignCenter)
                    self._field_param_table.setItem(row, col, item)

    # -----------------------------------------------------------------------
    # Manual control actions
    # -----------------------------------------------------------------------

    def _on_set_zero(self, axis: str) -> None:
        try:
            ma = float(self._zero_widgets[axis]["edit"].text())
        except ValueError:
            QMessageBox.warning(self, "输入错误 / Input Error", "请输入有效的零偏电流值\nPlease enter a valid zero offset current.")
            return
        if not self._fc.set_zero_offset(axis, ma):
            return
        self._cfg["zero_offset"][axis] = ma  # type: ignore[index]
        # Update Step 2 zero offset display immediately
        if hasattr(self, "_field_widgets") and axis in self._field_widgets:
            self._field_widgets[axis]["zero"].setText(f"{ma:.5f}")
        self._log(f"[{axis}] 设置零偏电流 / Zero offset set: {ma:.5f} mA")
        self._refresh_field_visualization()

    def _submit_zero_from_keyboard(self, axis: str) -> None:
        self._on_set_zero(axis)
        self._focus_next_axis_widget("_zero_widgets", "edit", axis)
        self._set_keyboard_status(f"{axis} 零偏已提交 / {axis} zero offset submitted")

    def _on_set_field(self, axis: str) -> None:
        w = self._field_widgets[axis]
        try:
            nT = float(w["mag"].text())
        except ValueError:
            QMessageBox.warning(self, "输入错误 / Input Error", "请输入有效的磁场值 (nT)\nPlease enter a valid field value (nT).")
            return
        cc = self._fc.get_coil_constant(axis)
        ma = nT / cc
        w["curr"].setText(f"{ma:.5f}")
        if not self._fc.set_field(axis, nT):
            return
        self._log(f"[{axis}] 设置磁场 / Field set: {nT:.2f} nT → {ma:.5f} mA")
        self._refresh_field_visualization()

    def _submit_field_from_keyboard(self, axis: str) -> None:
        self._on_set_field(axis)
        self._focus_next_axis_widget("_field_widgets", "mag", axis)
        self._set_keyboard_status(f"{axis} 目标磁场已提交 / {axis} target field submitted")

    def _on_set_current(self, axis: str) -> None:
        w = self._field_widgets[axis]
        try:
            ma = float(w["curr"].text())
        except ValueError:
            QMessageBox.warning(self, "输入错误 / Input Error", "请输入有效的复现电流值 (mA)\nPlease enter a valid reproduction current (mA).")
            return
        cc = self._fc.get_coil_constant(axis)
        w["mag"].setText(f"{ma * cc:.2f}" if cc else "0.00")
        if not self._fc.set_current(axis, ma):
            return
        self._log(f"[{axis}] 设置复现电流 / Recur current set: {ma:.5f} mA")
        self._refresh_field_visualization()

    def _submit_current_from_keyboard(self, axis: str) -> None:
        self._on_set_current(axis)
        self._focus_next_axis_widget("_field_widgets", "curr", axis)
        self._set_keyboard_status(f"{axis} 复现电流已提交 / {axis} current submitted")

    def _submit_all_manual_targets(self) -> None:
        submitted = []
        skipped = []
        for axis in AXES:
            if not self._fc.is_connected(axis):
                skipped.append(f"{axis}: 未连接 / not connected")
                continue
            try:
                nT = float(self._field_widgets[axis]["mag"].text())
            except ValueError:
                skipped.append(f"{axis}: 输入无效 / invalid input")
                continue
            if nT < 0:
                skipped.append(f"{axis}: 负磁场 / negative field")
                continue
            cc = self._fc.get_coil_constant(axis)
            if cc <= 0:
                skipped.append(f"{axis}: 线圈常数无效 / invalid coil constant")
                continue
            ma = nT / cc
            self._field_widgets[axis]["curr"].setText(f"{ma:.5f}")
            if self._fc.set_field(axis, nT):
                submitted.append(axis)
            else:
                skipped.append(f"{axis}: 被安全规则阻止 / blocked")
        if submitted:
            self._log(f"键盘提交三轴目标 / Keyboard submitted targets: {', '.join(submitted)}")
        for item in skipped:
            self._log(f"键盘提交跳过 / Keyboard submit skipped: {item}")
        self._set_keyboard_status(
            f"已提交 / Submitted: {', '.join(submitted) if submitted else 'none'}"
        )
        self._refresh_field_visualization()

    def _focus_next_axis_widget(self, collection_name: str, widget_key: str, axis: str) -> None:
        try:
            axes = list(AXES)
            next_axis = axes[(axes.index(axis) + 1) % len(axes)]
            collection = getattr(self, collection_name)
            widget = collection[next_axis][widget_key]
            widget.setFocus()
            if hasattr(widget, "selectAll"):
                widget.selectAll()
        except Exception:
            pass

    def _setup_manual_tab_order(self) -> None:
        widgets = []
        for axis in AXES:
            widgets.append(self._zero_widgets[axis]["edit"])
        for axis in AXES:
            widgets.append(self._field_widgets[axis]["mag"])
        for axis in AXES:
            widgets.append(self._field_widgets[axis]["curr"])
        for first, second in zip(widgets, widgets[1:]):
            QWidget.setTabOrder(first, second)

    def _update_toggle_button(self, btn: QPushButton, on: bool, on_text: str, off_text: str) -> None:
        btn.blockSignals(True)
        btn.setChecked(on)
        btn.blockSignals(False)
        btn.setText(on_text if on else off_text)
        btn.style().unpolish(btn)
        btn.style().polish(btn)

    def _sync_axis_button_states(self, axis: str) -> None:
        if not hasattr(self, "_zero_widgets") or axis not in self._zero_widgets:
            return
        w = self._zero_widgets[axis]
        out_on = self._fc.get_output_on(axis)
        lock_on = self._fc.get_lock_zero(axis)
        self._update_toggle_button(w["out_btn"], out_on,
                                   "关闭输出\nOutput OFF", "输出\nOutput ON")
        self._update_toggle_button(w["lock_btn"], lock_on,
                                   "解锁零场\nUnlock Zero", "锁定零场\nLock Zero")
        w["led"].setProperty("on", "true" if out_on else "false")
        w["led"].style().unpolish(w["led"])
        w["led"].style().polish(w["led"])

    def _toggle_axis_output(self, axis: str, on: bool) -> None:
        if not self._fc.is_connected(axis):
            self._sync_axis_button_states(axis)
            return
        if self._fc.set_output(axis, on):
            state = "开启" if on else "关闭"
            self._log(f"[{axis}] 输出已{state} / Output {'ON' if on else 'OFF'}")
        self._sync_axis_button_states(axis)
        self._refresh_field_visualization()

    def _toggle_axis_lock_zero(self, axis: str, locked: bool) -> None:
        if self._fc.lock_zero(axis, locked):
            state = "锁定" if locked else "解锁"
            self._log(f"[{axis}] 零场已{state} / Zero {'locked' if locked else 'unlocked'}")
        self._sync_axis_button_states(axis)
        # Update Step 2 estimated fields immediately
        status = self._fc.get_status(axis)
        self._update_step2_fields(axis, status)
        self._refresh_field_visualization()

    def _all_output_toggle(self, on: bool) -> None:
        for axis in AXES:
            if self._fc.is_connected(axis):
                self._fc.set_output(axis, on)
                self._sync_axis_button_states(axis)
                status = self._fc.get_status(axis)
                self._update_step2_fields(axis, status)
        state = "开启" if on else "关闭"
        self._log(f"全部输出已{state} / All outputs {'ON' if on else 'OFF'}")
        self._refresh_field_visualization()

    def _all_lock_zero(self, checked: bool) -> None:
        for axis in AXES:
            self._fc.lock_zero(axis, checked)
            self._sync_axis_button_states(axis)
            status = self._fc.get_status(axis)
            self._update_step2_fields(axis, status)
        self._log(f"全部零场{'锁定' if checked else '解锁'} / All zero {'locked' if checked else 'unlocked'}")
        self._refresh_field_visualization()

    def _update_step2_fields(self, axis: str, status: dict) -> None:
        if not hasattr(self, "_field_widgets") or axis not in self._field_widgets:
            return
        w = self._field_widgets[axis]
        w["zero"].setText(f"{status['zero_offset_mA']:.5f}")
        w["est_recur"].setText(self._format_optional(status["estimated_recur_current_mA"], 5))
        w["meas"].setText(f"{status['current_mA']:.5f}")
        w["est"].setText(self._format_optional(status["estimated_field_nT"], 2))

    def _set_all_zero_field(self) -> None:
        for axis in AXES:
            if self._fc.is_connected(axis):
                self._fc.set_field(axis, 0.0)
                self._field_widgets[axis]["mag"].setText("0.00")
                self._field_widgets[axis]["curr"].setText("0.00000")
        self._log("全部设为零场 / All set to zero field")
        self._refresh_field_visualization()

    # -----------------------------------------------------------------------
    # Preset actions
    # -----------------------------------------------------------------------

    def _refresh_presets(self) -> None:
        if not hasattr(self, "_preset_combo"):
            return
        self._preset_combo.clear()
        self._preset_combo.addItems(self._preset_mgr.list_names())

    def _load_preset(self) -> None:
        name = self._preset_combo.currentText()
        if not name:
            return
        preset = self._preset_mgr.get_preset(name)
        if preset is None:
            QMessageBox.warning(self, "错误 / Error", f"预设 '{name}' 不存在\nPreset '{name}' not found.")
            return
        for axis, val in zip(AXES, (preset.x_nT, preset.y_nT, preset.z_nT)):
            self._field_widgets[axis]["mag"].setText(f"{val:.2f}")
            cc = self._fc.get_coil_constant(axis)
            self._field_widgets[axis]["curr"].setText(f"{val / cc:.5f}" if cc else "0.00000")
        self._log(f"已加载预设 / Preset loaded: {name} ({preset.x_nT:.0f}, {preset.y_nT:.0f}, {preset.z_nT:.0f} nT)")
        if any(v < 0 for v in (preset.x_nT, preset.y_nT, preset.z_nT)):
            self._log("提示 / Note: 硬件会阻止负磁场下发，仅用于预览 / Negative field blocked by hardware, preview only.")
        self._refresh_field_visualization()

    def _save_preset(self) -> None:
        name, ok = QInputDialog.getText(
            self, "保存预设 / Save Preset", "预设名称 / Preset Name:"
        )
        if not ok or not name.strip():
            return
        vals = {}
        for axis in AXES:
            try:
                vals[axis] = float(self._field_widgets[axis]["mag"].text())
            except ValueError:
                vals[axis] = 0.0
        preset = FieldPreset(
            name=name.strip(),
            x_nT=vals["X"],
            y_nT=vals["Y"],
            z_nT=vals["Z"],
        )
        self._preset_mgr.save_preset(preset)
        self._refresh_presets()
        self._preset_combo.setCurrentText(name.strip())
        self._log(f"已保存预设 / Preset saved: {name.strip()}")

    def _delete_preset(self) -> None:
        name = self._preset_combo.currentText()
        if not name:
            return
        if self._preset_mgr.delete_preset(name):
            self._refresh_presets()
            self._log(f"已删除预设 / Preset deleted: {name}")
        else:
            QMessageBox.information(self, "提示 / Info", f"预设 '{name}' 是内置预设，无法删除\nPreset '{name}' is built-in and cannot be deleted.")

    # -----------------------------------------------------------------------
    # Vector field actions
    # -----------------------------------------------------------------------

    def _vf_recalculate(self) -> None:
        """Spherical → Cartesian, update labels and viz."""
        s = SphericalField(
            magnitude_nT=self._vf_mag_spin.value(),
            theta_deg=self._vf_theta_spin.value(),
            phi_deg=self._vf_phi_spin.value(),
        )
        c = spherical_to_cartesian(s)
        self._vf_cart_labels["X"].setText(f"{c.x_nT:.2f}")
        self._vf_cart_labels["Y"].setText(f"{c.y_nT:.2f}")
        self._vf_cart_labels["Z"].setText(f"{c.z_nT:.2f}")
        self._vf_cart_labels["X_ut"].setText(f"{c.x_nT / 1000:.3f}")
        self._vf_cart_labels["Y_ut"].setText(f"{c.y_nT / 1000:.3f}")
        self._vf_cart_labels["Z_ut"].setText(f"{c.z_nT / 1000:.3f}")
        self._refresh_field_visualization({"X": c.x_nT, "Y": c.y_nT, "Z": c.z_nT})

    def _vf_fill_to_manual(self) -> None:
        """Copy calculated Cartesian values to the manual control page."""
        negative_axes = []
        for axis in AXES:
            nT_text = self._vf_cart_labels[axis].text()
            try:
                nT = float(nT_text)
            except ValueError:
                nT = 0.0
            if nT < 0:
                negative_axes.append(axis)
            self._field_widgets[axis]["mag"].setText(f"{nT:.2f}")
            cc = self._fc.get_coil_constant(axis)
            self._field_widgets[axis]["curr"].setText(f"{nT / cc:.5f}" if cc else "0.00000")
        if negative_axes:
            axes_str = "/".join(negative_axes)
            QMessageBox.warning(
                self, "负值警告 / Negative Warning",
                f"{axes_str} 轴分量为负，硬件将阻止下发，仅用于预览。\n"
                f"Negative component on {axes_str} — hardware blocks it, preview only."
            )
        self._log("向量场值已填入控制面板 / Vector field applied to manual")
        self._refresh_field_visualization()

    def _vf_reverse_calc(self) -> None:
        """Cartesian → Spherical."""
        vals = {}
        for axis in AXES:
            try:
                vals[axis] = float(self._vf_rev_edits[axis].text())
            except ValueError:
                vals[axis] = 0.0
        c = CartesianField(x_nT=vals["X"], y_nT=vals["Y"], z_nT=vals["Z"])
        s = cartesian_to_spherical(c)
        self._vf_rev_result.setText(
            f"B = {s.magnitude_nT:.2f} nT ({s.magnitude_nT / 1000:.3f} μT),  "
            f"θ = {s.theta_deg:.1f}°,  φ = {s.phi_deg:.1f}°"
        )

    # -----------------------------------------------------------------------
    # Hardware check
    # -----------------------------------------------------------------------

    def _check_hardware(self) -> None:
        results = self._fc.check_all_axes()
        self._log("=== 硬件自检 / Hardware Self-Test ===")
        for axis, result in results.items():
            self._log(f"  [{axis}] {result}")
        self._log("=== 自检完成 / Self-Test Complete ===")

    def _export_debug_package(self) -> None:
        from app.debug_export import export_debug_package

        snapshot = {
            "timestamp": datetime.datetime.now().isoformat(),
            "connected_axes": self._fc.connected_axes(),
            "status": {a: self._fc.get_status(a) for a in AXES},
            "config": self._cfg,
        }
        try:
            output_dir = Path(self._cfg.get("data_save_dir", "./data"))
            output_dir.mkdir(parents=True, exist_ok=True)
            config_path = Path(__file__).resolve().parent.parent / "config.xml"
            errors_dir = Path(__file__).resolve().parent.parent / "Errors"
            presets_dir = Path(__file__).resolve().parent.parent / "presets"
            zip_path = export_debug_package(
                output_dir, config_path, errors_dir, output_dir, presets_dir, snapshot
            )
            self._log(f"诊断包已导出 / Debug package exported: {zip_path}")
            QMessageBox.information(
                self, "导出成功 / Export Success",
                f"诊断包已保存到:\n{zip_path}\n\nDebug package saved to:\n{zip_path}"
            )
        except Exception as exc:
            self._log(f"诊断包导出失败 / Debug export failed: {exc}")
            QMessageBox.critical(
                self, "导出失败 / Export Failed",
                f"导出诊断包时出错:\n{exc}\n\nError exporting debug package:\n{exc}"
            )

    # -----------------------------------------------------------------------
    # Sequence actions
    # -----------------------------------------------------------------------

    def _seq_add_step(self) -> None:
        row = self._seq_table.rowCount()
        self._seq_table.insertRow(row)
        self._seq_table.setItem(row, 0, QTableWidgetItem(f"Step {row + 1}"))
        for col in range(1, 4):
            self._seq_table.setItem(row, col, QTableWidgetItem("0.00"))
        self._seq_table.setItem(row, 4, QTableWidgetItem("0"))
        self._seq_table.setItem(row, 5, QTableWidgetItem("0.5"))
        self._seq_table.setItem(row, 6, QTableWidgetItem("immediate"))
        self._seq_table.setItem(row, 7, QTableWidgetItem("0"))

    def _seq_del_step(self) -> None:
        row = self._seq_table.currentRow()
        if row >= 0:
            self._seq_table.removeRow(row)

    def _seq_move_up(self) -> None:
        row = self._seq_table.currentRow()
        if row > 0:
            self._seq_table.insertRow(row - 1)
            for col in range(self._seq_table.columnCount()):
                item = self._seq_table.takeItem(row + 1, col)
                self._seq_table.setItem(row - 1, col, item)
            self._seq_table.removeRow(row + 1)
            self._seq_table.setCurrentCell(row - 1, 0)

    def _seq_move_down(self) -> None:
        row = self._seq_table.currentRow()
        if 0 <= row < self._seq_table.rowCount() - 1:
            self._seq_table.insertRow(row + 2)
            for col in range(self._seq_table.columnCount()):
                item = self._seq_table.takeItem(row, col)
                self._seq_table.setItem(row + 2, col, item)
            self._seq_table.removeRow(row)
            self._seq_table.setCurrentCell(row + 1, 0)

    def _collect_sequence(self) -> FieldSequence:
        steps = []
        for row in range(self._seq_table.rowCount()):
            def _item(r, c):
                item = self._seq_table.item(r, c)
                return item.text() if item else "0"
            steps.append(FieldStep(
                name=_item(row, 0),
                field_x_nT=float(_item(row, 1) or "0"),
                field_y_nT=float(_item(row, 2) or "0"),
                field_z_nT=float(_item(row, 3) or "0"),
                hold_seconds=float(_item(row, 4) or "0"),
                settle_seconds=float(_item(row, 5) or "0.5"),
                trigger=_item(row, 6) or "immediate",
                delay_seconds=float(_item(row, 7) or "0"),
            ))
        loop_text = self._seq_loop_count.currentText()
        loop_count = 0 if loop_text == "无限" else int(loop_text)
        return FieldSequence(
            name=self._seq_name_edit.text() or "Untitled",
            steps=steps,
            loop_count=loop_count,
            loop_delay=float(self._seq_loop_delay.text() or "0"),
            return_to_zero=self._seq_return_zero.isChecked(),
        )

    def _populate_seq_table(self, seq: FieldSequence) -> None:
        self._seq_table.setRowCount(0)
        self._seq_name_edit.setText(seq.name)
        for step in seq.steps:
            row = self._seq_table.rowCount()
            self._seq_table.insertRow(row)
            self._seq_table.setItem(row, 0, QTableWidgetItem(step.name))
            self._seq_table.setItem(row, 1, QTableWidgetItem(f"{step.field_x_nT:.2f}"))
            self._seq_table.setItem(row, 2, QTableWidgetItem(f"{step.field_y_nT:.2f}"))
            self._seq_table.setItem(row, 3, QTableWidgetItem(f"{step.field_z_nT:.2f}"))
            self._seq_table.setItem(row, 4, QTableWidgetItem(f"{step.hold_seconds:.1f}"))
            self._seq_table.setItem(row, 5, QTableWidgetItem(f"{step.settle_seconds:.1f}"))
            self._seq_table.setItem(row, 6, QTableWidgetItem(step.trigger))
            self._seq_table.setItem(row, 7, QTableWidgetItem(f"{step.delay_seconds:.1f}"))
        self._seq_loop_count.setCurrentText(
            "无限" if seq.loop_count == 0 else str(seq.loop_count)
        )
        self._seq_loop_delay.setText(str(seq.loop_delay))
        self._seq_return_zero.setChecked(seq.return_to_zero)

    def _load_sequence_file(self) -> None:
        path, _ = QFileDialog.getOpenFileName(
            self, "加载序列 / Load Sequence", "", "JSON 文件 (*.json);;所有文件 (*)"
        )
        if path:
            try:
                seq = SequenceEngine.load_sequence_file(path)
                self._populate_seq_table(seq)
                self._log(f"已加载序列 / Sequence loaded: {path}")
            except Exception as exc:
                QMessageBox.critical(self, "加载失败 / Load Failed", str(exc))

    def _save_sequence_file(self) -> None:
        path, _ = QFileDialog.getSaveFileName(
            self, "保存序列 / Save Sequence", "", "JSON 文件 (*.json);;所有文件 (*)"
        )
        if path:
            try:
                seq = self._collect_sequence()
                SequenceEngine.save_sequence(seq, path)
                self._log(f"已保存序列 / Sequence saved: {path}")
            except Exception as exc:
                QMessageBox.critical(self, "保存失败 / Save Failed", str(exc))

    def _seq_start(self) -> None:
        if self._seq_engine.is_running:
            return
        seq = self._collect_sequence()
        if not seq.steps:
            QMessageBox.warning(self, "提示 / Info", "请先添加步骤\nPlease add steps first.")
            return
        self._seq_engine.load_sequence(seq)
        # auto-generate record path
        save_dir = self._cfg["data_save_dir"]
        ts = datetime.datetime.now().strftime("%Y%m%d_%H%M%S")
        record_path = str(Path(save_dir) / f"seq_{seq.name}_{ts}.csv")
        self._seq_engine.start(record_path=record_path)
        self._seq_status.setText("运行中 / Running")
        self._seq_status.setStyleSheet("font-weight: 700; color: #00a651;")
        self._status_seq.setText("序列 / Sequence: 运行中 / Running")
        self._log(f"序列 [{seq.name}] 开始执行 / Started, 数据记录 / recording: {record_path}")
        self._set_keyboard_status("序列已启动 / Sequence started")

    def _seq_pause(self) -> None:
        if self._seq_engine.is_paused:
            self._seq_engine.resume()
            self._seq_pause_btn.setText("暂停\nPause")
            self._seq_status.setText("运行中 / Running")
            self._seq_status.setStyleSheet("font-weight: 700; color: #00a651;")
        elif self._seq_engine.is_running:
            self._seq_engine.pause()
            self._seq_pause_btn.setText("继续\nResume")
            self._seq_status.setText("已暂停 / Paused")
            self._seq_status.setStyleSheet("font-weight: 700; color: #f0a030;")

    def _seq_stop(self) -> None:
        self._seq_engine.stop()
        self._set_keyboard_status("序列停止请求已发送 / Sequence stop requested")

    def _seq_advance(self) -> None:
        self._seq_engine.advance()

    def _on_seq_step_started(self, idx: int, name: str) -> None:
        self._seq_progress.setValue(idx)
        self._seq_status.setText(f"步骤 / Step {idx + 1}: {name}")
        # highlight current row
        self._seq_table.selectRow(idx)

    def _on_seq_finished(self, name: str) -> None:
        self._seq_status.setText("已完成 / Completed")
        self._seq_status.setStyleSheet("font-weight: 700; color: #555;")
        self._status_seq.setText("序列 / Sequence: 空闲 / Idle")
        self._seq_pause_btn.setText("暂停\nPause")
        self._log(f"序列 [{name}] 执行完毕 / Sequence finished")

    def _on_seq_progress(self, loop: int, step: int, total: int) -> None:
        self._seq_progress.setMaximum(total)
        self._seq_progress.setValue(step)

    # -----------------------------------------------------------------------
    # Settings actions
    # -----------------------------------------------------------------------

    def _browse_save_dir(self) -> None:
        d = QFileDialog.getExistingDirectory(self, "选择数据保存目录 / Select Save Directory")
        if d:
            self._dir_edit.setText(d)

    def _save_config(self) -> None:
        for axis in AXES:
            sw = self._setting_widgets[axis]
            try:
                cc = float(sw["cc"].text())
                zo = float(sw["zo"].text())
                v = float(sw["volt"].text())
            except ValueError:
                QMessageBox.warning(self, "输入错误 / Input Error", f"{axis}轴参数格式不正确\nInvalid parameter format for {axis} axis.")
                return
            self._cfg["coil_constant"][axis] = cc  # type: ignore[index]
            self._cfg["zero_offset"][axis] = zo  # type: ignore[index]
            self._fc.set_coil_constant(axis, cc)
            self._fc.set_zero_offset(axis, zo)
            if self._fc.is_connected(axis):
                self._fc.set_voltage(axis, v)
            # update manual page zero display
            if axis in self._zero_widgets:
                self._zero_widgets[axis]["edit"].setText(f"{zo:.5f}")
        self._cfg["data_save_dir"] = self._dir_edit.text()
        poll_interval = self._poll_interval_spin.value()
        self._cfg["poll_interval_ms"] = poll_interval
        try:
            self._fc.set_poll_interval_ms(poll_interval)
        except ValueError as exc:
            QMessageBox.warning(self, "输入错误", str(exc))
            return
        save_config(self._cfg)
        self._log(f"配置已保存 / Config saved, 轮询间隔 / poll interval {poll_interval} ms")
        self._set_keyboard_status("配置已保存 / Config saved")
        self._refresh_field_visualization()

    # -----------------------------------------------------------------------
    # Recording
    # -----------------------------------------------------------------------

    def _toggle_recording(self) -> None:
        if self._recording:
            self._stop_recording()
        else:
            self._start_recording()

    def _start_recording(self) -> None:
        filename = self._record_file_edit.text()
        if not filename:
            filename = MagnetFieldRecorder.timestamp_filename()
        save_dir = self._cfg["data_save_dir"]
        filepath = str(Path(save_dir) / filename)
        try:
            self._recorder.init_file(filepath)
        except Exception as exc:
            QMessageBox.critical(self, "文件错误 / File Error", f"无法创建记录文件: {exc}\nCannot create record file: {exc}")
            return
        self._recording = True
        self._record_count = 0
        self._record_progress.setValue(0)
        interval = int(self._record_interval_combo.currentText())
        self._record_timer.start(interval)
        self._record_btn.setText("停止记录\nStop Recording")
        self._record_btn.setObjectName("dangerBtn")
        self._record_btn.style().unpolish(self._record_btn)
        self._record_btn.style().polish(self._record_btn)
        self._record_status.setText(f"正在记录 / Recording → {filepath}")
        self._status_rec.setText("记录 / Record: 开 / On")
        self._log(f"开始数据记录 / Recording started: {filepath} (间隔 / interval {interval} ms)")

    def _stop_recording(self) -> None:
        self._record_timer.stop()
        self._recorder.close()
        self._recording = False
        self._record_btn.setText("开始记录\nStart Recording")
        self._record_btn.setObjectName("successBtn")
        self._record_btn.style().unpolish(self._record_btn)
        self._record_btn.style().polish(self._record_btn)
        self._record_status.setText(f"记录已停止 / Stopped (共 {self._record_count} 行 / rows)")
        self._status_rec.setText("记录 / Record: 关 / Off")
        self._log(f"数据记录已停止 / Recording stopped (共 {self._record_count} 行 / rows)")

    def _on_record_tick(self) -> None:
        row = {}
        for a in AXES:
            status = self._fc.get_status(a)
            row[f"{a}_target_field_nT"] = status["target_field_nT"]
            row[f"{a}_total_current_mA"] = status["total_current_mA"]
            row[f"{a}_estimated_recur_current_mA"] = status["estimated_recur_current_mA"]
            row[f"{a}_estimated_field_nT"] = status["estimated_field_nT"]
        self._recorder.append_row(row)
        self._record_count += 1
        self._record_progress.setValue(self._record_count)

    # -----------------------------------------------------------------------
    # Logging
    # -----------------------------------------------------------------------

    def _setup_error_logger(self) -> None:
        errors_dir = Path(__file__).resolve().parent.parent / "Errors"
        errors_dir.mkdir(exist_ok=True)
        today = datetime.datetime.now().strftime("%Y%m%d")
        log_file = errors_dir / f"{today}.Log"
        self._error_logger = logging.getLogger("magnet_field_errors")
        self._error_logger.setLevel(logging.ERROR)
        if not self._error_logger.handlers:
            fh = logging.FileHandler(log_file, encoding="utf-8")
            fh.setFormatter(logging.Formatter("%(asctime)s  %(message)s", datefmt="%H:%M:%S"))
            self._error_logger.addHandler(fh)

    def _log(self, msg: str) -> None:
        ts = datetime.datetime.now().strftime("%H:%M:%S.%f")[:-3]
        self._log_text.append(f"[{ts}] {msg}")
        if "失败" in msg or "错误" in msg or "超时" in msg or "异常" in msg:
            self._error_logger.error(msg)

    # -----------------------------------------------------------------------
    # Close
    # -----------------------------------------------------------------------

    def closeEvent(self, event) -> None:
        if self._recording:
            self._stop_recording()
        if self._seq_engine.is_running:
            self._seq_engine.stop()
        self._fc.all_output_off()
        self._fc.disconnect_all()
        save_config(self._cfg)
        event.accept()
