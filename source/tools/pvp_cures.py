"""Cures in recorded evenings: whether they reached a member that had the thing, and how each
nearsight on a healer or caster ended (docs/PVP-8V8-ROADMAP.md, M13.88).

    python pvp_cures.py <recording.jsonl or a folder of them> [more] [--each] [--jobs N]

Reads only; safe while the game runs. A folder stands for every .jsonl in it. Two counts, added
up over all the recordings given:

1. Every finished Cure Nearsight, Cure Mez and Cure Disease: was its target nearsighted, asleep
   or diseased in the target's snapshot when the cast began or when it ended ("had it"), or in
   neither ("had it not")? Once for every team, once for the group with the player in it, once
   for the casts at the player. Cure Poison is counted without the split: a snapshot does not
   say who is poisoned.
2. Every nearsight on a healer or a caster (by class: a fighting Friar counts as a healer here)
   and how it ended: "cured" (a Cure Nearsight cast at it finished within six seconds of its
   end), "died" with it, or "ran out" (which includes a purge and the end of the recording).
   The player by the class played, then the bots of the player's group, then every other team.

`--each` lists every nearsight on the player: recording, second, length, end, and who cured it.

A snapshot is written every second in a fight and every fifth second away from one, so a mez
or a nearsight shorter than that can be missed, and a cure that ended it is then "had it not".
Written 2026-12-13 for the owner's question "when I play a caster and get nearsighted, how man
time do I get cured?"; it found the cures cast at members that had nothing to cure.
"""
import collections, glob, json, os, re, sys
from multiprocessing import Pool

CASTERS = {"Sorcerer", "Theurgist", "Cabalist", "Wizard", "Necromancer", "Runemaster", "Spiritmaster", "Bonedancer",
           "Eldritch", "Enchanter", "Mentalist", "Animist"}
HEALERS = {"Cleric", "Friar", "Druid", "Bard", "Healer", "Shaman", "Warden"}
CURES = {"CureNearsightCustom": ("Cure Nearsight", b'"ns":true'), "CureNearsight": ("Cure Nearsight", b'"ns":true'),
         "CureMezz": ("Cure Mez", b'"mez":true'), "CureDisease": ("Cure Disease", b'"dis":true'), "CurePoison": ("Cure Poison", None)}
SNAP = re.compile(rb'"t":(\d+),"n":"([^"]*)","team":"([^"]*)"')


def scan(path):
    """One recording: its cures and its nearsights, as plain lists."""
    out = {"file": os.path.basename(path), "player": None, "cls": None, "seconds": 0, "cures": [], "begun": [], "blind": []}
    with open(path, "rb") as f:
        try:
            first = json.loads(f.readline())
        except Exception:
            return out
        mine = next((t for t in first.get("teams", []) if t.get("player")), None)
        player = (mine["name"], mine["player"]) if mine else None
        cls = {(b.get("team"), b["n"]): b.get("cls") for b in first.get("bots", [])}
        flags = {}        # (team, name) -> the flags of its newest snapshot, as the bytes of that line
        fighting = {}     # team -> True while its state is Fighting
        began = {}        # (team, healer) -> (spell type, target, had it when the cast began)
        blind = {}        # (team, name) -> the nearsight that is on it
        last = 0
        for line in f:
            if line.startswith(b'{"k":"snap"'):
                m = SNAP.search(line, 0, 200)
                if not m:
                    continue
                last = int(m.group(1))
                who = (m.group(3).decode(), m.group(2).decode())
                flags[who] = line
                ns, alive = b'"ns":true' in line, b'"alive":true' in line
                on = blind.get(who)
                if ns and alive:
                    if on is None:
                        blind[who] = {"who": who, "from": last, "fight": bool(fighting.get(who[0])), "cure": None}
                elif on is not None:
                    on["to"], on["end"] = last, "ran out" if alive else "died"
                    out["blind"].append(blind.pop(who))
            elif line.startswith(b'{"k":"begin"') or line.startswith(b'{"k":"cast"'):
                if b'"st":"Cure' not in line:
                    continue
                r = json.loads(line)
                if r.get("st") not in CURES or not r.get("d"):
                    continue
                healer, target = (r.get("team"), r["n"]), (r.get("dt") or r.get("team"), r["d"])
                mark = CURES[r["st"]][1]
                has = None if mark is None else mark in flags.get(target, b"")
                if r["k"] == "begin":
                    began[healer] = (r["st"], target, has)
                    out["begun"].append((CURES[r["st"]][0], target[0] == (player or [None])[0], target == player))
                    continue
                before = began.pop(healer, None)
                if before and before[:2] == (r["st"], target) and has is not None:
                    has = has or bool(before[2])
                out["cures"].append({"kind": CURES[r["st"]][0], "had": has, "mine": bool(player) and target[0] == player[0],
                                     "player": target == player, "fight": bool(fighting.get(target[0]))})
                if mark == b'"ns":true' and target in blind and blind[target]["cure"] is None:
                    blind[target]["cure"] = {"t": r["t"], "by": r["n"], "fight": bool(fighting.get(target[0]))}
            elif line.startswith(b'{"k":"team"'):
                r = json.loads(line)
                fighting[r.get("name")] = r.get("state") == "Fighting"
            elif line.startswith(b'{"k":"spawn"'):
                for b in json.loads(line).get("bots", []):
                    cls[(b.get("team"), b["n"])] = b.get("cls")
        for on in blind.values():
            on["to"], on["end"] = last, "ran out"
            out["blind"].append(on)
        kept = []
        for on in out["blind"]:
            own = cls.get(on["who"])
            if own not in CASTERS and own not in HEALERS:
                continue
            if on["cure"] and on["end"] != "died" and on["to"] - on["cure"]["t"] <= 6000:
                on["end"] = "cured"
            on["cls"], on["player"], on["mine"] = own, on["who"] == player, bool(player) and on["who"][0] == player[0]
            on["file"] = out["file"]
            kept.append(on)
        out["blind"] = kept
        out["player"], out["cls"], out["seconds"] = (player[1] if player else None), (cls.get(player) if player else None), last // 1000
    return out


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    jobs = int(sys.argv[sys.argv.index("--jobs") + 1]) if "--jobs" in sys.argv else 4
    if "--jobs" in sys.argv:
        args.remove(sys.argv[sys.argv.index("--jobs") + 1])
    files = []
    for a in args:
        files += sorted(glob.glob(os.path.join(a, "*.jsonl"))) if os.path.isdir(a) else [a]
    if not files:
        print(__doc__)
        return 1
    if len(files) > 2 and jobs > 1:
        with Pool(jobs) as pool:
            results = pool.map(scan, files)
    else:
        results = [scan(path) for path in files]
    played = [r for r in results if r["player"]]
    print(f"{len(files)} recordings, {sum(r['seconds'] for r in results) / 3600:.1f} hours; {len(played)} with a player, "
          f"{sum(r['seconds'] for r in played) / 3600:.1f} hours")

    cures = [c for r in results for c in r["cures"]]
    begun = [b for r in results for b in r["begun"]]
    for title, pick, pick_begun in (("every team", lambda c: True, lambda b: True),
                                    ("the group with the player", lambda c: c["mine"], lambda b: b[1]),
                                    ("cast at the player", lambda c: c["player"], lambda b: b[2])):
        rows = [c for c in cures if pick(c)]
        if not rows:
            continue
        print(f"\nCures, {title}:")
        print(f"  {'':16}{'begun':>7}{'finished':>10}{'had it':>8}{'had it not':>12}{'in a fight':>12}")
        for kind in ("Cure Nearsight", "Cure Mez", "Cure Disease", "Cure Poison"):
            of = [c for c in rows if c["kind"] == kind]
            started = sum(1 for b in begun if b[0] == kind and pick_begun(b))
            if not of and not started:
                continue
            had = ["-", "-"] if kind == "Cure Poison" else [sum(1 for c in of if c["had"]), sum(1 for c in of if not c["had"])]
            print(f"  {kind:16}{started:>7}{len(of):>10}{had[0]:>8}{had[1]:>12}{sum(1 for c in of if c['fight']):>12}")

    blind = [b for r in results for b in r["blind"]]
    groups = collections.OrderedDict()
    for b in blind:
        if b["player"]:
            groups.setdefault(f"the player, as {b['cls']}", []).append(b)
    for b in blind:
        if b["player"] and b["cls"] in CASTERS:
            groups.setdefault("the player, on every caster", []).append(b)
    groups["the bots of the player's group"] = [b for b in blind if b["mine"] and not b["player"]]
    groups["the bots of every other team"] = [b for b in blind if not b["mine"]]
    print("\nNearsight on healers and casters, and how it ended:")
    print(f"  {'':34}{'times':>7}{'cured':>7}{'died':>7}{'ran out':>9}{'median s':>10}")
    for name, rows in groups.items():
        if not rows:
            continue
        ends = collections.Counter(b["end"] for b in rows)
        lengths = sorted((b["to"] - b["from"]) // 1000 for b in rows)
        print(f"  {name:34}{len(rows):>7}{ends['cured']:>7}{ends['died']:>7}{ends['ran out']:>9}{lengths[len(lengths) // 2]:>10}")

    if "--each" in sys.argv:
        print("\nEvery nearsight on the player:")
        for b in blind:
            if b["player"]:
                cure = b["cure"] if b["end"] == "cured" else None
                print(f"  {b['file'][:15]}  {b['cls']:13} second {b['from'] // 1000:>5}, {(b['to'] - b['from']) // 1000:>3} s, {b['end']}"
                      + (f" by {cure['by']} after {(cure['t'] - b['from']) // 1000} s" if cure else ""))
    return 0


if __name__ == "__main__":
    sys.exit(main())
