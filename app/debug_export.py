from __future__ import annotations

import datetime
import json
import zipfile
from pathlib import Path


def export_debug_package(
    output_dir: Path,
    config_path: Path,
    errors_dir: Path,
    data_dir: Path,
    presets_dir: Path,
    snapshot: dict,
) -> Path:
    """Export config, logs, data, presets, and state snapshot to a zip file.

    Returns the path to the created zip file.
    """
    ts = datetime.datetime.now().strftime("%Y%m%d_%H%M%S")
    zip_path = output_dir / f"debug_{ts}.zip"

    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as zf:
        # Config
        if config_path.exists():
            zf.write(config_path, "config.xml")

        # Latest error log
        if errors_dir.is_dir():
            log_files = sorted(errors_dir.glob("*.Log"), reverse=True)
            if log_files:
                zf.write(log_files[0], f"logs/{log_files[0].name}")

        # Recent CSV data files (last 7 days)
        if data_dir.is_dir():
            cutoff = datetime.datetime.now() - datetime.timedelta(days=7)
            for csv_file in sorted(data_dir.glob("*.csv")):
                try:
                    mtime = datetime.datetime.fromtimestamp(csv_file.stat().st_mtime)
                    if mtime >= cutoff:
                        zf.write(csv_file, f"data/{csv_file.name}")
                except Exception:
                    pass

        # Presets
        if presets_dir.is_dir():
            for preset_file in presets_dir.glob("*.json"):
                try:
                    zf.write(preset_file, f"presets/{preset_file.name}")
                except Exception:
                    pass

        # Snapshot
        snapshot_json = json.dumps(snapshot, indent=2, ensure_ascii=False, default=str)
        zf.writestr("snapshot.json", snapshot_json)

    return zip_path
