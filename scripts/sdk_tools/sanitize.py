"""Publish declarations without embedded field initializer values."""
import re
from .parser import OFFSET


def declaration_without_initializer(signature, offset):
    declaration = signature.rsplit('//Field offset:', 1)[0].strip()
    declaration = declaration.split(' = ', 1)[0].strip().rstrip(';') + ';'
    return f'{declaration} //Field offset: 0x{offset:X}'


def sanitize_source(source):
    lines = []
    for line in source.splitlines(keepends=True):
        match = OFFSET.search(line.rstrip('\r\n'))
        if match:
            indent = re.match(r'\s*', line)[0]
            newline = '\n' if line.endswith('\n') else ''
            line = indent + declaration_without_initializer(line.strip(), int(match[1], 16)) + newline
        if not line.strip():
            line = '\n' if line.endswith('\n') else ''
        lines.append(line)
    return ''.join(lines).rstrip() + '\n'
