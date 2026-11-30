# SDK metadata maintenance

- `dump/DiffableCs` and `references` are generated data. Search by assembly/type;
  avoid unscoped searches across the entire repository.
- Never publish raw field initializer values or decoded RVA data blobs. Import through
  `python3 scripts/import_dump.py`; the original raw dump stays in ignored `.local`.
- Regenerate headers with `python3 scripts/sdk_reference.py`. Do not hand-edit them.
- Run `python3 scripts/check.py` after changes; it verifies tests, publication
  sanitization and reference reproducibility.
- Keep binary hashes and tool provenance current. Never infer native ABI or
  gameplay equivalence from matching managed names or signatures alone.
