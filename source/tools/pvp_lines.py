"""Look inside a recording: what kinds of line it has, what is in each, and the lines you ask for.

    python pvp_lines.py <recording.jsonl>                      every kind of line, how many, and its fields
    python pvp_lines.py <recording.jsonl> hit                  the fields of one kind, with an example of each
    python pvp_lines.py <recording.jsonl> hit a=Garen          the lines of that kind where a field has that value
    python pvp_lines.py <recording.jsonl> hit dt="The Black Fjord" --from 600 --to 720
    python pvp_lines.py <recording.jsonl> hit a=Garen --count st     counted by a field (here: by spell type)
    python pvp_lines.py <recording.jsonl> hit a=Garen --sum dmg --count d   a field added up, by another
    python pvp_lines.py <recording.jsonl> ev what=rest         the events of one sort
    python pvp_lines.py <recording.jsonl> any n=Garen --from 600 --to 610   every kind of line at once

    --from, --to   seconds since the evening began (a line's "t" is in milliseconds)
    --limit N      print at most N lines (default 40; 0 for all)
    --count FIELD  do not print the lines: count them by that field
    --sum FIELD    with --count: add that field up instead of counting lines

A value matches when it is the same, whatever its capitals; field~text matches when the text is anywhere in
it; field=* matches when the field has any value at all. A field of an "ev" line may be one of its inner
ones (what, team, zone, ...). Nothing is changed and nothing is started: it only reads the file.

What each kind of line and each field means is in docs/PVP-8V8-TOOLS.md.
"""
import collections
import json
import sys


def lines(path):
    with open(path, encoding="utf-8") as file:
        for raw in file:
            try:
                yield json.loads(raw)
            except json.JSONDecodeError:
                continue  # the last line of a recording that is still being written


def value_of(line, field):
    if field in line:
        return line[field]
    inner = line.get("ev")
    return inner.get(field) if isinstance(inner, dict) else None


def text(value):
    return value if isinstance(value, str) else json.dumps(value, ensure_ascii=False)


def overview(path, kind):
    kinds = collections.OrderedDict()
    for line in lines(path):
        found = kinds.setdefault(line.get("k"), [0, collections.OrderedDict()])
        found[0] += 1
        if kind and line.get("k") != kind:
            continue
        for key, value in line.items():
            empty = (None, "", [], {}, 0, False)
            if key not in found[1] or (found[1][key] in empty and value not in empty):
                found[1][key] = value
    if kind and kind not in kinds:
        sys.exit(f'No line of kind "{kind}". The kinds: ' + ", ".join(str(k) for k in kinds))
    for name, (count, fields) in kinds.items():
        if kind and name != kind:
            continue
        print(f"{name}: {count:,} lines")
        if kind:
            for key, value in fields.items():
                shown = text(value)
                print(f"    {key:<10} {shown[:120]}{' ...' if len(shown) > 120 else ''}")
        else:
            print("    " + ", ".join(fields))


def main():
    args = sys.argv[1:]
    if not args or args[0] in ("-h", "--help"):
        sys.exit(__doc__)
    path, args = args[0], args[1:]
    options = {"--from": None, "--to": None, "--limit": 40, "--count": None, "--sum": None}
    rest = []
    while args:
        arg = args.pop(0)
        if arg in options:
            if not args:
                sys.exit(f"{arg} needs a value")
            value = args.pop(0)
            options[arg] = value if arg in ("--count", "--sum") else float(value)
        else:
            rest.append(arg)
    kind = rest[0] if rest else None
    tests = []
    for word in rest[1:]:
        for sign in ("~", "="):
            if sign in word:
                field, wanted = word.split(sign, 1)
                tests.append((field, sign, wanted.lower()))
                break
        else:
            sys.exit(f'"{word}" is not field=value or field~text')
    if not tests and options["--from"] is None and options["--to"] is None and not options["--count"]:
        overview(path, kind)
        return

    def matches(line):
        if kind not in (None, "any") and line.get("k") != kind:
            return False
        seconds = (line.get("t") or 0) / 1000
        if options["--from"] is not None and seconds < options["--from"]:
            return False
        if options["--to"] is not None and seconds > options["--to"]:
            return False
        for field, sign, wanted in tests:
            value = value_of(line, field)
            if value is None:
                return False
            have = text(value).lower()
            if wanted == "*" and sign == "=":
                if value in ("", [], {}, False):
                    return False
            elif (sign == "=" and have != wanted) or (sign == "~" and wanted not in have):
                return False
        return True

    found, counts = 0, collections.Counter()
    for line in lines(path):
        if not matches(line):
            continue
        found += 1
        if options["--count"]:
            key = value_of(line, options["--count"])
            amount = value_of(line, options["--sum"]) if options["--sum"] else 1
            counts[text(key) if key is not None else "(none)"] += amount if isinstance(amount, (int, float)) and not isinstance(amount, bool) else 0
        elif not options["--limit"] or found <= options["--limit"]:
            seconds = (line.get("t") or 0) / 1000
            print(f"{seconds:8.1f}s  " + json.dumps({k: v for k, v in line.items() if k != "t" and v is not None}, ensure_ascii=False))
    if options["--count"]:
        what = f'sum of {options["--sum"]}' if options["--sum"] else "lines"
        print(f'{found:,} lines; {what} by {options["--count"]}:')
        for key, amount in counts.most_common():
            print(f"  {amount:>10,.0f}  {key}" if isinstance(amount, float) else f"  {amount:>10,}  {key}")
    else:
        more = f" (the first {int(options['--limit'])} shown; --limit 0 for all)" if options["--limit"] and found > options["--limit"] else ""
        print(f"{found:,} lines{more}")


if __name__ == "__main__":
    main()
