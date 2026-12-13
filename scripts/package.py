#!/usr/bin/env python3
"""Build a portable release archive for one runtime identifier."""

import argparse
import plistlib
import re
import shutil
import sys
import tarfile
import tempfile
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def add_docs(target: Path) -> None:
    for name in ("README.md", "LICENSE.md"):
        shutil.copy2(ROOT / name, target / name)


def build_macos_app(publish: Path, package_root: Path, version: str) -> None:
    contents = package_root / "CleanLocker.app" / "Contents"
    macos = contents / "MacOS"
    shutil.copytree(publish, macos)
    (macos / "CleanLocker").chmod(0o755)

    bundle_version = ".".join(re.findall(r"\d+", version)[:3]) or "1.0"
    info = {
        "CFBundleDisplayName": "CleanLocker",
        "CFBundleExecutable": "CleanLocker",
        "CFBundleIdentifier": "app.cleanlocker",
        "CFBundleInfoDictionaryVersion": "6.0",
        "CFBundleName": "CleanLocker",
        "CFBundlePackageType": "APPL",
        "CFBundleShortVersionString": version,
        "CFBundleVersion": bundle_version,
        "LSApplicationCategoryType": "public.app-category.utilities",
        "LSMinimumSystemVersion": "11.0",
        "NSHighResolutionCapable": True,
    }
    with open(contents / "Info.plist", "wb") as stream:
        plistlib.dump(info, stream)


def write_zip(package_root: Path, archive: Path) -> None:
    with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
        for path in sorted(package_root.rglob("*")):
            arcname = Path(package_root.name) / path.relative_to(package_root)
            if path.is_dir():
                info = zipfile.ZipInfo(f"{arcname.as_posix()}/")
                info.external_attr = (path.stat().st_mode & 0xFFFF) << 16 | 0x10
            else:
                info = zipfile.ZipInfo.from_file(path, arcname.as_posix())
                info.external_attr = (path.stat().st_mode & 0xFFFF) << 16
            info.create_system = 3
            if path.is_dir():
                zf.writestr(info, b"")
            else:
                zf.writestr(info, path.read_bytes(), compress_type=zipfile.ZIP_DEFLATED, compresslevel=9)


def write_tar(package_root: Path, archive: Path) -> None:
    with tarfile.open(archive, "w:gz") as tf:
        tf.add(package_root, arcname=package_root.name, recursive=True)


def verify(archive: Path, package_root: Path, rid: str) -> None:
    expected = f"{package_root.name}/CleanLocker"
    if rid.startswith("win-"):
        expected += ".exe"
    elif rid.startswith("osx-"):
        expected = f"{package_root.name}/CleanLocker.app/Contents/MacOS/CleanLocker"

    if archive.suffix == ".zip":
        with zipfile.ZipFile(archive) as zf:
            info = zf.getinfo(expected)
            if rid.startswith(("linux-", "osx-")) and not info.external_attr >> 16 & 0o111:
                raise SystemExit(f"{expected} is not executable inside {archive.name}")
    else:
        with tarfile.open(archive) as tf:
            member = tf.getmember(expected)
            if not member.mode & 0o111:
                raise SystemExit(f"{expected} is not executable inside {archive.name}")


def normalize_modes(package_root: Path) -> None:
    for path in [package_root, *package_root.rglob("*")]:
        if path.is_symlink():
            continue
        if path.is_dir():
            path.chmod(0o755)
        elif path.name in ("CleanLocker", "CleanLocker.exe"):
            path.chmod(0o755)
        else:
            path.chmod(0o644)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("rid")
    parser.add_argument("version")
    parser.add_argument("publish_dir", type=Path)
    parser.add_argument("dist_dir", type=Path)
    args = parser.parse_args()

    if not re.fullmatch(r"[0-9A-Za-z._-]+", args.version):
        raise SystemExit(f"unsupported version: {args.version}")
    if not (args.publish_dir / ("CleanLocker.exe" if args.rid.startswith("win-") else "CleanLocker")).is_file():
        raise SystemExit(f"no executable in {args.publish_dir}")

    args.dist_dir.mkdir(parents=True, exist_ok=True)
    package_name = f"CleanLocker-{args.version}-{args.rid}"
    suffix = ".zip" if args.rid.startswith(("win-", "osx-")) else ".tar.gz"
    archive = args.dist_dir / f"{package_name}{suffix}"

    staging = Path(tempfile.mkdtemp(prefix="cleanlocker-package-"))
    try:
        package_root = staging / package_name
        package_root.mkdir()

        if args.rid.startswith("osx-"):
            build_macos_app(args.publish_dir, package_root, args.version)
        else:
            shutil.copytree(args.publish_dir, package_root, dirs_exist_ok=True)
            if not args.rid.startswith("win-"):
                (package_root / "CleanLocker").chmod(0o755)

        add_docs(package_root)
        normalize_modes(package_root)
        write_zip(package_root, archive) if suffix == ".zip" else write_tar(package_root, archive)
        verify(archive, package_root, args.rid)
    finally:
        shutil.rmtree(staging)

    print(f"{archive} ({archive.stat().st_size} bytes)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
