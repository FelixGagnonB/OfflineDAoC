"""Writes the page of every setting of pvp-weights.json, and a file with all of them at their built-in values.

    python pvp_weights_doc.py            (writes docs/PVP-8V8-SETTINGS.md and docs/pvp-weights-defaults.json)
    python pvp_weights_doc.py --check    (writes nothing; says whether the two are up to date with the code)
    python pvp_weights_doc.py --file "D:\\OfflineDAoC\\runtime\\server\\pvp-weights.json"
                                         (writes nothing; reads a settings file as the server would and says
                                          what in it the server will not take, and what it changes)

Everything is read from the source of the server (source/server/GameServer/bots/pvp): the class PvpWeights and
the classes it holds, each setting's name, its built-in value and the note written above it. Nothing is built or
run, so it can be used while the game is open. Run it again after a change to any of those classes.

A setting the code has no note for is listed under "Without a note" at the end of the run.
"""
import difflib
import glob
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
PVP = os.path.join(HERE, "..", "server", "GameServer", "bots", "pvp")
DOCS = os.path.join(HERE, "..", "..", "docs")
PAGE = os.path.join(DOCS, "PVP-8V8-SETTINGS.md")
DEFAULTS = os.path.join(DOCS, "pvp-weights-defaults.json")

PROPERTY = re.compile(r"^\s*public\s+(?!static\b)([\w<>\[\],.? ]+?)\s+(\w+)\s*\{\s*get;\s*set;\s*\}\s*(?:=\s*(.*))?$")
# Settings the file may name but that are not for a player to set.
SECTIONS, DECIMALS = set(), set()
INTERNAL = {"Drawn": "Written by the server for a set of weights it has drawn at random for one team of a match of bots. Leave it out."}


def sources():
    """Every class of the folder by name: (file, the lines of its body)."""
    found = {}
    for path in sorted(glob.glob(os.path.join(PVP, "*.cs"))):
        lines = open(path, encoding="utf-8-sig").read().splitlines()
        for i, line in enumerate(lines):
            m = re.match(r"^\s*public\s+(?:sealed\s+|static\s+)*class\s+(\w+)", line)
            if not m:
                continue
            depth, body, started = 0, [], False
            for inner in lines[i + 1:]:
                code = "" if inner.lstrip().startswith("//") else re.sub(r'"(?:[^"\\]|\\.)*"', '""', inner).split("//")[0]
                opened, closed = code.count("{"), code.count("}")
                if not started and opened:
                    started = True
                    depth += opened - closed
                    continue
                if started:
                    if depth + opened - closed <= 0:
                        break
                    body.append((depth, inner))
                    depth += opened - closed
            found[m.group(1)] = (os.path.basename(path), body, summary_above(lines, i))
    return found


def clean(note_lines):
    """The text of a /// note as one paragraph of plain Markdown."""
    text = " ".join(line.strip()[3:].strip() for line in note_lines)
    text = re.sub(r"<see(?:also)?\s+cref=\"([^\"]+)\"\s*/>", lambda m: "`" + m.group(1).split(":")[-1] + "`", text)
    text = re.sub(r"<paramref\s+name=\"([^\"]+)\"\s*/>", r"`\1`", text)
    text = re.sub(r"<c>(.*?)</c>", r"`\1`", text)
    text = re.sub(r"</?(?:summary|para|remarks)\s*/?>", " ", text)
    text = text.replace("&lt;", "<").replace("&gt;", ">").replace("&amp;", "&")
    # Outside code spans, a bare < would be read as the start of a tag.
    parts = re.split(r"(`[^`]*`)", text)
    text = "".join(part if part.startswith("`") else part.replace("<", "&lt;") for part in parts)
    return re.sub(r"\s+", " ", text).strip()


def summary_above(lines, index):
    note = []
    i = index - 1
    while i >= 0 and lines[i].lstrip().startswith("///"):
        note.insert(0, lines[i])
        i -= 1
    return clean(note)


def to_json(kind, initial):
    """The built-in value of a setting as JSON would write it."""
    kind = kind.strip()
    if initial is None:
        return False if kind == "bool" else 0 if kind in ("int", "double", "long") else None
    if kind in ("bool", "int", "long", "double", "string"):
        initial = re.sub(r"\s*//[^\n]*", "", initial)
    initial = initial.strip().rstrip(";").strip()
    if kind == "bool":
        return initial == "true"
    if kind in ("int", "long"):
        return int(initial.replace("_", ""))
    if kind == "double":
        value = float(initial.replace("_", ""))
        return int(value) if value == int(value) else value
    if kind == "string":
        return json.loads(initial)
    text = re.sub(r"//[^\n]*", "", initial)
    text = re.sub(r"nameof\(\s*[\w.]*?(\w+)\s*\)", r'"\1"', text)
    text = re.sub(r"new\s*(?:\(\))?\s*(?=\{)", "", text)
    text = re.sub(r"\[\s*(\"[^\"]+\")\s*\]\s*=", r"\1:", text)
    text = re.sub(r"(?<=\d)_(?=\d)", "", text)
    text = re.sub(r",(\s*[}\]])", r"\1", text)
    return json.loads(text)


def ended(initial):
    code = re.sub(r"//[^\n]*", "", initial).rstrip()
    return code.endswith(";") and code.count("{") == code.count("}") and code.count("[") == code.count("]")


def settings_of(name, classes):
    """The settings of a class in the order they are written: (name, type, value, note)."""
    _, body, _ = classes[name]
    result, note, aside, i, under = [], [], [], 0, None
    while i < len(body):
        depth, line = body[i]
        stripped = line.strip()
        if depth != 1:
            i += 1
            continue
        if stripped.startswith("///"):
            note.append(line)
            under = None
            i += 1
            continue
        if stripped.startswith("//"):
            # A plain comment above a setting stands in for a note when it has none.
            aside.append("/" + stripped)
            i += 1
            continue
        m = PROPERTY.match(line)
        if m:
            kind, key, initial = m.group(1), m.group(2), m.group(3)
            after = re.search(r";\s*//\s*(.+)$", line)
            if not note and (aside or after):
                note = aside + (["/// " + after.group(1)] if after else [])
            # A value written over several lines: to the line of code that ends it, with every brace closed.
            while initial is not None and i + 1 < len(body) and not ended(initial):
                i += 1
                initial += "\n" + body[i][1]
            text = clean(note)
            if text and not text.startswith("*("):
                # A comment at the end of a line is often a few words: as a sentence.
                text = text[:1].upper() + text[1:] + ("" if text[-1] in ".!?:)\"" else ".")
            if not text and under is not None:
                text = f"*(No note of its own in the code: it is written under `{under}`, whose note may speak of it.)*"
            result.append((key, kind.strip(), None if kind.strip() in classes else to_json(kind, initial), text))
            if not text.startswith("*(No note"):
                under = key  # the nearest setting above that has a note
        if stripped and not stripped.startswith("["):
            note, aside = [], []
        if not stripped or (not m and not stripped.startswith("[")):
            under = None  # an empty line or anything else between two settings parts them
        i += 1
    return result


def shown(value):
    return json.dumps(value, ensure_ascii=False)


def build():
    classes = sources()
    root = settings_of("PvpWeights", classes)
    sections = [(key, kind) for key, kind, _, _ in root if kind in classes]
    plain = [(key, kind, value, note) for key, kind, value, note in root if kind not in classes]

    defaults, without, count = {}, [], 0
    SECTIONS.update(key for key, _ in sections)
    for prefix, name in [("", "PvpWeights")] + [(key + ".", kind) for key, kind in sections]:
        DECIMALS.update(prefix + key for key, kind, _, _ in settings_of(name, classes) if kind == "double")
    page = [HEADER]

    page.append("## Contents\n")
    page.append("| In the file | Settings | What it is |")
    page.append("|---|---|---|")
    page.append(f"| [At the top](#at-the-top) | {sum(1 for key, *_ in plain if key not in INTERNAL)} | The scored choice of a cast: what each class leans to, and what each situation adds or takes. |")
    for key, kind in sections:
        own = settings_of(kind, classes)
        about = classes[kind][2]
        about = re.sub(r"^Part of `PvpWeights`:\s*", "", about)
        first = re.split(r"(?<=\.)\s", about, maxsplit=1)[0] if about else ""
        first = first[:1].upper() + first[1:]
        page.append(f"| [`{key}`](#{key.lower()}) | {len(own)} | {first} |")
    page.append("")

    def write(prefix, entries, target):
        nonlocal count
        for key, kind, value, note in entries:
            if key in INTERNAL:
                page.append(f"- **`{key}`** (not a setting). {INTERNAL[key]}")
                continue
            count += 1
            target[key] = value
            if not note or note.startswith("*(No note"):
                without.append(prefix + key)
            long = isinstance(value, (dict, list)) and len(shown(value)) > 60
            head = f"- **`{key}`**" + ("" if long else f" = `{shown(value)}`")
            page.append(head + (". " + note if note else ". *(The code has no note for this one; its name is all there is.)*"))
            if long:
                page.append("")
                page.append("  ```json")
                for row in json.dumps({key: value}, indent=2, ensure_ascii=False).splitlines():
                    page.append("  " + row)
                page.append("  ```")

    page.append("## At the top\n")
    page.append("Written straight inside the outer braces: `{\"MinScore\": 60}`.\n")
    write("", plain, defaults)
    page.append("")

    for key, kind in sections:
        source, _, about = classes[kind]
        page.append(f"## {key}\n")
        page.append(f"In the file: `{{\"{key}\": {{ ... }}}}`. In the code: `{kind}`, `bots/pvp/{source}`.\n")
        if about:
            page.append(about + "\n")
        defaults[key] = {}
        write(key + ".", settings_of(kind, classes), defaults[key])
        page.append("")

    text = "\n".join(page).replace("@COUNT@", f"{count:,}").rstrip() + "\n"
    return text, json.dumps(defaults, indent=2, ensure_ascii=False) + "\n", without, count


HEADER = """# 8v8: every setting of `pvp-weights.json`

Written by `source/tools/pvp_weights_doc.py` from the server's source; do not edit by hand. Run the tool again
after a change to the code (it builds nothing, so it can run while the game is open). This page lists all
@COUNT@ settings with the value that is built in and the note the code has for each; the notes were written for
whoever changes the code, so they name methods and roadmap steps. The few settings you are most likely to want,
in plain words, are in [PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md), *Changing a number without building*; the
other files beside the server are in [SETTINGS-FILES.md](SETTINGS-FILES.md).

## How the file works

- **Where:** `runtime\\server\\pvp-weights.json` of an install (`D:\\OfflineDAoC\\runtime\\server` for the game you
  play). The file is optional: without it every setting has its built-in value.
- **What goes in it:** only the settings you want to change. Anything the file does not name keeps its built-in
  value, so a later build that changes a built-in value still reaches you.

      {
        "MinScore": 50,
        "Real": { "EveningGroups": 12, "RealmPointRate": 5 },
        "Plan": { "Enabled": false }
      }

- **Spelling:** plain JSON. Names are exactly as written here, capitals included (`"real"` is not `"Real"` and is
  passed over without a word). No comments, and no comma after the last entry of a list.
- **A file that cannot be read** (a missing brace, a comment, a word where a number belongs) is not used at all:
  every setting then has its built-in value. The server's log says so in a line that begins `8v8 play weights:`
  or `8v8 scrim weights:`, with the reason; an evening that begins by itself writes no such line.
- **When it is read:** each time an evening, a match of bots or a session begins. Restarting the server is the
  sure way to have a change in.
- **Lists are replaced whole.** A setting that is a list or a table (`AnyClass`, `Interrupt.Means`,
  `QuickCast.SpentOn`, `Real.RestsOffTheRoadBy`) is taken as you write it, so give all of it. Three tables are
  filled in by name instead: in `ClassBase`, `BuildLean` and `HealsFirstBelow` a class or build you leave out
  keeps what is built in, but a class you do name is taken as you write it, with all of its kinds.
- **The kinds of guild start from this file.** A decent team plays by these settings as they are. Every other
  kind (bad, clingy, adder, hunter, strong, elite) plays by a copy of them with that kind's habits written over
  some: a bad group, for one, has `Peel.Enabled` false and `Kill.Assists` false whatever the file says. Which
  settings each kind writes over is in `bots/pvp/PvpStyles.cs`, and is not in any file.
- **`Human` is the seasoned level only.** The four other levels of play (bad, casual, sharp, elite) have their
  own numbers in the code (`PvpHumanWeights.For`, `bots/pvp/PvpNotice.cs`).
- **A second file, `pvp-weights-old.json`,** is for comparing two sets of weights in matches of bots
  (`pvp_batch.py --versus`): one team fights with each. It has the same settings. Not for the game you play.
- **To check a file before you start the server:**
  `python source\\tools\\pvp_weights_doc.py --file "D:\\OfflineDAoC\\runtime\\server\\pvp-weights.json"`. It reads
  the file as the server would and says whether the server can take it, which names it will pass over (with the
  name you probably meant) and what the file changes. It builds and starts nothing.
- **All of it at the built-in values** is in [pvp-weights-defaults.json](pvp-weights-defaults.json), to copy a
  piece from. Do not put that whole file beside the server: it would hold every setting at today's value and
  hide what later builds change.

Most of these are weights: a number added to the score of one thing a bot could do, so that none is a rule by
itself. Weight tuning has been parked on the owner's word since 2026-11-22; the settings under `Real` are the
ones meant to be changed.
"""


def kind_of(value):
    return ("true or false" if isinstance(value, bool) else "a whole number" if isinstance(value, int)
            else "a number" if isinstance(value, float) else "text in quotes" if isinstance(value, str)
            else "a list in [ ]" if isinstance(value, list) else "a table in { }" if isinstance(value, dict) else "nothing")


def fits(given, built):
    """Whether the server can read this value into a setting whose built-in value is that one."""
    if built is None:
        return True
    if isinstance(built, bool) or isinstance(given, bool):
        return isinstance(built, bool) and isinstance(given, bool)
    if isinstance(built, int):
        return isinstance(given, int)
    if isinstance(built, float):
        return isinstance(given, (int, float))
    return type(given) is type(built)


def check_file(path, defaults, decimals):
    """Reads a settings file as the server does: what it cannot take, what it passes over, what it changes."""
    try:
        text = open(path, encoding="utf-8-sig").read()
    except OSError as error:
        print(f"Cannot open {path}: {error.strerror}. Without the file every setting has its built-in value.")
        return 1
    try:
        given = json.loads(text)
    except json.JSONDecodeError as error:
        print(f"NOT USED: the file is not plain JSON (line {error.lineno}, column {error.colno}: {error.msg}).")
        print("The server passes over the whole file and every setting has its built-in value.")
        return 1
    if not isinstance(given, dict):
        print("NOT USED: the file must begin with { and end with }.")
        return 1
    broken, ignored, changed, same = [], [], [], []

    def walk(prefix, mine, built, whole):
        for key, value in mine.items():
            name = prefix + key
            if key not in built:
                near = difflib.get_close_matches(key, built.keys(), 1, 0.6) or [k for k in built if k.lower() == key.lower()]
                ignored.append(f"{name}: no such setting" + (f" (did you mean {prefix}{near[0]}?)" if near else ""))
            elif isinstance(built[key], dict) and not whole and key in SECTIONS:
                if isinstance(value, dict):
                    walk(name + ".", value, built[key], False)
                else:
                    broken.append(f"{name}: must be a table in {{ }}, not {kind_of(value)}")
            elif isinstance(built[key], float) or name in decimals:
                (changed if value != built[key] else same).append((name, value, built[key])) if isinstance(value, (int, float)) and not isinstance(value, bool) \
                    else broken.append(f"{name}: must be a number, not {kind_of(value)}")
            elif not fits(value, built[key]):
                broken.append(f"{name}: must be {kind_of(built[key])}, not {kind_of(value)}")
            else:
                (changed if value != built[key] else same).append((name, value, built[key]))

    walk("", given, defaults, False)
    if broken:
        print("NOT USED: one wrong value and the server passes over the whole file.")
        for line in broken:
            print("  " + line)
    else:
        print("The server can read this file.")
    if ignored:
        print("Passed over without a word (the rest of the file still counts):")
        for line in ignored:
            print("  " + line)
    if changed:
        print("Changes from what is built in:")
        for name, value, built in changed:
            was = shown(built) if len(shown(built)) <= 80 else "see the settings page"
            print(f"  {name} = {shown(value)}   (built in: {was})")
            if name in ("ClassBase", "BuildLean", "HealsFirstBelow"):
                print("    (a class or build this table does not name keeps what is built in; one it names is taken as written)")
            elif isinstance(built, (dict, list)):
                print("    (taken whole as written: what the file leaves out of it is gone)")
    if same:
        print("Named, and the same as what is built in:")
        for name, value, _ in same:
            print(f"  {name} = {shown(value)}")
    return 1 if broken else 0


def main():
    page, defaults, without, count = build()
    if "--file" in sys.argv:
        at = sys.argv.index("--file")
        if at + 1 >= len(sys.argv):
            sys.exit("--file needs the path of a pvp-weights.json")
        sys.exit(check_file(sys.argv[at + 1], json.loads(defaults), DECIMALS))
    if "--check" in sys.argv:
        stale = [name for name, path, text in (("the page", PAGE, page), ("the defaults file", DEFAULTS, defaults))
                 if not os.path.exists(path) or open(path, encoding="utf-8").read() != text]
        print("up to date" if not stale else "out of date: " + ", ".join(stale))
        sys.exit(1 if stale else 0)
    with open(PAGE, "w", encoding="utf-8", newline="\n") as file:
        file.write(page)
    with open(DEFAULTS, "w", encoding="utf-8", newline="\n") as file:
        file.write(defaults)
    print(f"{count} settings written to {os.path.normpath(PAGE)} and {os.path.normpath(DEFAULTS)}")
    if without:
        print(f"Without a note ({len(without)}):")
        for name in without:
            print("  " + name)


if __name__ == "__main__":
    main()
