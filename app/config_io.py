from __future__ import annotations

import xml.etree.ElementTree as ET
from pathlib import Path
from typing import Dict

from core.field_controller import AXES

DEFAULT_CONFIG_PATH = Path(__file__).resolve().parent.parent / "config.xml"


def load_config(path: Path = DEFAULT_CONFIG_PATH) -> dict:
    cfg: Dict[str, object] = {
        "ports": {"X": "", "Y": "", "Z": ""},
        "baudrate": 9600,
        "idn": {"X": "", "Y": "", "Z": ""},
        "coil_constant": {"X": 143.26, "Y": 141.77, "Z": 156.15},
        "zero_offset": {"X": 0.0, "Y": 0.0, "Z": 0.0},
        "data_save_dir": "./data",
        "poll_interval_ms": 500,
    }
    try:
        tree = ET.parse(path)
        root = tree.getroot()
        ports = root.find("Commports")
        if ports is not None:
            for axis in AXES:
                node = ports.find(f"Port{axis}")
                if node is not None:
                    cfg["ports"][axis] = node.get("Port", cfg["ports"][axis])  # type: ignore[index]
                    cfg["baudrate"] = int(node.get("BaudRate", cfg["baudrate"]))  # type: ignore[arg-type]
                    cfg["idn"][axis] = node.get("Idn", cfg["idn"][axis])  # type: ignore[index]
        cc = root.find("CoilConstant")
        if cc is not None:
            for axis in AXES:
                val = cc.get(axis)
                if val is not None:
                    cfg["coil_constant"][axis] = float(val)  # type: ignore[index]
        zo = root.find("ZeroOffset")
        if zo is not None:
            for axis in AXES:
                val = zo.get(axis)
                if val is not None:
                    cfg["zero_offset"][axis] = float(val)  # type: ignore[index]
        dsd = root.find("DataSaveDir")
        if dsd is not None and dsd.text:
            cfg["data_save_dir"] = dsd.text
        poll = root.find("PollIntervalMs")
        if poll is not None and poll.text:
            cfg["poll_interval_ms"] = max(100, min(5000, int(float(poll.text))))
    except Exception:
        pass
    return cfg


def save_config(cfg: dict, path: Path = DEFAULT_CONFIG_PATH) -> None:
    root = ET.Element("Root")
    ports_el = ET.SubElement(root, "Commports")
    for axis in AXES:
        pe = ET.SubElement(ports_el, f"Port{axis}")
        pe.set("Port", cfg["ports"][axis])  # type: ignore[index]
        pe.set("BaudRate", str(cfg["baudrate"]))
        pe.set("Idn", cfg.get("idn", {}).get(axis, ""))  # type: ignore[union-attr]
    dsd = ET.SubElement(root, "DataSaveDir")
    dsd.text = str(cfg["data_save_dir"])
    poll = ET.SubElement(root, "PollIntervalMs")
    poll.text = str(int(cfg.get("poll_interval_ms", 500)))
    cc = ET.SubElement(root, "CoilConstant")
    for axis in AXES:
        cc.set(axis, f"{cfg['coil_constant'][axis]:.2f}")  # type: ignore[index]
    zo = ET.SubElement(root, "ZeroOffset")
    for axis in AXES:
        zo.set(axis, f"{cfg['zero_offset'][axis]:.5f}")  # type: ignore[index]
    tree = ET.ElementTree(root)
    ET.indent(tree, space="  ")
    tree.write(path, encoding="utf-8", xml_declaration=True)
