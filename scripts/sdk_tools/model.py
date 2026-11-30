from dataclasses import dataclass


@dataclass(frozen=True)
class Declaration:
    owner: str
    kind: str
    name: str
    signature: str
    attributes: tuple[str, ...]
    line: int
    offset: int = -1


@dataclass(frozen=True)
class Document:
    path: str
    assembly: str
    namespace: str
    declarations: tuple[Declaration, ...]
