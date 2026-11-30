#!/usr/bin/env python3
"""Import sanitized Cpp2IL declarations; retain original raw data outside Git."""
import argparse
from pathlib import Path
from sdk_tools.sanitize import sanitize_source

ROOT = Path(__file__).resolve().parents[1]


def import_dump(source, output):
    paths = sorted(source.rglob('*.cs'))
    if not paths:
        raise ValueError(f'No Cpp2IL declarations found in {source}')
    raw = source.resolve()
    published = output.resolve()
    if raw == published or raw in published.parents or published in raw.parents:
        raise ValueError('Raw source and published output must not overlap')
    expected = set()
    for path in paths:
        relative = path.relative_to(source)
        target = output / relative
        expected.add(relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(sanitize_source(path.read_text(errors='replace')))
    for path in output.rglob('*.cs'):
        if path.relative_to(output) not in expected:
            path.unlink()
    return len(paths)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, default=ROOT / '.local/raw/DiffableCs')
    parser.add_argument('--out', type=Path, default=ROOT / 'dump/DiffableCs')
    args = parser.parse_args()
    try:
        count = import_dump(args.source, args.out)
    except (ValueError, OSError) as error:
        parser.exit(1, f'{error}\n')
    print(f'Imported {count} sanitized declaration files')


if __name__ == '__main__':
    main()
