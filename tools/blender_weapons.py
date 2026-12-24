"""B-52 weapon models at their real size, for the weapons with no free model to use (WP8).

    blender -b --python tools/blender_weapons.py -- <out dir>        (unity/Mods/B52/WeaponModels)

Each weapon is a low-poly model built from its published dimensions: a body of revolution (fuze, nose, body, tail
cone) or a chined body for the stealthy missiles, with its fins, wings, suspension lugs, seams and paint bands.
Colours come from one small palette texture (weapon_palette.png): every face's UVs sit in the middle of its colour's
cell, so one material serves every model. Bodies are smooth-shaded; edges sharper than SharpAngle (fins, caps, chines)
are split so they stay crisp. A paint band's edges get their own ring of vertices, so bands are as wide as stated.

In Blender the nose is +Y and the top +Z. Unity's import puts the nose at -Z, so B52Weapons.SwapModel turns each
model round (checked in game: tests/ingame/b52_munition_fit.txt). The origin is the middle of the length.

Writes <code>.fbx with a mesh object "flight" (wings out) and, for weapons whose wings fold for carriage, "stowed".
B52Tools.B52Weapons swaps these in for the game munition's mesh (WeaponModel).
"""
import bpy, bmesh, glob, math, os, sys
from mathutils import Vector

OUT = sys.argv[sys.argv.index('--') + 1] if '--' in sys.argv else os.path.join(os.path.dirname(__file__), '..', 'unity', 'Mods', 'B52', 'WeaponModels')
os.makedirs(OUT, exist_ok=True)
SEG = 32                     # around a body of revolution
SharpAngle = 35.0            # deg: edges sharper than this stay hard

# ---- palette: 4 x 4 cells of 4 px
PALETTE = {
    'olive':  (0.29, 0.31, 0.22), 'white': (0.86, 0.86, 0.84), 'lgrey': (0.66, 0.68, 0.69), 'grey': (0.47, 0.49, 0.50),
    'dgrey':  (0.24, 0.25, 0.26), 'black': (0.06, 0.06, 0.06), 'yellow': (0.86, 0.68, 0.12), 'brown': (0.42, 0.26, 0.12),
    'blue':   (0.17, 0.30, 0.55), 'green': (0.22, 0.30, 0.22), 'tan': (0.58, 0.53, 0.42), 'glass': (0.10, 0.12, 0.16),
    'orange': (0.80, 0.40, 0.10), 'metal': (0.55, 0.56, 0.57), 'red': (0.60, 0.12, 0.10), 'sand': (0.72, 0.66, 0.52),
}
NAMES = list(PALETTE)
def cell_uv(c):
    i = NAMES.index(c); return ((i % 4) + 0.5) / 4, 1 - ((i // 4) + 0.5) / 4

def write_palette():
    px = 16
    img = bpy.data.images.new('weapon_palette', px, px, alpha=False)
    data = []
    for y in range(px):
        for x in range(px):
            row = 3 - (y // 4); i = row * 4 + x // 4            # image rows count from the bottom
            r, g, b = PALETTE[NAMES[i]]; data += [r, g, b, 1.0]
    img.pixels = data
    img.filepath_raw = os.path.join(OUT, 'weapon_palette.png'); img.file_format = 'PNG'; img.save()

# ---- geometry helpers (bm in metres; y forward)
def paint(bm, faces, colour):
    uvl = bm.loops.layers.uv.verify(); u, v = cell_uv(colour)
    for f in faces:
        for l in f.loops: l[uvl].uv = (u, v)

class bands:
    """colour(y): base, except the (y0, y1, colour) bands; .edges: where revolve() must put a ring for them to be crisp."""
    def __init__(self, base, *spans): self.base, self.spans = base, spans
    def __call__(self, y):
        for y0, y1, c in self.spans:
            if y0 <= y <= y1: return c
        return self.base
    @property
    def edges(self): return [e for y0, y1, _ in self.spans for e in (y0, y1)]

def r_at(prof, y):
    for (ya, ra), (yb, rb) in zip(prof, prof[1:]):
        if ya <= y <= yb: return ra + (rb - ra) * (y - ya) / max(yb - ya, 1e-9)
    return None

def revolve(bm, prof, seg=SEG, colour=lambda y: 'olive', cap_front=True, cap_back=True):
    """prof: [(y, r)] from the tail (low y) to the nose; r 0 at a tip. colour(y) picks each ring band's colour; a bands()
    colour also adds a ring at each band edge."""
    if hasattr(colour, 'edges'):
        ys = {round(y, 5) for y, _ in prof}
        for e in colour.edges:
            if prof[0][0] < e < prof[-1][0] and round(e, 5) not in ys:
                r = r_at(prof, e)
                if r is not None and r > 1e-4: prof = sorted(prof + [(e, r)], key=lambda p: p[0])
    rings = []
    for y, r in prof:
        if r <= 1e-4: rings.append([bm.verts.new((0, y, 0))])
        else: rings.append([bm.verts.new((r * math.cos(2 * math.pi * k / seg), y, r * math.sin(2 * math.pi * k / seg))) for k in range(seg)])
    for a, b, (ya, _), (yb, _) in zip(rings, rings[1:], prof, prof[1:]):
        fs = []
        if len(a) == 1 and len(b) == 1: continue
        if len(a) == 1:
            for k in range(seg): fs.append(bm.faces.new((a[0], b[(k + 1) % seg], b[k])))
        elif len(b) == 1:
            for k in range(seg): fs.append(bm.faces.new((a[k], a[(k + 1) % seg], b[0])))
        else:
            for k in range(seg): fs.append(bm.faces.new((a[k], a[(k + 1) % seg], b[(k + 1) % seg], b[k])))
        paint(bm, fs, colour((ya + yb) / 2))
    if cap_back and len(rings[0]) > 1: paint(bm, [bm.faces.new(list(rings[0]))], colour(prof[0][0]))
    if cap_front and len(rings[-1]) > 1: paint(bm, [bm.faces.new(list(reversed(rings[-1])))], colour(prof[-1][0]))

def loft(bm, sections, colour=lambda y: 'grey'):
    """sections: [(y, [(x, z), ...])] tail to nose, same point count each (a point list of 1 = a tip)."""
    rings = [[bm.verts.new((x, y, z)) for x, z in pts] for y, pts in sections]
    for (ya, _), (yb, _), a, b in zip(sections, sections[1:], rings, rings[1:]):
        n = max(len(a), len(b)); fs = []
        for k in range(n):
            if len(a) == 1: fs.append(bm.faces.new((a[0], b[(k + 1) % n], b[k])))
            elif len(b) == 1: fs.append(bm.faces.new((a[k], a[(k + 1) % n], b[0])))
            else: fs.append(bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k])))
        paint(bm, fs, colour((ya + yb) / 2))
    if len(rings[0]) > 1: paint(bm, [bm.faces.new(list(rings[0]))], colour(sections[0][0]))
    if len(rings[-1]) > 1: paint(bm, [bm.faces.new(list(reversed(rings[-1])))], colour(sections[-1][0]))

def surface(bm, root_y, root_chord, span, tip_chord, sweep, roll_deg, r0, thick=0.012, colour='olive', dihedral=0.0):
    """One fin or wing: a thin tapered plate with bevelled edges. Root leading edge at y=root_y on the body radius r0;
    spans outward at roll_deg (0 = right, 90 = up); sweep = how far back the tip's leading edge sits (negative: forward)."""
    a = math.radians(roll_deg); out = Vector((math.cos(a), 0, math.sin(a))); up = Vector((-math.sin(a), 0, math.cos(a)))
    out_d = (out + up * math.tan(math.radians(dihedral))).normalized() if dihedral else out
    base = out * r0
    le0 = base + Vector((0, root_y, 0)); te0 = le0 - Vector((0, root_chord, 0))
    le1 = base + out_d * span + Vector((0, root_y - sweep, 0)); te1 = le1 - Vector((0, tip_chord, 0))
    h = up * thick / 2
    # an airfoil-ish section: thick in the middle, thin edges (6 points round each chord)
    def sec(le, te):
        c = te - le; return [le, le + c * 0.25 + h, te - c * 0.1 + h * 0.4, te, te - c * 0.1 - h * 0.4, le + c * 0.25 - h]
    r, t = sec(le0, te0), sec(le1, te1)
    vr = [bm.verts.new(p) for p in r]; vt = [bm.verts.new(p) for p in t]
    fs = [bm.faces.new((vr[i], vr[(i + 1) % 6], vt[(i + 1) % 6], vt[i])) for i in range(6)]
    fs.append(bm.faces.new(list(reversed(vr)))); fs.append(bm.faces.new(vt))
    paint(bm, fs, colour)

def cross_fins(bm, n, root_y, root_chord, span, tip_chord, sweep, r0, start=45, **kw):
    for i in range(n): surface(bm, root_y, root_chord, span, tip_chord, sweep, start + 360 / n * i, r0, **kw)

def box(bm, centre, size, colour):
    """An axis-aligned block (lugs, sway-brace pads, scoops)."""
    cx, cy, cz = centre; sx, sy, sz = (s / 2 for s in size)
    v = [bm.verts.new((cx + x * sx, cy + y * sy, cz + z * sz)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    idx = ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))
    paint(bm, [bm.faces.new([v[i] for i in f]) for f in idx], colour)

def lugs(bm, R, spacing, y0=0.0, colour='metal'):
    """The two suspension lugs on top, `spacing` apart (14 in on 500-1,000 lb stores, 30 in on 2,000 lb ones)."""
    for y in (y0 - spacing / 2, y0 + spacing / 2):
        box(bm, (0, y, R + 0.018), (0.03, 0.05, 0.04), colour)

def ogive(L, D, nose, tail, tail_r, n_nose=8, n_tail=4, blunt=0.0, fuze=0.0):
    """Body profile, tail to nose: a boat tail of length `tail` down to tail_r, a cylinder, an ogive nose (tangent at
    the body), ending in a blunt flat of blunt*R or a fuze of radius fuze*R."""
    R = D / 2; y0 = -L / 2; prof = [(y0, tail_r)]
    for i in range(1, n_tail + 1):
        t = i / n_tail; prof.append((y0 + tail * t, tail_r + (R - tail_r) * math.sin(t * math.pi / 2)))
    prof.append((L / 2 - nose, R))
    tip = max(blunt, fuze) * R
    for i in range(1, n_nose + 1):
        t = i / n_nose
        prof.append((L / 2 - nose * (1 - t), tip + (R - tip) * math.sqrt(max(0.0, 1 - t * t))))   # elliptic-ogive to the tip
    prof[-1] = (L / 2, tip)
    if tip > 0: prof.append((L / 2 + 1e-4, 0.0))
    return prof

def nose_round(L, D, nose_len, tail, tail_r, n=8):
    """A round-nosed body (mines, B53, dispensers): an elliptical nose of length nose_len."""
    R = D / 2; y0 = -L / 2; prof = [(y0, tail_r), (y0 + tail, R), (L / 2 - nose_len, R)]
    for i in range(1, n + 1):
        t = i / n; prof.append((L / 2 - nose_len * (1 - t), R * math.sqrt(max(0.0, 1 - t * t))))
    return prof

# ---- the weapons: each a function (bm, wings) -> None; stowed: it also has a "stowed" mesh (wings folded)
MODELS = {}
def model(code, stowed=False):
    def reg(fn): MODELS[code] = (fn, stowed); return fn
    return reg

def gp_bomb(L, D, fin_span, fin_chord, lug_spacing, colour='olive', box_fin=False, seg=SEG, nose=0.42, practice=False):
    """US low-drag general-purpose bomb: a long ogive nose with a fuze, two yellow bands (the HE marking), suspension
    lugs, a conical tail with the four fins (Mk 15 / Mk 82 style), or the M117's box fin."""
    def build(bm, wings=True):
        R = D / 2; tail = L * 0.22
        c = bands(colour, (L / 2 - L * nose * 0.55, L / 2 - L * nose * 0.55 + 0.04 * L / 2.2, 'yellow'),
                  (-L / 2 + tail + 0.02, -L / 2 + tail + 0.02 + 0.04 * L / 2.2, 'yellow'),
                  (L / 2 - 0.05 * L / 2.2, L / 2 + 1, 'metal'))
        if practice: c = bands(colour, (L * 0.05, L * 0.12, 'orange'), (L / 2 - 0.05, L / 2 + 1, 'metal'))
        revolve(bm, ogive(L, D, nose=L * nose, tail=tail, tail_r=R * 0.42, fuze=0.18), seg, c)
        y = -L / 2 + fin_chord
        if box_fin:   # M117: four fins inside a square box
            cross_fins(bm, 4, y, fin_chord, fin_span, fin_chord, 0.0, R * 0.42, start=45, colour=colour)
            s = (R * 0.42 + fin_span) * 0.7071
            for ang in (0, 90, 180, 270):
                a = math.radians(ang); o = Vector((math.cos(a), 0, math.sin(a))) * s
                box(bm, (o.x, y - fin_chord / 2, o.z), (0.012 if ang in (0, 180) else 2 * s, fin_chord, 2 * s if ang in (0, 180) else 0.012), colour)
        else:
            cross_fins(bm, 4, y, fin_chord, fin_span, fin_chord * 0.42, fin_chord * 0.5, R * 0.42, start=45, colour=colour)
        if not practice: lugs(bm, R, lug_spacing)
    return build

MODELS['MK82'] = (gp_bomb(2.21, 0.273, 0.19, 0.42, 0.356), False)          # Mk 82 with the Mk 15 low-drag tail, 14 in lugs
MODELS['M117'] = (gp_bomb(2.16, 0.41, 0.12, 0.40, 0.356, box_fin=True, nose=0.33), False)
MODELS['MK84'] = (gp_bomb(3.28, 0.458, 0.30, 0.62, 0.762), False)           # 30 in lugs
MODELS['BDU48'] = (gp_bomb(0.60, 0.10, 0.045, 0.14, 0.1, colour='blue', box_fin=True, seg=16, nose=0.30, practice=True), False)

def quickstrike(L, D, kind, lug_spacing):
    """Quickstrike mines. Mk 62/63: a Mk 82/83 bomb body (green, a buff band) with the MK-130 kit. Mk 56 and Mk 65: a
    round-nosed mine case, a cylindrical parachute pack aft, four small fins."""
    def build(bm, wings=True):
        R = D / 2
        if kind == 'bomb':
            gp_bomb(L, D, R * 0.75, L * 0.19, lug_spacing, colour='green')(bm, wings)
            return
        c = bands('green', (L * 0.18, L * 0.18 + 0.06, 'sand'), (-L / 2, -L / 2 + L * 0.2, 'dgrey'))
        prof = nose_round(L, D, nose_len=R * 0.9, tail=0.0, tail_r=R)
        k = -L / 2 + L * 0.2                                         # the parachute pack: narrower, flat-ended
        prof = [(-L / 2, R * 0.72), (k - 0.02, R * 0.72), (k, R)] + [p for p in prof if p[0] > k]
        revolve(bm, prof, SEG, c)
        cross_fins(bm, 4, k - 0.02, L * 0.16, R * 0.45, L * 0.12, 0.04, R * 0.72, start=45, colour='dgrey')
        lugs(bm, R, lug_spacing, colour='metal')
    return build
MODELS['MK62'] = (quickstrike(2.21, 0.273, 'bomb', 0.356), False)
MODELS['MK63'] = (quickstrike(3.00, 0.36, 'bomb', 0.356), False)
MODELS['MK65'] = (quickstrike(3.25, 0.53, 'case', 0.762), False)
MODELS['MK56'] = (quickstrike(2.90, 0.53, 'case', 0.762), False)

def jdam(L, D, colour='olive', laser=False, lug_spacing=0.356):
    """Mk 82 / Mk 84 body with the JDAM kit: the tail cone with four fins, the strakes and straps along the middle;
    laser: the GBU-54's DSU-38 laser sensor on the nose."""
    def build(bm, wings=True):
        R = D / 2; tail = L * 0.26
        c = bands(colour, (L / 2 - L * 0.30 * 0.55, L / 2 - L * 0.30 * 0.55 + 0.04, 'yellow'), (-L / 2, -L / 2 + tail, 'dgrey'),
                  (-0.12 * L, -0.12 * L + 0.04, 'dgrey'), (0.10 * L, 0.10 * L + 0.04, 'dgrey'),          # the kit's straps
                  (L / 2 - 0.06, L / 2 + 1, 'glass' if laser else 'metal'))
        revolve(bm, ogive(L, D, nose=L * 0.30, tail=tail, tail_r=R * 0.5, fuze=0.32 if laser else 0.18), SEG, c)
        cross_fins(bm, 4, -L / 2 + 0.32, 0.32, R * 1.0, 0.22, 0.10, R * 0.55, start=45, colour='dgrey')
        for s in (0, 180): surface(bm, 0.10 * L + 0.04, 0.22 * L, 0.07, 0.22 * L, 0, s, R, colour='dgrey', thick=0.02)   # strakes
        lugs(bm, R, lug_spacing)
    return build
MODELS['GBU38'] = (jdam(2.38, 0.273), False)
MODELS['GBU54'] = (jdam(2.38, 0.273, laser=True), False)

def paveway(L, D, wing_span, wing_chord, colour='olive', lug_spacing=0.762):
    """Paveway II/III: the seeker (a glass dome in a swivelling ring) and canards ahead of the bomb, the folding
    airfoil group at the tail (out in flight, folded on the rack)."""
    def build(bm, wings=True):
        R = D / 2; seeker = 0.9
        Lb = L - seeker; sy = Lb / 2
        revolve(bm, ogive(Lb, D, nose=0.30, tail=0.30, tail_r=R * 0.72, blunt=0.55), SEG,
                bands(colour, (sy - 0.32, sy - 0.27, 'yellow')))
        prof = [(sy - 0.01, R * 0.5), (sy + 0.42, R * 0.5), (sy + 0.47, R * 0.62), (sy + 0.62, R * 0.62),   # the canard section
                (sy + seeker - 0.16, R * 0.52), (sy + seeker - 0.05, R * 0.42), (sy + seeker, 0.0)]
        revolve(bm, [(y - sy * 0 , r) for y, r in prof], 24,
                bands('dgrey', (sy + 0.47, sy + 0.62, 'grey'), (sy + seeker - 0.16, sy + seeker + 1, 'glass')))
        cross_fins(bm, 4, sy + 0.42, 0.24, R * 0.85, 0.10, 0.12, R * 0.5, start=45, colour='dgrey')       # canards
        y = -Lb / 2 + wing_chord
        if wings: cross_fins(bm, 4, y, wing_chord, wing_span, wing_chord * 0.62, wing_chord * 0.38, R * 0.72, start=45, colour='dgrey')
        else: cross_fins(bm, 4, y, wing_chord, R * 0.22, wing_chord, 0.0, R * 0.72, start=45, colour='dgrey')
        lugs(bm, R, lug_spacing)
    return build
MODELS['GBU10'] = (paveway(4.32, 0.458, 0.62, 0.55), True)
MODELS['GBU28'] = (paveway(5.84, 0.37, 0.70, 0.60, colour='dgrey'), True)

def dispenser(L, D, wcmd=False, colour='olive', spin_fins=False):
    """SUU-30 / SUU-64/65 cluster dispenser: blunt nose with its fuze, the two clamshell seams along the sides, four
    fins (canted on the SUU-64/65, which spins); wcmd: the Wind Corrected Munitions Dispenser tail kit."""
    def build(bm, wings=True):
        R = D / 2
        c = bands(colour, (L * 0.30, L * 0.30 + 0.05, 'yellow'), (L / 2 - 0.05, L / 2 + 1, 'metal'),
                  (-L / 2, -L / 2 + (0.42 if wcmd else 0.0), 'dgrey'))
        revolve(bm, ogive(L, D, nose=L * 0.20, tail=L * (0.18 if wcmd else 0.14), tail_r=R * (0.5 if wcmd else 0.62), fuze=0.22), SEG, c)
        for s in (0, 180):                                         # the clamshell seams
            surface(bm, L * 0.28, L * 0.62, 0.008, L * 0.62, 0, s, R - 0.002, colour='dgrey', thick=0.006)
        span, chord = (R * 1.25, 0.42) if wcmd else (R * 0.85, 0.40)
        cross_fins(bm, 4, -L / 2 + chord, chord, span, chord * 0.7, chord * 0.2, R * 0.6,
                   start=45 if wcmd else (8 if spin_fins else 0), colour='dgrey' if wcmd else colour)
        lugs(bm, R, 0.356)
    return build
for c in ('CBU52', 'CBU58', 'CBU71'): MODELS[c] = (dispenser(2.31, 0.40), False)
for c in ('CBU87', 'CBU89'): MODELS[c] = (dispenser(2.34, 0.40, spin_fins=True), False)
for c in ('CBU103', 'CBU104', 'CBU105'): MODELS[c] = (dispenser(2.34, 0.40, wcmd=True), False)

def nuke(L, D, fin_span, fin_chord, colour='white', nose=0.28, tail_frac=0.12, tail_r=0.75, n_fins=4, spin_ring=False):
    """US nuclear bombs: a white body with a grey tail section and its fins. spin_ring: the B61's spin-rocket band."""
    def build(bm, wings=True):
        R = D / 2
        c = bands(colour, (-L / 2, -L / 2 + L * 0.30, 'lgrey'), (-L / 2, -L / 2 + 0.04, 'dgrey'),
                  *(((-L / 2 + L * 0.33, -L / 2 + L * 0.36, 'dgrey'),) if spin_ring else ()))
        revolve(bm, ogive(L, D, nose=L * nose, tail=L * tail_frac, tail_r=R * tail_r, blunt=0.2), SEG + 8, c)
        cross_fins(bm, n_fins, -L / 2 + fin_chord, fin_chord, fin_span, fin_chord * 0.55, fin_chord * 0.45, R * tail_r,
                   start=45, colour='lgrey')
        lugs(bm, R, 0.356 if L < 3.7 else 0.762)
    return build
MODELS['B61'] = (nuke(3.58, 0.33, 0.17, 0.42, nose=0.30, spin_ring=True), False)
MODELS['B83'] = (nuke(3.67, 0.46, 0.20, 0.50, nose=0.22, tail_frac=0.14, tail_r=0.70), False)

@model('B53')
def b53(bm, wings=True):
    """B53: a 1.27 m drum with a rounded nose, the parachute pack in a short tail cone, four small fins."""
    L, D = 3.81, 1.27; R = D / 2
    prof = nose_round(L, D, nose_len=R * 0.75, tail=L * 0.18, tail_r=R * 0.78, n=10)
    revolve(bm, prof, SEG + 8, bands('lgrey', (-L / 2, -L / 2 + L * 0.18, 'grey'), (0.3, 0.36, 'dgrey')))
    cross_fins(bm, 4, -L / 2 + 0.55, 0.55, 0.22, 0.35, 0.18, R * 0.82, start=45, colour='grey')
    lugs(bm, R, 0.762)

@model('AGM69')
def sram(bm, wings=True):
    """SRAM: a slim white rocket, a black radome tip, three small tail fins and a tail cone around the nozzle."""
    L, D = 4.83, 0.445; R = D / 2
    revolve(bm, ogive(L, D, nose=1.05, tail=0.30, tail_r=R * 0.7, blunt=0.05), SEG,
            bands('white', (L / 2 - 0.30, L / 2 + 1, 'black'), (-L / 2, -L / 2 + 0.06, 'dgrey'), (0.2, 0.24, 'grey')))
    cross_fins(bm, 3, -L / 2 + 0.55, 0.55, 0.20, 0.28, 0.27, R * 0.8, start=90, colour='white')
    lugs(bm, R, 0.762)

@model('AGM142', stowed=False)
def have_nap(bm, wings=True):
    """Have Nap: a fat rocket with a TV/IR seeker window, long cruciform delta wings, four tail fins."""
    L, D = 4.82, 0.533; R = D / 2
    revolve(bm, ogive(L, D, nose=0.70, tail=0.25, tail_r=R * 0.8, blunt=0.42), SEG,
            bands('lgrey', (L / 2 - 0.05, L / 2 + 1, 'glass'), (0.55, 0.60, 'yellow'), (-0.6, -0.57, 'dgrey'), (1.3, 1.33, 'dgrey')))
    cross_fins(bm, 4, 0.95, 1.9, 0.70, 0.14, 1.76, R, start=45, colour='lgrey', thick=0.016)   # long cruciform delta wings
    cross_fins(bm, 4, -L / 2 + 0.45, 0.45, 0.33, 0.20, 0.25, R * 0.8, start=45, colour='lgrey')
    lugs(bm, R, 0.762)

@model('AGM84', stowed=False)
def harpoon(bm, wings=True):
    """Harpoon (air-launched): white, a radome nose, four clipped-delta wings mid-body, four tail fins, a belly intake."""
    L, D = 3.85, 0.343; R = D / 2
    revolve(bm, ogive(L, D, nose=0.55, tail=0.18, tail_r=R * 0.75), SEG,
            bands('white', (L / 2 - 0.55, L / 2 + 1, 'lgrey'), (0.25, 0.29, 'yellow'), (-0.4, -0.38, 'dgrey')))
    cross_fins(bm, 4, 0.50, 0.62, 0.32, 0.20, 0.42, R, start=45, colour='white')
    cross_fins(bm, 4, -L / 2 + 0.38, 0.38, 0.26, 0.16, 0.22, R * 0.8, start=45, colour='white')
    box(bm, (0, -0.65, -R - 0.03), (0.16, 0.55, 0.06), 'dgrey')             # the turbojet's intake under the body
    lugs(bm, R, 0.762)

def chine_section(w, h, top=0.55, chine=0.35, n=12):
    """A stealthy cross-section: a flat-ish belly, sharp chines a third of the way up, a narrower rounded top.
    Returns n points round the section (x across, z up)."""
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        x, z = math.cos(a), math.sin(a)
        if z >= 0:                                                  # top: narrower, rounded
            pts.append((w / 2 * x * (top + (1 - top) * (1 - z)), (h * (1 - chine)) * z ** 0.8))
        else:                                                       # bottom: wide, flat
            pts.append((w / 2 * x, -h * chine * min(1.0, abs(z) * 1.4)))
    return pts

def stealth_cruise(L, W, H, span, chord, sweep, colour, tail='v', wing_y=0.45, intake=None, n=12):
    """Stealthy cruise missiles and decoys: a chined body with a wedge nose (narrows in height faster than in width),
    pop-out wings (folded under the body on the rack), its tail, and an engine intake (above or below) aft."""
    def build(bm, wings=True):
        base = chine_section(W, H, n=n)
        secs = []
        for y, kw, kh in ((-L / 2, 0.62, 0.55), (-L / 2 + 0.35, 0.95, 0.92), (-L / 2 + 0.9, 1.0, 1.0), (L / 2 - 1.2, 1.0, 1.0),
                          (L / 2 - 0.6, 0.90, 0.78), (L / 2 - 0.25, 0.68, 0.48), (L / 2 - 0.06, 0.32, 0.18)):
            secs.append((y, [(x * kw, z * kh) for x, z in base]))
        secs.append((L / 2, [(0, -H * 0.12)]))
        loft(bm, secs, bands(colour, (L / 2 - 0.25, L / 2 + 1, colour)))
        if wings:
            for s in (0, 180): surface(bm, wing_y, chord, span / 2 - W * 0.45, chord * 0.55, sweep, s, W * 0.45, colour=colour, thick=0.025)
        else:   # wings folded flat under the body
            for s in (0, 180): surface(bm, wing_y, chord, 0.01, chord, 0, s, W * 0.3, colour=colour, thick=0.02, dihedral=-80)
        if tail == 'v':
            for s in (55, 125): surface(bm, -L / 2 + 0.75 * L / 6.3, 0.6 * L / 6.3, 0.36 * L / 6.3, 0.3 * L / 6.3, 0.3 * L / 6.3, s, H * 0.3, colour=colour)
        elif tail == 'x':
            for s in (30, 150, 210, 330): surface(bm, -L / 2 + 0.6, 0.5, 0.30, 0.25, 0.25, s, H * 0.35, colour=colour)
        elif tail == 'y':   # MALD: two canted fins above, one below
            for s in (50, 130, 270): surface(bm, -L / 2 + 0.32, 0.30, 0.20, 0.16, 0.12, s, H * 0.3, colour=colour)
        if intake:
            zs = H * (1 - 0.35) if intake == 'top' else -H * 0.35
            box(bm, (0, -L / 2 + L * 0.28, zs + (0.03 if intake == 'top' else -0.03)), (W * 0.35, L * 0.14, 0.06), 'dgrey')
    return build
MODELS['AGM129'] = (stealth_cruise(6.35, 0.75, 0.60, 3.10, 0.85, -0.55, 'dgrey', tail='x', wing_y=0.6, intake='bottom'), True)   # forward-swept
MODELS['AGM181'] = (stealth_cruise(6.30, 0.80, 0.52, 2.80, 0.90, 0.60, 'dgrey', tail='v', wing_y=0.4, intake='top'), True)     # shape not public
MODELS['ADM160B'] = (stealth_cruise(2.85, 0.30, 0.27, 1.70, 0.28, 0.15, 'grey', tail='y', wing_y=0.35, intake='bottom', n=12), True)
MODELS['ADM160C'] = MODELS['ADM160B']

# Stand-ins for the five free models (tools/blender_weapon_imports.py), used only when those aren't there
@model('AGM86B', stowed=True)
def alcm(bm, wings=True):
    L, D = 6.32, 0.62; R = D / 2
    revolve(bm, ogive(L, D, nose=0.9, tail=0.6, tail_r=R * 0.4), SEG, bands('white', (1.2, 1.25, 'yellow')))
    sp = 3.66 / 2 - R
    surface(bm, 0.8, 0.6, sp if wings else 0.03, 0.35 if wings else 0.6, 0.6 if wings else 0, 0, R * 0.9, colour='white')
    surface(bm, 0.8, 0.6, sp if wings else 0.03, 0.35 if wings else 0.6, 0.6 if wings else 0, 180, R * 0.9, colour='white')
    for s in (90, 210, 330): surface(bm, -L / 2 + 0.75, 0.55, 0.40, 0.25, 0.35, s, R * 0.45, colour='white')
MODELS['AGM86C'] = MODELS['AGM86B']
MODELS['AGM158A'] = (stealth_cruise(4.27, 0.55, 0.45, 2.40, 0.55, 0.25, 'lgrey', tail='v'), True)
MODELS['AGM158B'] = MODELS['AGM158A']
MODELS['AGM158C'] = MODELS['AGM158A']
MODELS['AGM154'] = (stealth_cruise(4.06, 0.61, 0.52, 2.70, 0.35, 0.15, 'lgrey', tail='x'), True)
MODELS['GBU12'] = (paveway(3.33, 0.273, 0.42, 0.40), True)
MODELS['GBU31'] = (jdam(3.88, 0.458, lug_spacing=0.762), False)


def finish(bm):
    """Smooth shading with the sharp edges (fins, caps, chines, lugs) split so they stay crisp."""
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.normal_update()
    sharp = [e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0.0) > math.radians(SharpAngle)]
    if sharp: bmesh.ops.split_edges(bm, edges=sharp)
    for f in bm.faces: f.smooth = True


def build_all():
    write_palette()
    mat = bpy.data.materials.new('weapon_palette')
    mat.use_nodes = True
    tex = mat.node_tree.nodes.new('ShaderNodeTexImage'); tex.image = bpy.data.images['weapon_palette']
    mat.node_tree.links.new(tex.outputs['Color'], mat.node_tree.nodes['Principled BSDF'].inputs['Base Color'])
    only = set(sys.argv[sys.argv.index('--') + 2:]) if '--' in sys.argv else set()
    for code, (fn, stowed) in MODELS.items():
        if only and code not in only: continue
        if [t for t in glob.glob(os.path.join(OUT, code + '_tex.*')) if not t.endswith('.meta')]:   # a free model is in: keep it
            print(f'WEAPON {code}: kept the imported model'); continue
        for o in list(bpy.data.objects): bpy.data.objects.remove(o)
        variants = [('flight', True)] + ([('stowed', False)] if stowed else [])
        for name, wings in variants:
            bm = bmesh.new(); fn(bm, wings); finish(bm)
            me = bpy.data.meshes.new(f'{code}_{name}'); bm.to_mesh(me); bm.free()
            me.materials.append(mat)
            o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, f'{code}.fbx'), use_selection=False, object_types={'MESH'},
                                 axis_forward='Y', axis_up='Z', bake_space_transform=True, apply_scale_options='FBX_SCALE_UNITS', add_leaf_bones=False,
                                 mesh_smooth_type='FACE', path_mode='STRIP', use_custom_props=False)
        bb = [Vector(c) for o in bpy.data.objects for c in o.bound_box]
        print(f'WEAPON {code}: ' + ', '.join(f'{o.name} {len(o.data.polygons)} faces' for o in bpy.data.objects) +
              f'; length {max(v.y for v in bb) - min(v.y for v in bb):.2f} m, width {max(v.x for v in bb) - min(v.x for v in bb):.2f} m')
    print('WEAPONS', len(MODELS), 'models to', OUT)

build_all()
