from pathlib import Path
from .headers import PREAMBLE, render_header, render_index, render_types
from .parser import parse_document


def generate(dump, output, check=False, assemblies=()):
    paths = sorted(path for path in dump.rglob('*.cs')
                   if not assemblies or path.relative_to(dump).parts[0] in assemblies)
    if not paths:
        raise ValueError(f'No Cpp2IL declarations found in {dump}')
    files = []
    expected = set()
    stale = []
    count = 0

    def emit(relative, content):
        expected.add(relative)
        target = output / relative
        if check:
            if not target.is_file() or target.read_text() != content:
                stale.append(str(relative))
        else:
            if target.is_file() and not target.read_text().startswith(PREAMBLE):
                raise ValueError(f'Refusing to overwrite non-generated file: {target}')
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(content)

    for path in paths:
        document = parse_document(path.relative_to(dump), path.read_text(errors='replace'))
        relative, header = render_header(document)
        emit(Path(relative), header)
        files.append((document.assembly, relative, len(document.declarations)))
        count += len(document.declarations)
    emit(Path('reference.h'), render_types())
    emit(Path('index.h'), render_index(files))
    for target in output.rglob('*.h'):
        if target.relative_to(output) not in expected and target.read_text().startswith(PREAMBLE):
            if check:
                stale.append(str(target.relative_to(output)))
            else:
                target.unlink()
    if stale:
        raise ValueError(f'SDK references are stale ({len(stale)} files): ' + ', '.join(stale[:8]))
    return len(files), count
