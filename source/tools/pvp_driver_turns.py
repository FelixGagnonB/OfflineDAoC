"""The driver's turns: how often the player's group, with a companion at the wheel, turned back from a fight
it had left alone, whether that fight was on its road, and how often it walked the same leg again.

    python source/tools/pvp_driver_turns.py <recording.jsonl> [more recordings]
    python source/tools/pvp_driver_turns.py <recording.jsonl> --each     one line for every turn

Reads a recording of an 8v8 evening (runtime/server/logs/roams) and takes the "turn" lines of a group
that one of its own drives. For each it measures, as the server does (PvpRoam.LegPassesAFight):

  the way it had left  from the middle of the group to the point it was walking to;
  the fights           each enemy group the group had "left to it" (its "draw" lines) that still fights,
                       within 12,000 units: the middle of that group and of those it fights;
  on its road          the way passes within 4,000 units of one of them (PvpRoam.PassesAFightAt).

A turn back from a fight that is not on its road is a turn for nothing. It also counts the legs that go
over a way the group walked in one of its four legs before: "back and forth between the same 2 legs".
The fights it left alone are rebuilt from the "draw" lines, so a turn may be a few units off the
server's own measure. It only reads. (docs/PVP-8V8-ROADMAP.md, M13.87.)
"""
import collections
import json
import math
import sys

PASSES_AT, KNOWN_WITHIN = 4_000, 12_000


def off_the_way(point, start, end):
    dx, dy = end[0] - start[0], end[1] - start[1]
    length = dx * dx + dy * dy
    along = 0 if length <= 0 else max(0.0, min(1.0, ((point[0] - start[0]) * dx + (point[1] - start[1]) * dy) / length))
    return math.hypot(point[0] - (start[0] + along * dx), point[1] - (start[1] + along * dy))


def read(path):
    teams, events = collections.defaultdict(list), []
    with open(path, encoding="utf-8") as lines:
        for line in lines:
            if '"k":"team"' in line:
                row = json.loads(line)
                teams[row["name"]].append(row)
            elif '"k":"ev"' in line and ('"what":"turn"' in line or '"what":"leg"' in line or '"what":"draw"' in line or '"what":"noway"' in line):
                events.append(json.loads(line))
    return teams, events


def at(rows, t):
    """The team line at or just before a moment (one is written every second)."""
    low, high = 0, len(rows) - 1
    while low < high:
        middle = (low + high + 1) // 2
        if rows[middle]["t"] <= t + 500:
            low = middle
        else:
            high = middle - 1
    return rows[low] if rows else None


def count(path, each):
    teams, events = read(path)
    driven = {event["ev"]["team"] for event in events if event["ev"]["what"] == "turn" and event["ev"].get("driven")}
    total = collections.Counter()
    for name in sorted(driven):
        left, way, legs = set(), None, []   # the groups it left to it; (from, to) it walks; the ways of its legs
        for event in events:
            what, t = event["ev"], event["t"]
            if what.get("team") != name:
                continue
            if what["what"] == "draw":
                if not what["joins"]:
                    left.add(what["other"])
            elif what["what"] == "leg":
                way = (tuple(what["from"]), tuple(what["to"]))
                total["legs"] += 1
                if frozenset(way) in legs[-4:]:
                    total["again"] += 1
                legs.append(frozenset(way))
            elif what["what"] == "noway":
                way = (tuple(what["at"]), tuple(what["to"]))
            elif what["what"] == "turn" and what.get("driven"):
                me = at(teams[name], t)
                if me is None or way is None:
                    continue
                fights = []
                for other in left:
                    row = at(teams.get(other, []), t)
                    if row is None or row["alive"] == 0 or row.get("zone") != me.get("zone"):
                        continue
                    foes = [foe for foe in (at(teams.get(one, []), t) for one in row.get("fighting") or []) if foe and foe["alive"] > 0]
                    if not foes or math.hypot(row["x"] - me["x"], row["y"] - me["y"]) > KNOWN_WITHIN:
                        continue
                    both = [row] + foes
                    fights.append((sum(one["x"] for one in both) / len(both), sum(one["y"] for one in both) / len(both), other))
                here = (me["x"], me["y"])
                nearest = min(((off_the_way(fight, here, way[1]), math.hypot(fight[0] - here[0], fight[1] - here[1]), fight[2]) for fight in fights), default=None)
                on_its_road = nearest is not None and nearest[0] < PASSES_AT
                turned = what.get("turned", True)
                total["turns"] += 1
                total["turned back"] += turned
                total["turned back, fight on its road"] += turned and on_its_road
                total["turned back, fight off its road"] += turned and not on_its_road
                total["walked on"] += not turned
                if each:
                    where = "no fight it left alone is near" if nearest is None else \
                        f"the fight of {nearest[2]} is {nearest[0]:,.0f} from its way and {nearest[1]:,.0f} from the group"
                    print(f"  {t / 1000:7.1f} s  {name}: {'turns back' if turned else 'walks on'}, {where}"
                          f"{'' if on_its_road or not turned else '   <-- off its road'}")
                if turned:
                    way = (way[1], way[0])
    return driven, total


def main():
    paths = [word for word in sys.argv[1:] if not word.startswith("--")]
    if not paths:
        print(__doc__)
        return 2
    each = "--each" in sys.argv
    for path in paths:
        driven, total = count(path, each)
        print(f"{path.replace(chr(92), '/').split('/')[-1]}: {', '.join(sorted(driven)) or 'no group with a companion at the wheel turned'}")
        if not driven:
            continue
        print(f"  turns at a fight it had left alone: {total['turns']}")
        print(f"    turned back, the fight on its road (within {PASSES_AT:,} of its way): {total['turned back, fight on its road']}")
        print(f"    turned back, the fight off its road:                          {total['turned back, fight off its road']}")
        print(f"    walked on:                                                     {total['walked on']}")
        print(f"  legs: {total['legs']}, of them over a way of one of its four legs before: {total['again']}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
