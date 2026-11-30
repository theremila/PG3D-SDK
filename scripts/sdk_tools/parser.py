"""Read Cpp2IL DiffableCs declarations without inferring native layout or ABI."""
import re
from .model import Declaration, Document

TYPE = re.compile(r'^(?:(?:public|private|internal|protected|sealed|abstract|static|readonly|partial|unsafe|ref|new)\s+)*(class|struct|interface|enum)\s+([^\s:{]+)')
OFFSET = re.compile(r'//Field offset: (0x[0-9A-Fa-f]+)(?:\s*\|\|.*)?\s*$')
QUOTED = re.compile(r'"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'')


def parse_document(path, source):
    namespace = ''
    declarations = []
    owners = []
    attributes = []
    pending = None
    depth = 0

    def owner():
        return '.'.join(filter(None, [namespace, *(entry[1] for entry in owners)]))

    def add(kind, name, signature, line, offset=-1):
        declarations.append(Declaration(owner(), kind, name, signature,
                                        tuple(attributes), line, offset))
        attributes.clear()

    for number, raw in enumerate(source.splitlines(), 1):
        line = raw.strip()
        if not line or line.startswith('//'):
            continue
        if line.startswith('namespace '):
            namespace = line[len('namespace '):].rstrip(';')
            continue
        if line.startswith('['):
            attributes.append(line)
            continue
        kind_match = TYPE.search(line)
        offset_match = OFFSET.search(line)
        if kind_match:
            kind, name = kind_match.groups()
            add(kind, name, line, number)
            pending = (name, kind)
        elif offset_match:
            declaration = line[:offset_match.start()].strip()
            name = declaration.split(' = ', 1)[0].strip().rstrip(';').rsplit(' ', 1)[-1]
            add('field', name, line, number, int(offset_match[1], 16))
        elif '(' in line and '{ }' in line:
            prefix = line.split('(', 1)[0]
            name = prefix.rsplit(' ', 1)[-1]
            add('method', name, line, number)
        elif re.search(r'\b(?:get|set|add|remove)\s*\{', line):
            name = re.search(r'\b(get|set|add|remove)\s*\{', line)[1]
            add('accessor', name, line, number)
        elif owners and owners[-1][2] == 'enum' and line not in ('{', '}'):
            name = line.rstrip(',').split('=', 1)[0].strip()
            add('enum_value', name, line, number)
        elif line not in ('{', '}') and '{' not in line and '}' not in line:
            name = line.rsplit(' ', 1)[-1]
            kind = 'event' if ' event ' in line else 'property'
            add(kind, name, line, number)
            pending = (name, kind)

        code = QUOTED.sub('""', line).split('//', 1)[0]
        opened, closed = code.count('{'), code.count('}')
        if pending and opened:
            name, kind = pending
            owners.append((depth + 1, name, kind))
            pending = None
        depth += opened - closed
        while owners and owners[-1][0] > depth:
            owners.pop()
        if depth < 0:
            raise ValueError(f'{path}:{number}: unbalanced declaration braces')
    if depth or pending:
        raise ValueError(f'{path}: incomplete declaration block')
    return Document(path.as_posix(), path.parts[0], namespace, tuple(declarations))
