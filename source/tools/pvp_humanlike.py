#!/usr/bin/env python3
"""pvp_humanlike.py - behaviour profile of the 8v8 bots, per skill tier.

Reads roam recordings (logs/roams/*.jsonl) and measures behaviours that tell
a human group from a machine one, so the skill tiers can be compared with each
other (and later with human play) instead of tuned by feel.

Metrics
  mez_gap     seconds between a mez wearing off and the same caster team mezzing
              that target again (negative = recast before it wore off).
              A machine sits at ~0; a human is late and spread out.
  hopeless    for squad seconds where own_alive * 3 <= their_alive (the
              "6 dead, a bard and a druid left" case): share of those seconds
              the group still kites, still plays Engage/Push, and still holds a
              kill target. A human group has mostly given up by then.
  turns       how many of their players are alive and what is the ratio when a
              group switches to Extend or Regroup (when humans decide to leave).

Usage
  pvp_humanlike.py <file-or-folder> [...] [--json out.json] [--max-mb N]
"""
import argparse
import collections
import glob
import json
import os
import sys

TIERS = ["Bad", "Casual", "Seasoned", "Sharp", "Elite"]
MEZ_WINDOW_MS = 12000      # a recast later than this is a new situation, not a "gap"
SNAP_MAX_STEP_MS = 1500    # transitions are trusted only between ~1 Hz snaps


def pct(values, p):
    if not values:
        return None
    s = sorted(values)
    i = min(len(s) - 1, max(0, int(round((p / 100.0) * (len(s) - 1)))))
    return s[i]


def stats(values):
    if not values:
        return {"n": 0}
    return {
        "n": len(values),
        "p10": pct(values, 10), "p50": pct(values, 50), "p90": pct(values, 90),
        "mean": sum(values) / len(values),
    }


class Profile:
    def __init__(self):
        self.mez_gaps = collections.defaultdict(list)       # tier -> [seconds]
        self.hopeless = collections.defaultdict(lambda: collections.Counter())
        self.turns = collections.defaultdict(list)          # tier -> [(own, theirs, order)]
        self.files = 0


def read_file(path, prof):
    skill = {}
    mez_state = {}      # target -> [mezzed, last_t, episode_start, mezzer_pending]
    ended = {}          # target -> end time of the last trusted mez episode
    last_order = {}
    with open(path, encoding="utf-8") as fh:
        for line in fh:
            if line.startswith('{"k":"snap"'):
                o = json.loads(line)
                n, t, mez = o["n"], o["t"], bool(o.get("mez"))
                st = mez_state.get(n)
                if st is not None and st[0] and not mez and o.get("alive", True):
                    if t - st[1] <= SNAP_MAX_STEP_MS:
                        ended[n] = t           # mez ran its course
                mez_state[n] = [mez, t]
            elif line.startswith('{"k":"cast"') and '"st":"Mesmerize"' in line:
                o = json.loads(line)
                target = o.get("d")
                t_end = ended.get(target)
                if t_end is not None:
                    gap = o["t"] - t_end
                    if -MEZ_WINDOW_MS < gap < MEZ_WINDOW_MS:
                        tier = skill.get(o["team"], "?")
                        prof.mez_gaps[tier].append(gap / 1000.0)
                    # one recast answers one wear-off
                    del ended[target]
            elif line.startswith('{"k":"squad"'):
                o = json.loads(line)
                tier = skill.get(o["team"], "?")
                own, theirs = o["own"], o["theirs"]
                if own["alive"] <= 0 or theirs["alive"] <= 0:
                    continue
                hopeless = own["alive"] * 3 <= theirs["alive"] and theirs["alive"] >= 4
                if hopeless:
                    c = prof.hopeless[tier]
                    c["seconds"] += 1
                    if o.get("kite"):
                        c["kiting"] += 1
                    if o.get("order") in ("Engage", "Push"):
                        c["still_attacking"] += 1
                    if o.get("kill"):
                        c["has_kill_target"] += 1
                    if o.get("order") in ("Extend", "Regroup"):
                        c["leaving"] += 1
                prev = last_order.get(o["team"])
                if o.get("order") != prev:
                    if o.get("order") in ("Extend", "Regroup") and (own["alive"] + theirs["alive"]) > 0:
                        prof.turns[tier].append((own["alive"], theirs["alive"], o["order"]))
                    last_order[o["team"]] = o.get("order")
            elif line.startswith('{"k":"roam"'):
                hdr = json.loads(line)
                skill = {t["name"]: t.get("skill", "?") for t in hdr.get("teams", [])}
    prof.files += 1


def collect(paths, max_mb):
    files = []
    for p in paths:
        if os.path.isdir(p):
            files += sorted(glob.glob(os.path.join(p, "*.jsonl")))
        else:
            files.append(p)
    return [f for f in files if max_mb is None or os.path.getsize(f) <= max_mb * 1024 * 1024]


def report(prof):
    out = {"files": prof.files, "mez_gap_seconds": {}, "hopeless": {}, "leave_points": {}}
    print("== files analysed: %d" % prof.files)
    print("\n== mez recast gap after wear-off (seconds; a machine is ~0.0 with no spread)")
    print("%-10s %6s %7s %7s %7s %7s" % ("tier", "n", "p10", "p50", "p90", "mean"))
    for tier in TIERS + ["?"]:
        s = stats(prof.mez_gaps.get(tier, []))
        out["mez_gap_seconds"][tier] = s
        if s["n"]:
            print("%-10s %6d %7.2f %7.2f %7.2f %7.2f" % (tier, s["n"], s["p10"], s["p50"], s["p90"], s["mean"]))
    print("\n== hopeless fights (own alive x3 <= theirs alive): what the group still does")
    print("%-10s %8s %8s %10s %12s %9s" % ("tier", "seconds", "kiting", "attacking", "kill-target", "leaving"))
    for tier in TIERS + ["?"]:
        c = prof.hopeless.get(tier)
        if not c or not c["seconds"]:
            continue
        s = float(c["seconds"])
        out["hopeless"][tier] = {"seconds": c["seconds"],
                                 "kiting": c["kiting"] / s, "attacking": c["still_attacking"] / s,
                                 "kill_target": c["has_kill_target"] / s, "leaving": c["leaving"] / s}
        print("%-10s %8d %7.0f%% %9.0f%% %11.0f%% %8.0f%%" % (
            tier, c["seconds"], 100 * c["kiting"] / s, 100 * c["still_attacking"] / s,
            100 * c["has_kill_target"] / s, 100 * c["leaving"] / s))
    print("\n== when groups switch to Extend/Regroup: alive (own vs theirs) at the switch")
    print("%-10s %6s %10s %10s %12s" % ("tier", "n", "own p50", "theirs p50", "ratio p50"))
    for tier in TIERS + ["?"]:
        rows = prof.turns.get(tier, [])
        if not rows:
            continue
        ratio = [a / float(b) for a, b, _ in rows]
        out["leave_points"][tier] = {"n": len(rows), "own_p50": pct([r[0] for r in rows], 50),
                                     "theirs_p50": pct([r[1] for r in rows], 50), "ratio_p50": pct(ratio, 50)}
        print("%-10s %6d %10s %10s %12.2f" % (tier, len(rows), pct([r[0] for r in rows], 50),
                                              pct([r[1] for r in rows], 50), pct(ratio, 50)))
    return out


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("paths", nargs="+")
    ap.add_argument("--json", help="write the numbers to this file")
    ap.add_argument("--max-mb", type=float, help="skip recordings larger than this")
    a = ap.parse_args()
    prof = Profile()
    for f in collect(a.paths, a.max_mb):
        print("reading %s" % os.path.basename(f), file=sys.stderr)
        read_file(f, prof)
    result = report(prof)
    if a.json:
        with open(a.json, "w", encoding="utf-8") as fh:
            json.dump(result, fh, indent=2)


if __name__ == "__main__":
    main()
