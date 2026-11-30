"""Which legs of the frontier maps run through water (docs/PVP-8V8-ROADMAP.md, M13.66 follows).

    python pvp_leg_water.py [--game D:\OfflineDAoC-scrim] [--map id] [--json out.json]

Needs a scrim server that is up (start it with scrim_server.py start <game> --test). For every leg of every map it asks the
server's navigation mesh (control command leg-water) for the path a team walks, and for the path with water left out, and
prints the legs whose usual path has water in it: how much of it, the widest stretch, and whether a dry path exists and
how much longer it is. Read-only.
"""
import argparse
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pvp_batch import request  # noqa: E402


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--game", default=r"D:\OfflineDAoC-scrim")
    parser.add_argument("--map")
    parser.add_argument("--json")
    options = parser.parse_args()
    runtime = os.path.join(options.game, "runtime")
    maps = request(runtime, "roam-maps")["Data"]
    report = []
    for entry in maps:
        if options.map and entry["Id"] != options.map:
            continue
        points = entry["Points"]
        wet_legs = 0
        for a, b in entry["Ways"]:
            if a < 0 or b < 0:
                continue
            answer = request(runtime, "leg-water", Region=str(entry["Region"]), X1=str(points[a]["X"]), Y1=str(points[a]["Y"]),
                             X2=str(points[b]["X"]), Y2=str(points[b]["Y"]))
            if not answer["Ok"]:
                print(f"{entry['Id']} {a}-{b}: {answer['Error']}")
                continue
            data = answer["Data"]
            row = {"map": entry["Id"], "a": a, "b": b, "from": points[a]["Name"], "to": points[b]["Name"], **data}
            report.append(row)
            usual, dry = data.get("Usual"), data.get("Dry")
            if usual and usual["WaterSamples"] > 0:
                wet_legs += 1
                dry_text = (f"dry path {dry['Length']} (x{dry['Length'] / max(1, usual['Length']):.2f}), water {dry['WaterSamples']}"
                            if dry and dry["Reached"] else "NO dry path")
                print(f"{entry['Id']:9} {a:2}-{b:<2} {points[a]['Name']} -> {points[b]['Name']}: "
                      f"{usual['WaterSamples']} wet samples of {usual['Length']} units, widest {usual['LongestWater']}; {dry_text}", flush=True)
        print(f"== {entry['Id']}: {wet_legs} of {len(entry['Ways'])} legs have water in their path", flush=True)
    if options.json:
        with open(options.json, "w", encoding="utf-8") as handle:
            json.dump(report, handle, indent=1)


if __name__ == "__main__":
    main()
