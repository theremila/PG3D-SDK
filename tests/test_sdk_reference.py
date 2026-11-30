import sys
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'scripts'))
from sdk_tools.generate import generate
from sdk_tools.parser import parse_document

SOURCE = '''namespace Game.UI;
public class Screen<T> : BaseScreen
{
    [SerializeField]
    private List<T> tabs; //Field offset: 0x20
    public static bool visible; //Field offset: 0x0
    public Screen() { }
    public void Show(string label = "http://game/{}") { }
    public float Progress
    {
        get { } //Length: 8
        private set { } //Length: 12
    }
    private class Nested
    {
        internal int value; //Field offset: 0x10
    }
    public enum State : int
    {
        None = 0,
        Ready = 1,
    }
}
'''


class ReferenceTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.root = Path(self.directory.name)
        self.dump = self.root / 'dump'
        self.output = self.root / 'reference'
        self.path = self.dump / 'Assembly-CSharp/Game/UI/Screen.cs'
        self.path.parent.mkdir(parents=True)
        self.path.write_text(SOURCE)

    def test_exact_signatures_attributes_offsets_and_nested_owners(self):
        document = parse_document(self.path.relative_to(self.dump), SOURCE)
        fields = {d.name: d for d in document.declarations if d.kind == 'field'}
        self.assertEqual(fields['tabs'].owner, 'Game.UI.Screen<T>')
        self.assertEqual(fields['tabs'].attributes, ('[SerializeField]',))
        self.assertEqual(fields['tabs'].offset, 0x20)
        self.assertIn('static bool', fields['visible'].signature)
        self.assertEqual(fields['visible'].offset, 0)
        self.assertEqual(fields['value'].owner, 'Game.UI.Screen<T>.Nested')
        methods = [d for d in document.declarations if d.kind == 'method']
        self.assertEqual([d.name for d in methods], ['Screen', 'Show'])
        self.assertIn('http://game/{}', methods[1].signature)
        accessors = [d for d in document.declarations if d.kind == 'accessor']
        self.assertEqual([d.owner for d in accessors], ['Game.UI.Screen<T>.Progress'] * 2)
        self.assertEqual([d.name for d in document.declarations if d.kind == 'enum_value'], ['None', 'Ready'])

    def test_constant_initializer_does_not_replace_the_field_name(self):
        source = SOURCE.replace('public static bool visible;',
                                'public const string visible = "folder name // backup";')
        document = parse_document(self.path.relative_to(self.dump), source)
        constant = next(d for d in document.declarations if d.name == 'visible')
        self.assertEqual(constant.kind, 'field')
        self.assertEqual(constant.offset, 0)
        self.assertIn('folder name // backup', constant.signature)

    def test_generated_fields_omit_initializer_values_but_keep_enum_values(self):
        source = SOURCE.replace('public static bool visible;',
                                'public const string visible = "opaque-constant-value";')
        self.path.write_text(source)
        generate(self.dump, self.output)
        header = (self.output / 'Assembly-CSharp/Game/UI/Screen.h').read_text()
        self.assertNotIn('opaque-constant-value', header)
        self.assertIn('public const string visible;', header)
        self.assertIn('Ready = 1', header)

    def test_type_words_in_default_strings_are_not_type_declarations(self):
        source = SOURCE.replace('http://game/{}', 'class Fake {}')
        document = parse_document(self.path.relative_to(self.dump), source)
        show = next(d for d in document.declarations if d.name == 'Show')
        self.assertEqual(show.kind, 'method')

    def test_generation_is_deterministic_and_check_does_not_write(self):
        self.assertEqual(generate(self.dump, self.output)[0], 1)
        before = {p: p.read_bytes() for p in self.output.rglob('*.h')}
        generate(self.dump, self.output, check=True)
        self.path.write_text(SOURCE.replace('Ready = 1', 'Ready = 2'))
        with self.assertRaisesRegex(ValueError, 'stale'):
            generate(self.dump, self.output, check=True)
        self.assertEqual(before, {p: p.read_bytes() for p in self.output.rglob('*.h')})

    def test_removed_type_is_pruned_without_deleting_unrelated_files(self):
        extra = self.dump / 'Assembly-CSharp/Removed.cs'
        extra.write_text('internal class Removed\n{\n}\n')
        generate(self.dump, self.output)
        manual = self.output / 'manual.h'
        manual.write_text('// user-owned\n')
        extra.unlink()
        generate(self.dump, self.output)
        self.assertFalse((self.output / 'Assembly-CSharp/Removed.h').exists())
        self.assertEqual(manual.read_text(), '// user-owned\n')

    def test_empty_dump_and_non_generated_collision_are_rejected(self):
        self.path.unlink()
        with self.assertRaisesRegex(ValueError, 'No Cpp2IL'):
            generate(self.dump, self.output)
        self.path.write_text(SOURCE)
        collision = self.output / 'Assembly-CSharp/Game/UI/Screen.h'
        collision.parent.mkdir(parents=True)
        collision.write_text('// do not overwrite\n')
        with self.assertRaisesRegex(ValueError, 'non-generated'):
            generate(self.dump, self.output)
        self.assertEqual(collision.read_text(), '// do not overwrite\n')

    def test_generated_headers_compile_as_cpp17(self):
        compiler = shutil.which('c++') or shutil.which('clang++')
        if not compiler:
            self.skipTest('C++ compiler unavailable')
        source = SOURCE.replace('http://game/{}', 'value\x00tail')
        self.path.write_text(source)
        generate(self.dump, self.output)
        unit = self.root / 'sample.cpp'
        unit.write_text('#include "reference/index.h"\n#include "reference/Assembly-CSharp/Game/UI/Screen.h"\n')
        import hashlib
        identity = hashlib.sha256(self.path.relative_to(self.dump).as_posix().encode()).hexdigest()[:20]
        document = parse_document(self.path.relative_to(self.dump), source)
        index, entry = next((i, d) for i, d in enumerate(document.declarations) if d.name == 'Show')
        with unit.open('a') as stream:
            stream.write(f'static_assert(pg3d::sdk_reference::file_{identity}::declarations[{index}].signature.size() == {len(entry.signature.encode())});\n')
        subprocess.run([compiler, '-std=c++17', '-fsyntax-only', str(unit)], check=True, capture_output=True)


if __name__ == '__main__':
    unittest.main()
