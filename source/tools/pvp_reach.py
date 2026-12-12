"""Whether a group's called target is one its members can attack (docs/PVP-8V8-ROADMAP.md, M13.84).

    python pvp_reach.py <recording.jsonl> [more recordings]

For every second a group has a kill target called: how many of those who would attack it (everyone but the
healers and the shield fighter) can attack it now, by the rule of PvpKillWeights.OutOfReach: a caster within
1,500 units of it (1,700 for the target it is on), a fighter wherever its order lets it go. Prints, for groups
of mostly casters and of mostly fighters: the call-seconds, the share in which half or more could reach the
call, the share in which nobody could, the share in which under half could while another awake enemy was in
reach of half or more, and the share of the group's own damage (no pets) that went on the call.

The classes and the distances are written into this file as they were on 2026-12-11; they are not read from
the server's weights. Written in the session of that day, for the count before the rule, and kept as it was run.
"""
import json,sys,collections,math
HEAL={'Cleric','Druid','Healer','Shaman','Friar','Warden'}; PEEL={'Paladin','Warrior','Hero'}
CAST={'Cabalist','Theurgist','Sorcerer','Wizard','Necromancer','Eldritch','Enchanter','Mentalist','Animist','Bard','Runemaster','Spiritmaster','Bonedancer'}
R,KEPT,STAY=1500,200,1000
for p in sys.argv[1:]:
    cls={}; build={}; snaps=collections.defaultdict(dict); squads=[]; teamof={}; dmg=collections.Counter(); dmgon=collections.Counter()
    kills={}
    with open(p,encoding='utf-8') as f:
        for l in f:
            if l.startswith(('{"k":"roam"','{"k":"spawn"')):
                for b in json.loads(l).get('bots',[]): cls[b['n']]=b.get('cls'); build[b['n']]=b.get('build') or ''
                continue
            if l.startswith('{"k":"snap"'):
                o=json.loads(l)
                if o['alive']: snaps[o['t']//1000][o['n']]=(o['team'],o['x'],o['y'],o['mez']); teamof[o['n']]=o['team']
            elif l.startswith('{"k":"squad"'):
                o=json.loads(l)
                if o.get('kill'): squads.append((o['t']//1000,o['team'],o['kill'],o['order'],o.get('kite'))); kills[(o['t']//1000,o['team'])]=o['kill']
            elif l.startswith('{"k":"hit"'):
                o=json.loads(l)
                if (o.get('dmg') or 0)>0 and not o.get('pet') and not o.get('dpet') and o.get('at')!=o.get('dt'):
                    k=kills.get((o['t']//1000,o['at'])) or kills.get((o['t']//1000-1,o['at']))
                    if k: dmg[o['at']]+=o['dmg']; dmgon[o['at']]+=o['dmg'] if o['d']==k else 0
    def fighter(n): return cls.get(n) not in CAST and cls.get(n) not in HEAL or 'staff' in build.get(n,'')
    tot=collections.Counter(); half=collections.Counter(); none=collections.Counter(); better=collections.Counter(); kind=collections.Counter()
    for t,team,kill,order,kite in squads:
        s=snaps.get(t) or snaps.get(t-1)
        if not s or kill not in s: continue
        mine=[(n,v) for n,v in s.items() if v[0]==team]
        att=[(n,v) for n,v in mine if cls.get(n) not in HEAL|PEEL or 'staff' in build.get(n,'')]
        soft=[v for n,v in mine if not fighter(n)]
        if not att: continue
        hx=sum(v[1] for v in soft)/len(soft) if soft else None; hy=sum(v[2] for v in soft)/len(soft) if soft else None
        def reach(en,ev,iscall):
            c=0
            for n,v in att:
                if fighter(n): c+= 1 if not(order=='Extend' and not kite and soft) or math.hypot(ev[1]-hx,ev[2]-hy)<=STAY*(1.25 if iscall else 1) else 0
                else: c+= 1 if math.hypot(v[1]-ev[1],v[2]-ev[2])<=R+(KEPT if iscall else 0) else 0
            return c
        k=reach(kill,s[kill],True); g='casters' if sum(1 for n,v in att if not fighter(n))*2>len(att) else 'fighters'
        tot[g]+=1; half[g]+=1 if k*2>=len(att) else 0; none[g]+=1 if k==0 else 0
        if k*2<len(att):
            foes=[(n,v) for n,v in s.items() if v[0]==s[kill][0] and n!=kill and not v[3]]
            if any(reach(n,v,False)*2>=len(att) for n,v in foes): better[g]+=1
    print(p.replace('\\','/').split('/')[-1])
    for g in ('casters','fighters'):
        if tot[g]: print('  groups mostly %-8s: %5d call-seconds | call in reach of half+ %3d%% | of none %3d%% | under half while another awake enemy was in reach of half+: %3d%%'%(g,tot[g],100*half[g]/tot[g],100*none[g]/tot[g],100*better[g]/tot[g]))
    D=sum(dmg.values()); print('  own damage (no pets) that went on the call, while a call stood: %d%% of %d'%(100*sum(dmgon.values())/max(1,D),D))
