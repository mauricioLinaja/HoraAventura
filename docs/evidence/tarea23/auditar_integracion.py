"""Verifica los FBX aprobados y sus instancias en las escenas de Unity."""

from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import re


repo = Path(__file__).resolve().parents[3]
assets = repo / "Assets/_HoraAventura"
props = assets / "Art/Props/FracturedRealms"
manifest_path = repo / "docs/evidence/tarea22/qa_geometria.json"
manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))

models = sorted(props.glob("*.fbx"))
prefabs = sorted((props / "Prefabs").glob("*.prefab"))
assert len(models) == len(prefabs) == 16
assert {model.stem for model in models} == {prefab.stem for prefab in prefabs}

expected_hashes = {
    model["name"] + ".fbx": model["fbx"]["sha256"] for model in manifest["models"]
}
actual_hashes = {model.name: sha256(model.read_bytes()).hexdigest() for model in models}
assert actual_hashes == expected_hashes, "Los FBX difieren del manifiesto aprobado."

prefab_names = {}
for prefab in prefabs:
    metadata = prefab.with_suffix(".prefab.meta").read_text(encoding="utf-8")
    guid = re.search(r"(?m)^guid: ([a-f0-9]+)$", metadata).group(1)
    prefab_names[guid] = prefab.stem

materials = sorted((props / "Materials").glob("*.mat"))
material_texts = [material.read_text(encoding="utf-8") for material in materials]
emissive = sum(bool(re.search(r"(?m)^  - _EMISSION$", text)) for text in material_texts)
transparent = sum(
    bool(re.search(r"(?m)^  - _SURFACE_TYPE_TRANSPARENT$", text))
    for text in material_texts
)

placement = {}
indicators = {}
for scene in sorted((assets / "Scenes").rglob("*.unity")):
    yaml = scene.read_text(encoding="utf-8-sig")
    prefab_guids = re.findall(
        r"(?m)^  m_SourcePrefab: \{fileID: \d+, guid: ([a-f0-9]+), type: 3\}$", yaml
    )
    instances = Counter(prefab_names[guid] for guid in prefab_guids if guid in prefab_names)
    if instances:
        placement[scene.stem] = dict(sorted(instances.items()))
    indicators[scene.stem] = len(re.findall(r"(?m)^  m_Name: Indicador$", yaml))

assert sum(placement["MundoOoo"].values()) == 110, placement["MundoOoo"]
assert sum(sum(scene.values()) for scene in placement.values()) == 130, placement
assert not any(indicators.values()), indicators

report = {
    "models": len(models),
    "prefabs": len(prefabs),
    "materials": len(materials),
    "emissiveMaterials": emissive,
    "transparentMaterials": transparent,
    "instancesByScene": placement,
    "primitiveIndicatorObjects": indicators,
    "hashes": actual_hashes,
}
print(json.dumps(report, indent=2, ensure_ascii=False))
