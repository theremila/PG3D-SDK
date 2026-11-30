#!/usr/bin/env python3
"""Generate C++17 declaration references for the complete Cpp2IL DiffableCs dump."""
import argparse
from pathlib import Path
from sdk_tools.generate import generate

ROOT = Path(__file__).resolve().parents[1]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--dump', type=Path, default=ROOT / 'dump/DiffableCs')
    parser.add_argument('--out', type=Path, default=ROOT / 'references')
    parser.add_argument('--assembly', action='append', default=[], help='Limit to a named assembly; default: all')
    parser.add_argument('--check', action='store_true', help='Check reproducibility without writing files')
    args = parser.parse_args()
    try:
        files, declarations = generate(args.dump, args.out, args.check, args.assembly)
    except (ValueError, OSError) as error:
        parser.exit(1, f'{error}\n')
    print(f'SDK references {"checked" if args.check else "generated"}: {files} headers, {declarations} declarations')


if __name__ == '__main__':
    main()
