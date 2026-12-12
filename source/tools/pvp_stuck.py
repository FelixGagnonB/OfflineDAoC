"""Bots stuck slow in a recorded evening (docs/PVP-8V8-ROADMAP.md, M13.86).

    python pvp_stuck.py <recording.jsonl> [more recordings]

Counts the seconds a bot travels out of combat, not rooted, not diseased, not mezzed or stunned, over half its
health, at under 45% of the speed its moving teammates have that second. Prints the bots with 45 such seconds
or more: team and build, how many seconds of how many travelling, and from which second of the evening. This is
the count that found the slow that stayed after a root (the owner's Eldritch that only walked, 2026-12-12).
None listed is the healthy answer. Written in the session of 2026-12-12 and kept as it was run.
"""
import json, sys, math, collections
for path in sys.argv[1:]:
    maxhp = {}; cls = {}; prev = {}; cur = collections.defaultdict(dict); slow = collections.Counter(); moved = collections.Counter(); bots = 0
    first = {}; last_t = None
    def flush(sec):
        for team, members in cur.items():
            sp = {n: v for n, (v, ok) in members.items() if v > 20}
            if len(sp) < 3: continue
            for n, v in sp.items():
                if not members[n][1]: continue
                others = sorted(x for m, x in sp.items() if m != n)
                med = others[len(others) // 2]
                moved[n] += 1
                if med > 150 and v < 0.45 * med:
                    slow[n] += 1; first.setdefault(n, sec)
        cur.clear()
    for line in open(path, encoding="utf-8"):
        if '"k":"spawn"' in line:
            try: r = json.loads(line)
            except Exception: continue
            for b in r.get("bots", []): maxhp[b["n"]] = b.get("hp") or 0; cls[b["n"]] = (r.get("team"), b.get("build"))
            continue
        if '"k":"snap"' not in line: continue
        try: r = json.loads(line)
        except Exception: continue
        sec = r["t"] // 1000
        if last_t is not None and sec != last_t: flush(last_t)
        last_t = sec
        n = r["n"]; p = prev.get(n)
        if p and sec - p[0] == 1 and r.get("alive"):
            v = math.hypot(r["x"] - p[1], r["y"] - p[2])
            ok = not r.get("combat") and not r.get("root") and not r.get("dis") and not r.get("mez") and not r.get("stun") and (r.get("hp") or 0) >= 0.5 * (maxhp.get(n) or 1)
            cur[r.get("team")][n] = (v, ok)
        prev[n] = (sec, r["x"], r["y"])
    flagged = [(n, c) for n, c in slow.items() if c >= 45]
    print(f"{path.split('/')[-1]}: {len(moved)} bots travelled with their group; stuck slow for 45 s or more: {len(flagged)}")
    for n, c in sorted(flagged, key=lambda e: -e[1]):
        print(f"    {cls.get(n)}: {c} s of {moved[n]} s travelling, from {first[n]} s")
