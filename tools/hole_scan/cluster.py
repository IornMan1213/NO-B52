"""Group see-through hits into regions: per part, 0.5 m cells joined to their neighbours. Prints the regions ranked by
how much of them shows (hits x grid cell area, summed over the views), with extent and the views that see them."""
import json, sys, math
from collections import defaultdict
D = json.load(open(sys.argv[1])); SP = D['spacing']; CELL = 0.5
minviews = int(sys.argv[2]) if len(sys.argv) > 2 else 3
by = defaultdict(list)
for nm, fi, x, y, z, k, *deep in D['hits']: by[nm].append((x, y, z, k, fi))
regions = []
for nm, hs in by.items():
    cells = defaultdict(list)
    for h in hs: cells[(math.floor(h[0]/CELL), math.floor(h[1]/CELL), math.floor(h[2]/CELL))].append(h)
    seen = set()
    for c in cells:
        if c in seen: continue
        stack = [c]; seen.add(c); grp = []
        while stack:
            cc = stack.pop(); grp += cells[cc]
            for dx in (-1, 0, 1):
                for dy in (-1, 0, 1):
                    for dz in (-1, 0, 1):
                        q = (cc[0]+dx, cc[1]+dy, cc[2]+dz)
                        if q in cells and q not in seen: seen.add(q); stack.append(q)
        views = {h[3] for h in grp}
        xs = [h[0] for h in grp]; ys = [h[1] for h in grp]; zs = [h[2] for h in grp]
        from collections import Counter
        kbest = Counter(h[3] for h in grp).most_common(1)[0][0]
        regions.append(dict(part=nm, k=kbest, n=len(grp), views=len(views), area=len(grp) * SP * SP / max(len(views), 1),
                            faces=len({h[4] for h in grp}),
                            c=(round(sum(xs)/len(xs), 2), round(sum(ys)/len(ys), 2), round(sum(zs)/len(zs), 2)),
                            lo=(min(xs), min(ys), min(zs)), hi=(max(xs), max(ys), max(zs))))
regions.sort(key=lambda r: -r['n'])
tot = len(D['hits'])
print(f"{D['mode']}: {D['rays']} rays, {tot} back-face hits in {len(regions)} regions; {len(D['pinholes'])} pinhole rays")
print(f"{'part':22} {'hits':>6} {'views':>5} {'m2/view':>8} {'faces':>5}  centre (x right, y fwd, z up)   extent")
for r in regions:
    if r['views'] < minviews: continue
    print(f"{r['part']:22} {r['n']:6} {r['views']:5} {r['area']:8.3f} {r['faces']:5}  {str(r['c']):30} {r['lo']} .. {r['hi']}")
pp = defaultdict(int)
for nm, x, y, z, k in D['pinholes']: pp[(nm, round(x), round(y), round(z))] += 1
print('pinholes (nearest part, rounded spot, rays):')
for key, n in sorted(pp.items(), key=lambda t: -t[1])[:25]: print('  ', key, n)

if len(sys.argv) > 3:
    json.dump([r for r in regions if r['views'] >= minviews], open(sys.argv[3], 'w'))
