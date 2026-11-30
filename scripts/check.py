#!/usr/bin/env python3
"""Verify tools, published declaration policy and generated references."""
from pathlib import Path
import subprocess
import sys
from sdk_tools.generate import generate
from sdk_tools.sanitize import sanitize_source

ROOT = Path(__file__).resolve().parents[1]


def verify_published_dump(dump):
    paths = sorted(dump.rglob('*.cs'))
    if not paths:
        raise ValueError('Published dump is missing')
    invalid = []
    for path in paths:
        source = path.read_text()
        if sanitize_source(source) != source:
            invalid.append(str(path.relative_to(dump)))
    if invalid:
        raise ValueError('Published dump contains field data; run import_dump.py: ' + ', '.join(invalid[:8]))
    return len(paths)


def main():
    subprocess.run([sys.executable, '-m', 'unittest', 'discover', '-s', str(ROOT / 'tests'), '-p', 'test_*.py'], check=True)
    try:
        count = verify_published_dump(ROOT / 'dump/DiffableCs')
        files, declarations = generate(ROOT / 'dump/DiffableCs', ROOT / 'references', check=True)
    except (ValueError, OSError) as error:
        raise SystemExit(str(error))
    print(f'Verified {count} published dump files and {files} reference headers ({declarations} declarations)')


if __name__ == '__main__':
    main()
