from __future__ import annotations

from dataclasses import dataclass
from typing import Iterable, Tuple


@dataclass(frozen=True)
class ShortcutSpec:
    """User-facing keyboard shortcut metadata."""

    action_id: str
    keys: str
    label: str
    page_index: int | None = None


PAGE_SHORTCUTS: Tuple[ShortcutSpec, ...] = (
    ShortcutSpec("page_connection", "Ctrl+1", "连接配置 / Connection", 0),
    ShortcutSpec("page_manual", "Ctrl+2", "手动控制 / Manual Control", 1),
    ShortcutSpec("page_vector", "Ctrl+3", "向量场 / Vector Field", 2),
    ShortcutSpec("page_sequence", "Ctrl+4", "序列自动化 / Sequence", 3),
    ShortcutSpec("page_settings", "Ctrl+5", "参数设置 / Settings", 4),
    ShortcutSpec("page_record", "Ctrl+6", "数据记录 / Data Log", 5),
    ShortcutSpec("page_log", "Ctrl+7", "日志 / Log", 6),
    ShortcutSpec("page_serial_log", "Ctrl+8", "串口日志 / Serial Log", 7),
)

ACTION_SHORTCUTS: Tuple[ShortcutSpec, ...] = (
    ShortcutSpec("scan_ports", "F5", "扫描串口 / Scan Ports"),
    ShortcutSpec("auto_detect", "Ctrl+D", "自动检测设备 / Auto Detect Devices"),
    ShortcutSpec("save_config", "Ctrl+S", "保存配置 / Save Config"),
    ShortcutSpec("connect_all", "Ctrl+Alt+C", "全部连接 / Connect All"),
    ShortcutSpec("disconnect_all", "Ctrl+Alt+X", "全部断开 / Disconnect All"),
    ShortcutSpec("estop", "Ctrl+Alt+E", "急停 / E-Stop"),
    ShortcutSpec("debug_export", "Ctrl+Alt+G", "导出诊断包 / Export Debug Package"),
    ShortcutSpec("clear_log", "Ctrl+L", "清空当前日志 / Clear Current Log"),
    ShortcutSpec("submit_page", "Ctrl+Enter", "提交本页 / Submit Page"),
    ShortcutSpec("seq_start", "Ctrl+Alt+R", "启动序列 / Start Sequence"),
    ShortcutSpec("seq_stop", "Ctrl+Alt+T", "停止序列 / Stop Sequence"),
    ShortcutSpec("seq_add_step", "Ctrl+N", "添加步骤 / Add Step"),
    ShortcutSpec("seq_delete_step", "Delete", "删除步骤 / Delete Step"),
    ShortcutSpec("seq_move_up", "Ctrl+Up", "上移步骤 / Move Step Up"),
    ShortcutSpec("seq_move_down", "Ctrl+Down", "下移步骤 / Move Step Down"),
)

ALL_SHORTCUTS: Tuple[ShortcutSpec, ...] = PAGE_SHORTCUTS + ACTION_SHORTCUTS


def shortcut_for(action_id: str) -> str:
    for spec in ALL_SHORTCUTS:
        if spec.action_id == action_id:
            return spec.keys
    raise KeyError(action_id)


def duplicate_shortcuts(specs: Iterable[ShortcutSpec] = ALL_SHORTCUTS) -> dict[str, list[str]]:
    seen: dict[str, list[str]] = {}
    for spec in specs:
        seen.setdefault(spec.keys.lower(), []).append(spec.action_id)
    return {keys: ids for keys, ids in seen.items() if len(ids) > 1}
