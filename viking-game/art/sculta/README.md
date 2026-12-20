# Sculta models

Source scripts for models made with Sculta (`A:\Tools\sculta`, headless; see its SKILL.md). Each script is the
model's source of truth: change the script, then export it over the Unity asset.

| Script | Unity asset | Used by |
|---|---|---|
| `shield_round.sculta` | `unity/Assets/_Wolf/Art/Models/ShieldRound.obj` | `PropModels.Shield` (Haldwick's hall walls, the raiders) |

Export (Z-up metres; Unity reads the OBJ as standing up, facing +Z, boss forward):

```
A:\Tools\sculta\target\release\sculta.exe eval --strict --scene --out shield.obj shield_round.sculta
python -I obj_for_unity.py shield.obj ..\..\unity\Assets\_Wolf\Art\Models\ShieldRound.obj
```

`obj_for_unity.py` turns each object into a group: Unity merges OBJ objects into one mesh but keeps groups apart.

The OBJ has no materials: `PropModels` paints each part by its object name (board0-6, boss, rim, grip, seams).
