import importlib.util
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'scripts'))
from sdk_tools.sanitize import sanitize_source

spec = importlib.util.spec_from_file_location('dump_import', Path(__file__).resolve().parents[1] / 'scripts/import_dump.py')
importer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(importer)


class DumpImportTests(unittest.TestCase):
    def test_sanitization_keeps_declarations_enum_values_and_line_numbers(self):
        source = ('internal class Example\n{\n'
                  '\tprivate const string key = "opaque value // data"; //Field offset: 0x0\n'
                  '\tprivate int count; //Field offset: 0x10\n'
                  '\tpublic void Update(bool enabled = true) { }\n}\n')
        cleaned = sanitize_source(source)
        self.assertNotIn('opaque value', cleaned)
        self.assertIn('private const string key; //Field offset: 0x0', cleaned)
        self.assertIn('private int count; //Field offset: 0x10', cleaned)
        self.assertIn('Update(bool enabled = true)', cleaned)
        self.assertEqual(len(cleaned.splitlines()), len(source.splitlines()))
        self.assertEqual(sanitize_source(cleaned), cleaned)

    def test_synthetic_type_equals_is_not_an_initializer(self):
        source = ('internal class Example\n{\n'
                  '\tprivate struct __StaticArrayInitTypeSize=16\n\t{\n\t}\n'
                  '\tprivate static readonly __StaticArrayInitTypeSize=16 data; //Field offset: 0x0\n}\n')
        self.assertEqual(sanitize_source(source), source)
        from sdk_tools.parser import parse_document
        parsed = parse_document(Path('Assembly/Example.cs'), source)
        field = next(d for d in parsed.declarations if d.kind == 'field')
        self.assertEqual(field.name, 'data')
        self.assertIn('__StaticArrayInitTypeSize=16', field.signature)

    def test_decoded_rva_data_is_removed_without_losing_field_type(self):
        source = ('internal class Example\n{\n'
                  '\tprivate static readonly __StaticArrayInitTypeSize=16 data; '
                  '//Field offset: 0x0 || Has Field RVA || Field RVA Decoded (hex blob): [41 42 43]\n}\n')
        cleaned = sanitize_source(source)
        self.assertIn('__StaticArrayInitTypeSize=16 data; //Field offset: 0x0', cleaned)
        self.assertNotIn('hex blob', cleaned)
        self.assertNotIn('41 42 43', cleaned)
        from sdk_tools.parser import parse_document
        parsed = parse_document(Path('Assembly/Example.cs'), cleaned)
        self.assertEqual(next(d.name for d in parsed.declarations if d.kind == 'field'), 'data')

    def test_publication_check_rejects_raw_values(self):
        check_spec = importlib.util.spec_from_file_location('metadata_check', Path(__file__).resolve().parents[1] / 'scripts/check.py')
        check_module = importlib.util.module_from_spec(check_spec)
        check_spec.loader.exec_module(check_module)
        with tempfile.TemporaryDirectory() as temporary:
            dump = Path(temporary)
            path = dump / 'Example.cs'
            source = 'private const string name = "raw value"; //Field offset: 0x0\n'
            path.write_text(source)
            with self.assertRaisesRegex(ValueError, 'field data'):
                check_module.verify_published_dump(dump)
            path.write_text(sanitize_source(source))
            self.assertEqual(check_module.verify_published_dump(dump), 1)

    def test_published_dump_has_one_final_newline(self):
        source = 'internal class Example\n{\n\t  \n}\n\n'
        self.assertEqual(sanitize_source(source), 'internal class Example\n{\n\n}\n')

    def test_import_preserves_raw_source_and_removes_stale_declarations(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            raw, published = root / 'raw', root / 'published'
            raw.mkdir()
            source = raw / 'Example.cs'
            original = 'private const int count = 42; //Field offset: 0x0\n'
            source.write_text(original)
            published.mkdir()
            (published / 'Stale.cs').write_text('old metadata')
            self.assertEqual(importer.import_dump(raw, published), 1)
            self.assertEqual(source.read_text(), original)
            self.assertNotIn('42', (published / 'Example.cs').read_text())
            self.assertFalse((published / 'Stale.cs').exists())
            with self.assertRaisesRegex(ValueError, 'overlap'):
                importer.import_dump(raw, raw / 'nested')
            with self.assertRaisesRegex(ValueError, 'overlap'):
                importer.import_dump(raw, raw)


if __name__ == '__main__':
    unittest.main()
