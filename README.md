# PG3D SDK references

Managed declaration dump and C++17 metadata references for Pixel Gun 3D.

## Discontinued

This repository is no longer maintained and will not receive updates for future game versions.
It stays public (unarchived) so you can still fork, star, or use it as a reference alongside [PG3D-Internal](https://github.com/theremila/PG3D-Internal).

- `dump/DiffableCs/`: all assemblies, types, members, attributes and field offsets.
- `references/`: generated headers; start with [index.h](references/index.h).
- `revision.json`: matching GameAssembly and metadata hashes.
- `provenance.json`: dump tool/version and publication policy.
- `scripts/`, `tests/`: standalone import and reference-generation tools.

Field initializer values and decoded RVA data blobs are omitted from the published dump and headers. Enum
values and parameter defaults remain. The headers describe managed metadata;
they are not callable native wrappers or C++ object layouts. No game binaries
are included. The original unmodified dump, when present locally, stays under
`.local/raw/` outside Git.

## Verify and regenerate

Python 3 is sufficient for generation. A C++17 compiler enables the header smoke test.

```sh
python3 scripts/check.py
python3 scripts/sdk_reference.py
```

To update from a new local Cpp2IL dump:

```sh
Cpp2IL --game-path "/path/to/Pixel Gun 3D PC Edition" \
  --output-as diffable-cs --output-to .local/raw
python3 scripts/import_dump.py
python3 scripts/sdk_reference.py
```

Record the new binary/metadata hashes in `revision.json` and the tool/version in
`provenance.json`. Updating metadata does not establish that the consuming SDK's
renamed bindings still have equivalent behavior.

The generator supports `--dump`, `--out`, `--assembly` and `--check`. Keep filtered
exports in a separate output directory. Generator code is MIT-licensed; see
[LICENSE](LICENSE). Extracted metadata provenance is recorded separately above.
