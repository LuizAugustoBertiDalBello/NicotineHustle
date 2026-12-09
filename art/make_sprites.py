"""Generates every sprite of the Nicotine Hustle mod.

Run:  python make_sprites.py   (needs Pillow)
Output goes to ../Textures/Items/, ../preview.png (640x360, in-game) and ../workshop/preview.png (1280x720).

Style notes, matched to the game's own item art:
  * 16 px grid: seeds and kernels 16x16, leaves, husks, ears and popcorn 16x32, bottles 16x48,
    packs 32x32, cigars 48x16,
    hydroponic overlays 48x64; AgeWell shelf pictures 10x8 (not items).
  * Dark purple outline (#292234) and the game's muted palette.
  * "Empty" pixels use alpha 3 instead of 0, like the vanilla atlases, so the
    item's inventory shape is the full rectangle.
"""
import math
import os
import random

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ITEMS = os.path.join(HERE, "..", "Textures", "Items")
EMPTY = (0, 0, 0, 3)


def hexc(s):
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16), 255)


OUT = hexc("292234")
G0, G1, G2, G3, G4 = (hexc(c) for c in ("2f3623", "41603f", "5c6f46", "848552", "aaa982"))
C0, C1 = hexc("d5d2b8"), hexc("c5ac96")
B0, B1, B2, B3, B4, B5 = (hexc(c) for c in ("4a2f38", "7d4f4a", "8f6b5a", "b26b4e", "ba8953", "d59f75"))
R0, R1, R2, R3 = (hexc(c) for c in ("74313b", "853737", "9c3738", "cc7755"))
T0, T1, T2 = hexc("275654"), hexc("45918b"), hexc("8abfbb")
Y0, Y1 = hexc("303a41"), hexc("79746e")
P0, P1, P2 = hexc("6b5269"), hexc("b86f86"), hexc("dba3ad")

# 1.3.0: dark (fermented) tobacco, dried corn husk, corn kernels, gold, wood
F0, F1, F2, F3, F4 = (hexc(c) for c in ("2e1f27", "4a2f38", "623d3a", "7d4f4a", "9b6b55"))
S1, S2, S3, S4 = (hexc(c) for c in ("d9c48f", "bfa265", "9c7f4a", "6f5a36"))
K0, K1, K2 = (hexc(c) for c in ("9c6b30", "c4913f", "dbb95e"))
GD0, GD1, GD2 = (hexc(c) for c in ("7d5a2e", "ba8953", "d9b46a"))
W0, W1, W2, W3, W4 = (hexc(c) for c in ("3b2630", "5e3b36", "86563f", "a8714c", "c3925f"))
ASH0, ASH1 = hexc("79746e"), hexc("a39e94")

GREEN = {"edge_dark": G0, "dark": G1, "mid": G2, "light": G3, "vein": G4}
CURED = {"edge_dark": B0, "dark": B1, "mid": B3, "light": B4, "vein": B5}
FERMENTED = {"edge_dark": F0, "dark": F1, "mid": F2, "light": F3, "vein": F4}
BACK_GREEN = {"edge_dark": G0, "dark": G0, "mid": G1, "light": G2, "vein": G3}
HUSK = {"edge_dark": S4, "dark": S3, "mid": S2, "light": S1, "vein": C0}


def new(w, h):
    return Image.new("RGBA", (w, h), EMPTY)


def is_empty(p):
    return p[3] < 128


# ---------------------------------------------------------------- leaves --
def leaf_pixels(base, tip, halfw, bend=0.0, petiole=0.08, power=0.8, size=(64, 64), width_fn=None):
    """Pixels of a pointed, broad leaf along a bent axis from base to tip.

    Returns {(x, y): (t, s, width)} with t in 0..1 along the axis and s the
    signed distance from the midrib (positive = left of the base->tip
    direction)."""
    bx, by = base
    tx, ty = tip
    dx, dy = tx - bx, ty - by
    length = math.hypot(dx, dy)
    nx, ny = -dy / length, dx / length
    cx, cy = (bx + tx) / 2 + nx * bend, (by + ty) / 2 + ny * bend
    samples = []
    for i in range(241):
        t = i / 240
        px = (1 - t) ** 2 * bx + 2 * (1 - t) * t * cx + t * t * tx
        py = (1 - t) ** 2 * by + 2 * (1 - t) * t * cy + t * t * ty
        gx = 2 * (1 - t) * (cx - bx) + 2 * t * (tx - cx)
        gy = 2 * (1 - t) * (cy - by) + 2 * t * (ty - cy)
        gl = math.hypot(gx, gy) or 1.0
        samples.append((t, px, py, gx / gl, gy / gl))
    out = {}
    minx = int(max(0, min(bx, tx, cx) - halfw - 2))
    maxx = int(min(size[0] - 1, max(bx, tx, cx) + halfw + 2))
    miny = int(max(0, min(by, ty, cy) - halfw - 2))
    maxy = int(min(size[1] - 1, max(by, ty, cy) + halfw + 2))
    for y in range(miny, maxy + 1):
        for x in range(minx, maxx + 1):
            qx, qy = x + 0.5, y + 0.5
            best = None
            for t, px, py, ux, uy in samples:
                d2 = (qx - px) ** 2 + (qy - py) ** 2
                if best is None or d2 < best[0]:
                    best = (d2, t, px, py, ux, uy)
            _, t, px, py, ux, uy = best
            s = (qx - px) * (-uy) + (qy - py) * ux
            if width_fn is not None:
                width = width_fn(t)
            elif t < petiole:
                width = 0.75
            else:
                tt = (t - petiole) / (1 - petiole)
                width = halfw * (math.sin(math.pi * tt ** 0.75) ** power)
            if abs(s) <= width and t <= 0.995:
                out[(x, y)] = (t, s, width)
    return out


def paint_leaf(img, pix, pal, light_left=True, veins=True, speckle=0.0, seed=1,
               light_rel=0.45, dark_rel=0.5, edge_rel=0.82):
    rnd = random.Random(seed)
    w, h = img.size
    for (x, y), (t, s, width) in pix.items():
        on_light = (s > 0) == light_left
        rel = abs(s) / max(width, 0.01)
        if abs(s) < 0.55 and 0.06 < t < 0.93:
            c = pal["vein"]
        elif on_light:
            c = pal["light"] if rel > light_rel else pal["mid"]
        else:
            c = pal["dark"] if rel > dark_rel else pal["mid"]
            if rel > edge_rel:
                c = pal["edge_dark"]
        if veins and 1.0 < abs(s) < width - 0.8 and 0.12 < t < 0.85:
            u = t * 30.0 - abs(s) * 0.85
            if (u % 4.2) < 0.75:
                c = pal["light"] if not on_light else pal["vein"]
        if speckle and c in (pal["mid"], pal["light"]) and rnd.random() < speckle:
            c = pal["dark"]
        img.putpixel((x, y), c)
    # outline: inside pixels that touch the outside
    for (x, y) in pix:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            q = (x + ox, y + oy)
            if q not in pix:
                img.putpixel((x, y), OUT)
                break


def outline_outside(img, color=OUT):
    """Adds a 1 px outline around every opaque pixel (outside it)."""
    w, h = img.size
    src = img.copy()
    for y in range(h):
        for x in range(w):
            if not is_empty(src.getpixel((x, y))):
                continue
            for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                qx, qy = x + ox, y + oy
                if 0 <= qx < w and 0 <= qy < h and not is_empty(src.getpixel((qx, qy))):
                    if src.getpixel((qx, qy)) != color:
                        img.putpixel((x, y), color)
                        break


# ----------------------------------------------------------------- grids --
def from_grid(rows, palette, empty=EMPTY):
    h, w = len(rows), len(rows[0])
    img = Image.new("RGBA", (w, h), empty)
    for y, row in enumerate(rows):
        assert len(row) == w, (y, row)
        for x, ch in enumerate(row):
            if ch != ".":
                img.putpixel((x, y), palette[ch])
    return img


def seed_packet():
    rows = [
        "................",
        "..AAAAAAAAAAAA..",
        ".ACBCBCBCBCBCBA.",
        ".AAAAAAAAAAAAAA.",
        ".ARRRRRRRRRRRRA.",
        ".ARRBBBBBBBBRRA.",
        ".ARBBBBBBBGgBRA.",
        ".ARBBBBBBGHgBRA.",
        ".ARBBBBBGHGgBRA.",
        ".ARBBBBGHGgBBRA.",
        ".ARBBBGHGgBBBRA.",
        ".ARBBBBGgBBBBRA.",
        ".ARRBBdBBBBBRRA.",
        ".ASRRRRRRRRRRSA.",
        ".AAAAAAAAAAAAAA.",
        "................",
    ]
    pal = {"A": OUT, "B": C0, "C": C1, "R": R1, "S": R0, "G": G2, "g": G1, "H": G3, "d": G0}
    return from_grid(rows, pal)


def rolling_papers():
    rows = [
        "................",
        "................",
        "...AAAAAAAAAA...",
        "...ABBBBBBBBA...",
        "..AACBCBCBCBAA..",
        "..ATTTTTTTTTTA..",
        "..AtttttttttTA..",
        "..ATTBBBBBBTTA..",
        "..ATTBRRRRBTTA..",
        "..ATTBBBBBBTTA..",
        "..ATTTTTTTTTTA..",
        "..ATTTTTTTTTTA..",
        "..AKKKKKKKKKKA..",
        "..AAAAAAAAAAAA..",
        "................",
        "................",
    ]
    pal = {"A": OUT, "B": C0, "C": C1, "T": T0, "t": T1, "R": R2, "K": Y0}
    return from_grid(rows, pal)


def cigarette_bundle(seed=7):
    rnd = random.Random(seed)
    img = new(32, 32)
    # six hand-rolled sticks, 2 px wide, 1 px gap, uneven tops
    x0 = 8
    for i in range(6):
        x = x0 + i * 3
        top = 3 + rnd.choice([0, 0, 1, 1, 2])
        for y in range(top, 28):
            img.putpixel((x, y), C0)
            img.putpixel((x + 1, y), C1)
        # twisted tobacco end
        img.putpixel((x, top), B1)
        img.putpixel((x + 1, top), B0)
        img.putpixel((x, top + 1), B4)
        img.putpixel((x + 1, top + 1), B3)
        # gap line between sticks
        if i < 5:
            for y in range(top + 1, 28):
                img.putpixel((x + 2, y), Y1)
    # kraft paper band with string
    for y in range(13, 21):
        for x in range(7, 25):
            c = B4
            if y == 13:
                c = B5
            elif y >= 19:
                c = B3
            img.putpixel((x, y), c)
    for x in range(7, 25):
        img.putpixel((x, 16), B0)
    # knot and a little cream tag
    for (x, y) in ((15, 15), (16, 15), (15, 17), (17, 17)):
        img.putpixel((x, y), B0)
    for y in range(17, 23):
        for x in range(18, 23):
            img.putpixel((x, y), C0 if (x, y) != (22, 22) else C1)
    for x in range(18, 23):
        img.putpixel((x, 23), C1)
    img.putpixel((19, 19), R1)
    img.putpixel((20, 19), R1)
    img.putpixel((21, 19), R1)
    img.putpixel((19, 21), Y1)
    img.putpixel((20, 21), Y1)
    # bottom shadow row
    for x in range(8, 25):
        if not is_empty(img.getpixel((x, 27))):
            img.putpixel((x, 27), C1)
    outline_outside(img)
    return img


def counterfeit_box():
    """An empty, open fake cigarette box: lid folded back, dark inside, printed front.
    Same footprint as a cigarette pack (2x2 cells)."""
    img = new(32, 32)

    def fill(x0, y0, x1, y1, c):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                img.putpixel((x, y), c)

    # lid, folded back behind the opening (a bit narrower than the box)
    fill(9, 2, 22, 5, R1)
    fill(12, 3, 19, 3, C0)
    fill(9, 5, 22, 5, R0)
    # opening: inner back wall and the dark, empty inside
    fill(8, 6, 23, 6, C1)
    fill(8, 7, 23, 9, B0)
    # printed front
    fill(8, 10, 23, 11, R2)
    fill(8, 12, 23, 19, C0)
    fill(8, 20, 23, 20, R0)
    fill(8, 21, 23, 27, R1)
    fill(10, 24, 21, 24, C1)
    fill(8, 28, 23, 28, R0)
    # a simple printed crest on the cream band (not a real logo)
    for (x, y) in ((15, 13), (16, 13), (14, 14), (17, 14), (13, 15), (18, 15),
                   (14, 16), (17, 16), (15, 17), (16, 17)):
        img.putpixel((x, y), R1)
    img.putpixel((15, 15), R3)
    img.putpixel((16, 15), R3)
    # a crooked sticker "seal"
    fill(19, 10, 21, 12, T2)
    img.putpixel((21, 12), T1)
    outline_outside(img)
    return img


def tobacco_leaf(state="green"):
    """state: "green", "cured" or "fermented" (same leaf, three palettes)."""
    img = new(16, 32)
    pix = leaf_pixels(base=(7.6, 31.2), tip=(8.6, 0.6), halfw=6.4, bend=1.4,
                      petiole=0.08, power=0.7, size=(16, 32))
    pal = {"green": GREEN, "cured": CURED, "fermented": FERMENTED}[state]
    speckle = {"green": 0.0, "cured": 0.10, "fermented": 0.16}[state]
    paint_leaf(img, pix, pal, light_left=False, speckle=speckle, seed=3)
    return img


def tobacco_plant_overlay():
    w, h = 48, 64
    img = new(w, h)
    # a little dark base and water ripples at the basin line, like the vanilla crops
    for x in range(20, 28):
        img.putpixel((x, 45), B0)
    for x in range(18, 30):
        if x not in (18, 29):
            img.putpixel((x, 46), Y0)
    for x in (12, 13, 15, 16, 31, 32, 34, 35):
        img.putpixel((x, 46), T2)
    for x in (14, 17, 30, 33):
        img.putpixel((x, 46), T1)

    front = dict(light_rel=0.62, dark_rel=0.35, edge_rel=0.8)
    back = dict(light_rel=0.75, dark_rel=0.2, edge_rel=0.7)

    def leaf(base, tip, halfw, bend, pal, light_left, seed, shade):
        pix = leaf_pixels(base, tip, halfw, bend=bend, petiole=0.05, power=0.7, size=(w, h))
        paint_leaf(img, pix, pal, light_left=light_left, seed=seed, **shade)

    # back leaves (darker, on the right of the stalk), then stalk, then front leaves
    leaf((25.0, 35.0), (46.0, 40.0), 6.4, -3.0, BACK_GREEN, False, 11, back)
    leaf((25.0, 26.0), (44.0, 28.5), 5.6, -2.6, BACK_GREEN, False, 12, back)
    leaf((25.0, 18.0), (40.0, 16.5), 4.3, -1.8, BACK_GREEN, False, 13, back)

    # stalk
    for y in range(11, 46):
        img.putpixel((22, y), OUT)
        img.putpixel((23, y), G1)
        img.putpixel((24, y), G2 if y % 6 else G3)
        img.putpixel((25, y), OUT)

    leaf((22.5, 38.5), (1.5, 43.5), 6.6, 3.2, GREEN, True, 21, front)
    leaf((22.5, 29.5), (3.5, 32.0), 5.8, 2.8, GREEN, True, 22, front)
    leaf((22.5, 21.0), (7.5, 20.5), 4.6, 2.0, GREEN, True, 23, front)
    leaf((23.0, 14.5), (13.5, 10.5), 3.0, 1.0, GREEN, True, 24, front)
    leaf((24.5, 13.5), (33.5, 9.5), 2.8, -1.0, GREEN, False, 25, front)

    # flower cluster: pink trumpets on short green stems
    flowers = [(18, 7), (23, 4), (28, 6), (21, 9), (26, 9), (31, 9)]
    for fx, fy in flowers:
        for y in range(fy + 2, 12):
            if is_empty(img.getpixel((fx, y))):
                img.putpixel((fx, y), G1)
    for fx, fy in flowers:
        for (x, y) in ((fx - 1, fy), (fx + 1, fy), (fx, fy - 1)):
            img.putpixel((x, y), P2)
        img.putpixel((fx, fy), P0)
        img.putpixel((fx, fy + 1), P1)
    for bx, by in ((20, 5), (30, 4)):
        img.putpixel((bx, by), P1)
        img.putpixel((bx, by + 1), G1)
    outline_outside(img)
    return img


def rack_leaf(state="green"):
    """A tied bundle of leaves, drawn on the AgeWell's shelf instead of a bottle end
    (same 10x8 size as the vanilla "wine_bottom" sprite). Not an item, so the empty
    pixels are fully transparent."""
    rows = [
        "...AAAA...",
        "...ACCA...",
        ".AAGHGGAA.",
        "AGHGGgGHgA",
        "AGHGgGGgGA",
        "AgGgGGgGgA",
        ".AgGGgGgA.",
        "..AA..AA..",
    ]
    pal = {
        "green": {"A": OUT, "C": B4, "G": G2, "H": G3, "g": G1},
        "cured": {"A": OUT, "C": C1, "G": B3, "H": B5, "g": B1},
        "fermented": {"A": OUT, "C": B3, "G": F2, "H": F4, "g": F1},
    }[state]
    return from_grid(rows, pal, empty=(0, 0, 0, 0))


def network_icon():
    img = new(32, 32)
    pix = leaf_pixels(base=(6.0, 28.0), tip=(26.5, 4.0), halfw=7.5, bend=2.0,
                      petiole=0.08, power=0.7, size=(32, 32))
    paint_leaf(img, pix, GREEN, light_left=True, seed=5)
    for (x, y) in ((24, 24), (26, 24), (25, 23), (25, 25)):
        img.putpixel((x, y), P2)
    img.putpixel((25, 24), P0)
    img.putpixel((26, 24), P1)
    for y in range(26, 30):
        img.putpixel((25, y), G1)
    outline_outside(img)
    return img


# ------------------------------------------------------------ 1.3.0 art --
def fill_rect(img, x0, y0, x1, y1, c):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            img.putpixel((x, y), c)


def cuban_cigarettes():
    """Machine-straight white sticks with dark tobacco ends and a blue paper band:
    reads differently from the uneven, kraft-banded hand-rolled bundle."""
    img = new(32, 32)
    for i in range(6):
        x = 8 + i * 3
        for y in range(4, 28):
            img.putpixel((x, y), C0)
            img.putpixel((x + 1, y), C0 if y < 6 else C1)
        img.putpixel((x, 4), F1)
        img.putpixel((x + 1, 4), F0)
        img.putpixel((x, 5), F3)
        img.putpixel((x + 1, 5), F2)
        if i < 5:
            for y in range(5, 28):
                img.putpixel((x + 2, y), Y1)
    # blue band with a cream stripe and a small red tag
    fill_rect(img, 7, 13, 24, 21, T0)
    fill_rect(img, 7, 13, 24, 13, T1)
    fill_rect(img, 7, 16, 24, 17, C0)
    fill_rect(img, 7, 21, 24, 21, hexc("1d403f"))
    fill_rect(img, 18, 18, 22, 20, R1)
    img.putpixel((22, 20), R0)
    fill_rect(img, 19, 19, 21, 19, R3)
    for x in range(8, 25):
        if not is_empty(img.getpixel((x, 27))):
            img.putpixel((x, 27), C1)
    outline_outside(img)
    return img


def husk_cigarettes(seed=11):
    """Corn husk cigarettes: thick corn husk sticks with ribbed straw wrappers, tied with string."""
    rnd = random.Random(seed)
    img = new(32, 32)
    for i in range(5):
        x = 7 + i * 4
        top = 3 + rnd.choice([0, 1, 1, 2, 3])
        bottom = 27 - rnd.choice([0, 0, 1])
        for y in range(top, bottom + 1):
            img.putpixel((x, y), S1)
            img.putpixel((x + 1, y), S2)
            img.putpixel((x + 2, y), S3)
            # husk ribs: short diagonal streaks
            if (y + i * 2) % 5 == 0:
                img.putpixel((x + 1, y), S3)
            if (y + i) % 7 == 0:
                img.putpixel((x, y), S2)
        # dark rope tobacco showing at the twisted end
        img.putpixel((x, top), F2)
        img.putpixel((x + 1, top), F1)
        img.putpixel((x + 2, top), F1)
        img.putpixel((x + 1, top + 1), F3)
        img.putpixel((x + 1, bottom), S4)
        if i < 4:
            for y in range(top + 1, bottom + 1):
                img.putpixel((x + 3, y), S4)
    # two loops of string, with a knot and a loose end
    for yy in (11, 20):
        for x in range(6, 27):
            img.putpixel((x, yy), B1)
        for x in range(6, 27, 3):
            img.putpixel((x, yy), B0)
    for (x, y) in ((15, 21), (16, 22), (16, 23), (17, 24)):
        img.putpixel((x, y), B1)
    outline_outside(img)
    return img


def corn_seed_packet():
    rows = [
        "................",
        "..AAAAAAAAAAAA..",
        ".ACBCBCBCBCBCBA.",
        ".AAAAAAAAAAAAAA.",
        ".ARRRRRRRRRRRRA.",
        ".ARRBBBBsBBBRRA.",
        ".ARBBBBBYKBBBRA.",
        ".ARBBBBYKYKBBRA.",
        ".ARBBBBKYKYBBRA.",
        ".ARBBBGYKYKGBRA.",
        ".ARBBGGKYKYGgRA.",
        ".ARBBBGgYKGgBRA.",
        ".ARRBBBGggBBRRA.",
        ".ASRRRRRRRRRRSA.",
        ".AAAAAAAAAAAAAA.",
        "................",
    ]
    pal = {"A": OUT, "B": C0, "C": C1, "R": G1, "S": G0, "Y": K2, "K": K1,
           "G": G3, "g": G2, "s": B3}
    return from_grid(rows, pal)


def paint_husk(img, pix, pal, light_left=True, rib_every=2.4):
    """Paints a husk sheet: straw colours with ribs running along the sheet."""
    for (x, y), (t, s, width) in pix.items():
        on_light = (s > 0) == light_left
        rel = abs(s) / max(width, 0.01)
        if on_light:
            c = pal["light"] if rel > 0.35 else pal["mid"]
        else:
            c = pal["mid"] if rel < 0.55 else pal["dark"]
        if (abs(s) % rib_every) < 0.55 and t > 0.08:
            c = pal["dark"] if on_light else pal["edge_dark"]
        img.putpixel((x, y), c)
    for (x, y) in pix:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            if (x + ox, y + oy) not in pix:
                img.putpixel((x, y), OUT)
                break


def corn_husks():
    """A bundle of dried corn husks (16x32, like a leaf): flat sheets, wide at the cut
    base and pointed at the tip, slightly fanned and tied round the middle."""
    img = new(16, 32)
    size = (16, 32)

    def husk_width(halfw):
        return lambda t: halfw * (1.0 - 0.72 * t ** 1.7)

    sheets = [
        # (base, tip, half width, bend, light on the left?)
        ((10.0, 31.0), (12.0, 2.5), 4.0, -1.0, False),
        ((6.0, 31.0), (4.0, 3.5), 4.0, 1.0, True),
        ((8.0, 31.0), (8.0, 1.0), 4.6, 0.3, True),
    ]
    for base, tip, halfw, bend, light_left in sheets:
        pix = leaf_pixels(base, tip, halfw, bend=bend, size=size, width_fn=husk_width(halfw))
        paint_husk(img, pix, HUSK, light_left=light_left)
    # string round the middle, with the knot in front
    for x in range(1, 15):
        if not is_empty(img.getpixel((x, 19))):
            img.putpixel((x, 19), B1)
        if not is_empty(img.getpixel((x, 20))):
            img.putpixel((x, 20), B0 if x % 3 == 0 else B1)
    for (x, y) in ((7, 18), (8, 18), (7, 21), (8, 22)):
        img.putpixel((x, y), B1)
    outline_outside(img)
    return img


def corn_ear(img, base, tip, halfw):
    """An ear of corn on the stalk: green husk wrapped round it, kernels showing in the
    upper half, a tuft of silk at the tip."""
    w, h = img.size
    pix = leaf_pixels(base, tip, halfw, bend=0.4, petiole=0.12, power=0.8, size=(w, h))
    for (x, y), (t, s, width) in pix.items():
        rel = abs(s) / max(width, 0.01)
        if t > 0.4 and rel < 0.62:
            c = K2 if (x + y) % 2 == 0 else K1
            if s < -0.8:
                c = K1 if (x + y) % 2 == 0 else K0
        else:
            c = G3 if s > 0 else G2
            if rel > 0.8:
                c = G1
        img.putpixel((x, y), c)
    for (x, y) in pix:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            if (x + ox, y + oy) not in pix:
                img.putpixel((x, y), OUT)
                break
    # silk
    tx, ty = int(round(tip[0])), int(round(tip[1]))
    dx = 1 if tip[0] >= base[0] else -1
    for k, (ox, oy) in enumerate(((0, -1), (dx, -2), (0, -2), (dx, -3), (2 * dx, -3), (dx * 2, -4))):
        px, py = tx + ox, ty + oy
        if 0 <= px < w and 0 <= py < h:
            img.putpixel((px, py), B3 if k % 2 else B5)


def corn_plant_overlay():
    """Drawn on the Hydroponic System while corn grows (48x64, like the vanilla crops)."""
    w, h = 48, 64
    img = new(w, h)
    for x in range(20, 28):
        img.putpixel((x, 45), B0)
    for x in range(18, 30):
        if x not in (18, 29):
            img.putpixel((x, 46), Y0)
    for x in (12, 13, 15, 16, 31, 32, 34, 35):
        img.putpixel((x, 46), T2)
    for x in (14, 17, 30, 33):
        img.putpixel((x, 46), T1)

    front = dict(light_rel=0.55, dark_rel=0.35, edge_rel=0.85)
    back = dict(light_rel=0.75, dark_rel=0.2, edge_rel=0.7)

    def blade(base, tip, halfw, bend, pal, light_left, seed, shade):
        pix = leaf_pixels(base, tip, halfw, bend=bend, petiole=0.03, power=0.5, size=(w, h))
        paint_leaf(img, pix, pal, light_left=light_left, veins=False, seed=seed, **shade)

    # back blades
    blade((24.5, 36.0), (45.0, 44.0), 2.6, -5.0, BACK_GREEN, False, 31, back)
    blade((24.5, 22.0), (44.0, 14.0), 2.4, 4.0, BACK_GREEN, False, 32, back)
    blade((23.5, 30.0), (3.0, 24.0), 2.4, -4.0, BACK_GREEN, True, 33, back)

    # stalk with nodes, a bit thicker at the foot
    for y in range(8, 46):
        img.putpixel((22, y), OUT)
        img.putpixel((23, y), G2)
        img.putpixel((24, y), G3 if y % 7 else G4)
        img.putpixel((25, y), OUT)
    for y in range(40, 46):
        img.putpixel((21, y), OUT)
        img.putpixel((22, y), G1)

    # front blades, long and arching
    blade((22.5, 40.0), (1.5, 44.0), 2.8, 5.0, GREEN, True, 41, front)
    blade((25.0, 39.0), (46.0, 35.0), 2.8, -5.0, GREEN, False, 42, front)
    blade((22.5, 19.0), (5.0, 11.0), 2.4, -4.0, GREEN, True, 43, front)
    blade((25.0, 15.0), (39.0, 7.0), 2.2, 3.5, GREEN, False, 44, front)

    # ears last, so the blades never hide them
    corn_ear(img, (25.5, 35.0), (34.0, 19.5), 4.2)
    corn_ear(img, (22.0, 29.5), (14.5, 18.0), 3.4)

    # tassel: pale spikes above the stalk
    for (x, y) in ((23, 7), (24, 7), (23, 6), (24, 5), (24, 4), (23, 3), (24, 2), (24, 1),
                   (22, 6), (21, 5), (20, 4), (19, 4), (25, 6), (26, 5), (27, 4), (28, 4),
                   (22, 3), (25, 3), (21, 2), (26, 2)):
        img.putpixel((x, y), S1 if (x + y) % 3 else S3)
    outline_outside(img)
    return img


def corn_ear_item():
    """An ear of corn (16x32, like a leaf): husk leaves peeled back at the foot, rows of
    kernels, a tuft of silk on top."""
    img = new(16, 32)
    size = (16, 32)
    # peeled-back husk leaves behind the ear
    for base, tip, bend, light_left in (((7.5, 30.5), (1.5, 14.0), 1.2, True),
                                        ((8.5, 30.5), (14.5, 16.0), -1.2, False)):
        pix = leaf_pixels(base, tip, 2.6, bend=bend, petiole=0.04, power=0.6, size=size)
        paint_leaf(img, pix, GREEN, light_left=light_left, veins=False, seed=9)
    # the ear: kernels on the upper part, husk wrapped round the foot
    pix = leaf_pixels((8.0, 30.5), (8.0, 3.0), 4.3, bend=0.0, petiole=0.10, power=0.7, size=size)
    for (x, y), (t, s, width) in pix.items():
        rel = abs(s) / max(width, 0.01)
        if t > 0.28:
            c = K2 if (x + y) % 2 == 0 else K1
            if s < -1.2 or rel > 0.8:
                c = K1 if (x + y) % 2 == 0 else K0
            if y % 3 == 0 and rel < 0.8:
                c = K1 if c == K2 else K0
        else:
            c = G3 if s > 0 else G2
            if rel > 0.75:
                c = G1
        img.putpixel((x, y), c)
    for (x, y) in pix:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            if (x + ox, y + oy) not in pix:
                img.putpixel((x, y), OUT)
                break
    # silk
    for (x, y) in ((8, 2), (7, 1), (9, 1), (8, 0), (6, 0), (10, 0)):
        img.putpixel((x, y), B5 if (x + y) % 2 else B3)
    outline_outside(img)
    return img


def popcorn_box(seed=13):
    """A striped paper box of popcorn (16x32), puffs heaped over the rim."""
    rnd = random.Random(seed)
    img = new(16, 32)
    top, bottom = 12, 30
    for y in range(top, bottom + 1):
        # slightly wider at the top, like a cinema box
        inset = (y - top) * 2 // (bottom - top + 1)
        x0, x1 = 2 + inset, 13 - inset
        for x in range(x0, x1 + 1):
            stripe = ((x - 2) // 2) % 2 == 0
            c = R1 if stripe else C0
            if x == x1:
                c = R0 if stripe else C1
            if y == top:
                c = R2 if stripe else C0
            if y == bottom:
                c = R0 if stripe else C1
            img.putpixel((x, y), c)
    # a solid heap first (so no outline creeps into gaps), then the puffs on top
    for y in range(3, 12):
        for x in range(2, 14):
            if ((x - 7.5) / 6.2) ** 2 + ((y - 11.5) / 8.4) ** 2 <= 1.0:
                img.putpixel((x, y), C1)
    puffs = [(3, 10), (6, 9), (9, 9), (12, 10), (4, 7), (7, 6), (10, 7), (5, 4), (8, 3), (11, 5), (8, 11), (5, 11), (11, 11)]
    for px, py in puffs:
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                if abs(dx) + abs(dy) == 2 and rnd.random() < 0.6:
                    continue
                x, y = px + dx, py + dy
                if 0 <= x < 16 and 0 <= y < 32:
                    img.putpixel((x, y), C0 if dy < 1 else C1)
        if rnd.random() < 0.5:
            img.putpixel((px, py + 1), K2)   # a buttery spot
    outline_outside(img)
    return img


def corn_kernels(seed=17):
    """A little heap of loose corn kernels (16x16)."""
    rnd = random.Random(seed)
    img = new(16, 16)
    # the heap's outline: a low mound
    for y in range(6, 15):
        for x in range(1, 15):
            if ((x - 7.5) / 6.8) ** 2 + ((y - 14.5) / 8.2) ** 2 <= 1.0:
                img.putpixel((x, y), K1)
    # individual kernels: 2x2 with a light corner and a dark corner
    spots = [(3, 11), (6, 9), (9, 9), (12, 11), (4, 13), (7, 12), (10, 12), (8, 7), (5, 7), (11, 7), (13, 13), (2, 13)]
    for kx, ky in spots:
        for dx, dy in ((0, 0), (1, 0), (0, 1), (1, 1)):
            x, y = kx + dx, ky + dy
            if 0 <= x < 16 and 0 <= y < 16 and img.getpixel((x, y))[3] > 128:
                img.putpixel((x, y), K2 if (dx, dy) == (0, 0) else (K0 if (dx, dy) == (1, 1) else K1))
        if rnd.random() < 0.4:
            x, y = kx + 1, ky - 1
            if img.getpixel((x, y))[3] > 128:
                img.putpixel((x, y), K2)
    outline_outside(img)
    return img


# plastic bottle colours, matched to the game's water bottles
PL0, PL1, PL2, PL3, PL4 = (hexc(c) for c in ("44464c", "5f6868", "80929b", "a8aea5", "c4c4b0"))


def filled_bottle(contents="kernels", seed=19):
    """A clear plastic bottle (16x48, like the game's small water bottle) full of kernels
    or of popcorn."""
    rnd = random.Random(seed)
    img = new(16, 48)
    # cap (darker, with a light rim) and neck
    fill_rect(img, 5, 1, 10, 4, PL1)
    fill_rect(img, 5, 1, 10, 1, PL3)
    fill_rect(img, 5, 4, 10, 4, PL0)
    for x in (6, 8):
        img.putpixel((x, 2), PL0)
        img.putpixel((x, 3), PL0)
    fill_rect(img, 6, 5, 9, 6, PL2)
    img.putpixel((6, 5), PL4)
    # rounded shoulders
    for y, (x0, x1) in zip(range(7, 12), ((5, 10), (4, 11), (3, 12), (3, 12), (3, 12))):
        fill_rect(img, x0, y, x1, y, PL2)
    # body
    fill_rect(img, 3, 12, 12, 46, PL2)
    top = 20 if contents == "kernels" else 13
    for y in range(7, 47):
        for x in range(3, 13):
            if img.getpixel((x, y)) != PL2:
                continue
            if y < top:
                c = PL3 if x in (4, 5) else (PL1 if x == 12 else PL2)
            elif contents == "kernels":
                c = K2 if (x + y) % 2 == 0 else K1
                if x >= 11 or (y % 4 == 0 and x % 3 == 0):
                    c = K0
            else:
                c = C1 if x < 11 else PL3
            img.putpixel((x, y), c)
    if contents != "kernels":
        # popped puffs: little plus-shaped clusters, some with a buttery spot
        for _ in range(42):
            px, py = rnd.randint(4, 10), rnd.randint(top + 1, 44)
            for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
                x, y = px + dx, py + dy
                if 3 <= x <= 11 and top <= y <= 45:
                    img.putpixel((x, y), C0)
            if rnd.random() < 0.3:
                img.putpixel((px, py), K2)
        # the heap bulges into the shoulders
        for (x, y) in ((5, 12), (6, 11), (7, 11), (8, 11), (9, 12), (10, 12)):
            img.putpixel((x, y), C0)
    # moulded ribs of the bottle, and the shine down its side
    for y in range(15, 46, 5):
        for x in range(3, 13):
            p = img.getpixel((x, y))
            if p == PL2:
                img.putpixel((x, y), PL1)
            elif p in (K2, K1):
                img.putpixel((x, y), K0)
            elif p == C0:
                img.putpixel((x, y), C1)
    for y in range(9, 45):
        if y % 5:
            p = img.getpixel((4, y))
            img.putpixel((4, y), PL4 if p in (PL2, PL3) else (C0 if contents != "kernels" else K2))
    fill_rect(img, 3, 46, 12, 46, PL1)
    outline_outside(img)
    return img


def cigar(cuban=False):
    """A cigar, 3 cells long (48x16). Foot (cut end) on the left, rounded cap on the right."""
    img = new(48, 16)
    if cuban:
        rows = [F3, F2, F2, F1, F1, F0]
    else:
        rows = [hexc("b47a52"), hexc("9c6447"), hexc("9c6447"), B1, B1, B0]
    x0, x1, y0 = 3, 44, 5
    for i, c in enumerate(rows):
        y = y0 + i
        for x in range(x0, x1 + 1):
            img.putpixel((x, y), c)
    # rounded cap
    for (x, y) in ((x1, y0), (x1, y0 + 5), (x1 - 1, y0), (x1 - 1, y0 + 5), (x1, y0 + 1), (x1, y0 + 4)):
        img.putpixel((x, y), EMPTY)
    img.putpixel((x1 - 1, y0 + 1), rows[0])
    # open foot: filler tobacco in cross-section
    for i in range(6):
        img.putpixel((x0, y0 + i), B4 if i in (1, 2) else B3)
        img.putpixel((x0 + 1, y0 + i), rows[min(5, i + 1)])
    img.putpixel((x0, y0 + 3), F3)
    # wrapper seams: faint diagonal lines
    shade = rows[3]
    for sx in range(x0 + 6, x1 - 8, 7):
        for k in range(4):
            px, py = sx + k, y0 + 1 + k
            if px < x1 - 1:
                img.putpixel((px, py), shade)
    # band near the cap
    bx = 33
    if cuban:
        band = [GD2, GD1, GD1, GD1, GD0, GD0]
        for i, c in enumerate(band):
            for x in range(bx, bx + 5):
                img.putpixel((x, y0 + i), c)
        img.putpixel((bx + 2, y0 + 2), R2)
        img.putpixel((bx + 2, y0 + 3), R1)
        img.putpixel((bx + 1, y0 + 2), C0)
        # a second, thin band in front, like a reserve cigar
        for i, c in enumerate([R3, R2, R2, R1, R1, R0]):
            img.putpixel((bx - 2, y0 + i), c)
    else:
        band = [R3, R2, R1, R1, R0, R0]
        for i, c in enumerate(band):
            for x in range(bx, bx + 4):
                img.putpixel((x, y0 + i), c)
        img.putpixel((bx + 1, y0 + 2), GD2)
        img.putpixel((bx + 2, y0 + 2), GD1)
        img.putpixel((bx + 1, y0 + 3), GD1)
        img.putpixel((bx + 2, y0 + 3), GD0)
    outline_outside(img)
    return img


def cigar_mold():
    """A wooden cigar mold seen from above: three cavities, one with a leaf bunch in it."""
    img = new(32, 32)
    x0, y0, x1, y1 = 4, 6, 27, 25
    fill_rect(img, x0, y0, x1, y1, W3)
    # wood grain
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            if (x * 3 + y * 7) % 11 == 0 or (y % 6 == 1 and x % 5 == 2):
                img.putpixel((x, y), W2)
    fill_rect(img, x0, y0, x1, y0, W4)
    fill_rect(img, x0, y1, x1, y1, W1)
    fill_rect(img, x1, y0, x1, y1, W2)
    # cavities
    for cy in (9, 14, 19):
        fill_rect(img, x0 + 2, cy, x1 - 2, cy, W0)
        fill_rect(img, x0 + 2, cy + 1, x1 - 2, cy + 1, W1)
        fill_rect(img, x0 + 2, cy + 2, x1 - 2, cy + 2, W2)
        img.putpixel((x0 + 2, cy + 1), W0)
        img.putpixel((x1 - 2, cy + 1), W0)
    # a bunch of leaves resting in the middle cavity
    for x in range(x0 + 4, x1 - 5):
        img.putpixel((x, 14), B3)
        img.putpixel((x, 15), B1 if x % 4 else B0)
        img.putpixel((x, 16), B1)
    img.putpixel((x0 + 4, 15), B4)
    img.putpixel((x0 + 5, 14), B4)
    # the brass pin that holds the two halves together
    for (x, y) in ((x0 + 1, y0 + 1), (x1 - 1, y0 + 1), (x0 + 1, y1 - 1), (x1 - 1, y1 - 1)):
        img.putpixel((x, y), GD1)
    outline_outside(img)
    return img


def rack_cigar():
    """Three cigar ends stacked on the AgeWell's shelf (10x8, like "wine_bottom")."""
    rows = [
        "....AA....",
        "...ALlA...",
        "...AllA...",
        "..AAAAAA..",
        ".ALlAALlA.",
        ".AllAAllA.",
        "..AA..AA..",
        "..........",
    ]
    pal = {"A": OUT, "L": B5, "l": B3}
    return from_grid(rows, pal, empty=(0, 0, 0, 0))


def network_icon_corn():
    img = new(32, 32)
    # husk leaves pulled back, behind the ear
    for base, tip, bend, light_left in (((12.0, 25.0), (3.0, 29.0), 1.5, True),
                                        ((14.0, 24.0), (14.0, 31.0), 0.5, True),
                                        ((12.5, 23.0), (2.0, 18.0), -2.0, True)):
        pix = leaf_pixels(base, tip, 3.0, bend=bend, petiole=0.05, power=0.6, size=(32, 32))
        paint_leaf(img, pix, GREEN, light_left=light_left, veins=False, seed=7)
    # the ear: kernels in rows along the diagonal
    pix = leaf_pixels((10.0, 25.0), (26.5, 5.0), 5.2, bend=0.0, petiole=0.0, power=0.75, size=(32, 32))
    for (x, y), (t, s, width) in pix.items():
        rel = abs(s) / max(width, 0.01)
        c = K2 if (x + y) % 2 == 0 else K1
        if rel > 0.62 or s < -2.2:
            c = K0 if (x + y) % 2 else K1
        img.putpixel((x, y), c)
    for (x, y) in pix:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            if (x + ox, y + oy) not in pix:
                img.putpixel((x, y), OUT)
                break
    for (x, y) in ((26, 4), (27, 3), (28, 3), (27, 2), (25, 3), (29, 2)):
        img.putpixel((x, y), B3 if (x + y) % 2 else B5)
    outline_outside(img)
    return img


def network_icon_cigar():
    img = new(32, 32)
    body = [hexc("b47a52"), hexc("9c6447"), hexc("9c6447"), B1, B0]
    x0, x1, y0 = 7, 28, 18
    for i, c in enumerate(body):
        for x in range(x0, x1 + 1):
            img.putpixel((x, y0 + i), c)
    for (x, y) in ((x1, y0), (x1, y0 + 4)):
        img.putpixel((x, y), EMPTY)
    # glowing tip and ash on the left
    for i in range(5):
        img.putpixel((x0, y0 + i), ASH1 if i % 2 else ASH0)
        img.putpixel((x0 + 1, y0 + i), ASH0)
        img.putpixel((x0 + 2, y0 + i), R3 if i in (1, 2, 3) else R1)
    # band
    for i, c in enumerate([GD2, GD1, GD1, GD0, GD0]):
        for x in range(21, 24):
            img.putpixel((x, y0 + i), c)
    img.putpixel((22, y0 + 2), R2)
    # a curl of smoke
    for (x, y) in ((7, 16), (6, 15), (6, 14), (7, 13), (8, 12), (8, 11), (7, 10), (6, 9),
                   (6, 8), (7, 7), (8, 6), (9, 6), (5, 12), (10, 9), (11, 8)):
        img.putpixel((x, y), ASH1 if (x + y) % 3 else C0)
    outline_outside(img)
    return img


# --------------------------------------------------------------- preview --
# ------------------------------------------------------------ 1.7.0 art --
# the luxury device's black lacquer; nicotine is amber (WIN*)
LX0, LX1, LX2 = (hexc(c) for c in ("3b3845", "56525f", "7f7a8c"))
GLASS0, GLASS1 = hexc("303a41"), hexc("4d5a63")
WIN0, WIN1, WIN2 = (hexc(c) for c in ("8a5a24", "d98f2b", "f5cf7a"))


def nicotine_pod():
    """Disposable pod (16x32): a slim teal vape bar with a window on its amber liquid."""
    rows = [
        "................",
        "................",
        "......MMMM......",
        ".....MmMMMM.....",
        ".....MmMMMM.....",
        ".....MmMMMM.....",
        "....KKKKKKKK....",
        "....DHBBBBBD....",
        "....DHBBBBBD....",
        "....DHWWWWWD....",
        "....DHWLAaWD....",
        "....DHWAAaWD....",
        "....DHWAAaWD....",
        "....DHWAAaWD....",
        "....DHWAAaWD....",
        "....DHWAAaWD....",
        "....DHWAAaWD....",
        "....DHWaaaWD....",
        "....DHWWWWWD....",
        "....DHBBBBBD....",
        "....DHBBBBBD....",
        "....DSSSSSSD....",
        "....DSRSSSSD....",
        "....DHBBBBBD....",
        "....DHBBBBBD....",
        "....DHBBTTBD....",
        "....DHBBBBBD....",
        "....KKKKKKKK....",
        ".....KKKKKK.....",
        "................",
        "................",
        "................",
    ]
    pal = {"M": Y0, "m": Y1, "K": Y0, "D": T0, "B": T1, "H": T2, "W": PL0, "A": WIN1, "a": WIN0,
           "L": WIN2, "S": C0, "R": R2, "T": hexc("bdeee8")}
    img = from_grid(rows, pal)
    outline_outside(img)
    return img


def nicotine_refill():
    """Nicotine refill (16x16): a clear cartridge of amber liquid with a dark top and a label."""
    rows = [
        "................",
        "................",
        "......MMMM......",
        "......MmMM......",
        ".....KKKKKK.....",
        ".....PLLLLP.....",
        ".....PNAAaP.....",
        ".....PAAAaP.....",
        ".....PSSSSP.....",
        ".....PSRSSP.....",
        ".....PAAAaP.....",
        ".....PAAAaP.....",
        ".....PaaaaP.....",
        ".....QQQQQQ.....",
        "................",
        "................",
    ]
    pal = {"M": Y0, "m": Y1, "K": PL0, "P": PL2, "L": PL3, "N": WIN2, "A": WIN1, "a": WIN0,
           "S": C0, "R": R2, "Q": PL1}
    img = from_grid(rows, pal)
    outline_outside(img)
    return img


def pod_device(filled=True):
    """Luxury Pod Device (32x16), lying down: black lacquer, gold trim, a gold-framed window
    (amber when charged, dark glass when empty) and the mouthpiece on the right."""
    img = new(32, 16)
    fill_rect(img, 4, 4, 25, 11, LX0)                 # body
    for (x, y) in ((4, 4), (25, 4), (4, 11), (25, 11)):
        img.putpixel((x, y), EMPTY)                   # rounded corners
    fill_rect(img, 5, 5, 24, 5, LX2)                  # gloss along the top
    fill_rect(img, 5, 6, 24, 6, LX1)
    fill_rect(img, 4, 5, 5, 10, GD1)                  # gold end cap
    fill_rect(img, 4, 5, 4, 10, GD2)
    fill_rect(img, 5, 10, 5, 10, GD0)
    fill_rect(img, 19, 4, 20, 11, GD1)                # gold band
    fill_rect(img, 19, 4, 19, 11, GD2)
    img.putpixel((20, 11), GD0)
    img.putpixel((19, 11), GD0)
    fill_rect(img, 8, 5, 16, 10, GD1)                 # window frame
    fill_rect(img, 8, 5, 16, 5, GD2)
    fill_rect(img, 8, 10, 16, 10, GD0)
    if filled:
        # amber liquid behind glass: dark meniscus on top, a shine, a couple of bubbles
        fill_rect(img, 9, 6, 15, 9, WIN1)
        fill_rect(img, 9, 6, 15, 6, WIN0)
        fill_rect(img, 9, 9, 15, 9, WIN0)
        fill_rect(img, 10, 7, 10, 8, WIN2)
        img.putpixel((13, 8), WIN2)
        img.putpixel((14, 7), WIN2)
    else:
        fill_rect(img, 9, 6, 15, 9, GLASS0)
        fill_rect(img, 9, 6, 10, 6, GLASS1)
        img.putpixel((9, 7), GLASS1)
    img.putpixel((23, 8), GD2)                        # button
    img.putpixel((23, 9), GD0)
    img.putpixel((6, 8), WIN2 if filled else LX1)     # LED: lit when charged
    fill_rect(img, 26, 5, 28, 10, Y0)                 # mouthpiece
    fill_rect(img, 26, 6, 28, 6, Y1)
    fill_rect(img, 29, 6, 29, 9, Y0)
    outline_outside(img)
    return img


MH0, MH1, MH2, MH3, MH4 = (hexc(c) for c in ("3a1d24", "5a2a2b", "7c3a32", "9f553d", "c27b55"))


def humidor():
    """Humidor (32x32): a lacquered mahogany box with a brass hygrometer on the lid and a brass clasp."""
    img = new(32, 32)
    x0, x1 = 3, 28
    # lid, seen from above
    fill_rect(img, x0, 6, x1, 12, MH3)
    for y in range(7, 13):
        for x in range(x0 + 1, x1):
            if (x * 5 + y * 3) % 13 == 0 or (y == 10 and x % 7 == 3):
                img.putpixel((x, y), MH2)
    fill_rect(img, x0, 6, x1, 6, MH4)
    for (x, y) in ((x0, 6), (x1, 6)):
        img.putpixel((x, y), EMPTY)
    # hygrometer: brass ring, cream dial, red needle
    for (x, y) in ((14, 7), (15, 7), (16, 7), (13, 8), (17, 8), (13, 9), (17, 9), (13, 10), (17, 10), (14, 11), (15, 11), (16, 11)):
        img.putpixel((x, y), GD1)
    img.putpixel((14, 7), GD2)
    img.putpixel((13, 8), GD2)
    fill_rect(img, 14, 8, 16, 10, C0)
    img.putpixel((15, 9), R2)
    img.putpixel((16, 8), R2)
    # front of the lid
    fill_rect(img, x0, 13, x1, 15, MH2)
    fill_rect(img, x0, 13, x1, 13, MH3)
    fill_rect(img, x0, 15, x1, 15, MH1)
    # the seam between lid and box
    fill_rect(img, x0, 16, x1, 16, MH0)
    # front of the box
    fill_rect(img, x0, 17, x1, 25, MH2)
    for y in range(17, 25):
        for x in range(x0 + 1, x1):
            if (x * 3 + y * 7) % 11 == 0:
                img.putpixel((x, y), MH1)
    fill_rect(img, x0, 25, x1, 25, MH1)
    fill_rect(img, x1, 13, x1, 25, MH1)
    # brass clasp over the seam
    fill_rect(img, 14, 14, 17, 18, GD1)
    fill_rect(img, 14, 14, 17, 14, GD2)
    fill_rect(img, 14, 18, 17, 18, GD0)
    img.putpixel((15, 16), GD0)
    img.putpixel((16, 16), GD0)
    # feet
    fill_rect(img, x0 + 1, 26, x0 + 3, 26, MH0)
    fill_rect(img, x1 - 3, 26, x1 - 1, 26, MH0)
    outline_outside(img)
    return img


def upscale(img, k):
    return img.resize((img.width * k, img.height * k), Image.NEAREST)


def solid(img):
    """Copy of a sprite with the alpha-3 filler made fully transparent."""
    out = img.copy()
    px = out.load()
    for y in range(out.height):
        for x in range(out.width):
            if px[x, y][3] < 128:
                px[x, y] = (0, 0, 0, 0)
    return out


def crop_visible(img):
    """Sprite with the filler made transparent, cropped to its visible pixels."""
    out = solid(img)
    box = out.getbbox()
    return out.crop(box) if box else out


def preview_wide(parts):
    """16:9 preview (640x360): the in-game Mods screen and, doubled, the Workshop page."""
    W, H = 640, 360
    bg = Image.new("RGBA", (W, H), (33, 30, 43, 255))
    d = ImageDraw.Draw(bg)
    for i in range(0, max(W, H), 32):
        d.line([(i, 0), (i, H)], fill=(40, 36, 52, 255))
        d.line([(0, i), (W, i)], fill=(40, 36, 52, 255))

    def text(s, scale, color):
        probe = ImageDraw.Draw(Image.new("RGBA", (1, 1)))
        box = probe.textbbox((0, 0), s)
        img = Image.new("RGBA", (box[2] + 2, box[3] + 2), (0, 0, 0, 0))
        ImageDraw.Draw(img).text((1, 0), s, fill=hexc(color))
        return upscale(crop_visible(img), scale)

    def sprite(key, scale):
        return upscale(crop_visible(parts[key]), scale)

    def stack(images, gap):
        width = max(im.width for im in images)
        out = Image.new("RGBA", (width, sum(im.height for im in images) + gap * (len(images) - 1)), (0, 0, 0, 0))
        y = 0
        for im in images:
            out.alpha_composite(im, ((width - im.width) // 2, y))
            y += im.height + gap
        return out

    def row(images, y, gap, x0=0, x1=W, align="center"):
        total = sum(im.width for im in images) + gap * (len(images) - 1)
        x = x0 + (x1 - x0 - total) // 2
        tallest = max(im.height for im in images)
        for im in images:
            dy = (tallest - im.height) if align == "bottom" else (tallest - im.height) // 2
            bg.alpha_composite(im, (x, y + dy))
            x += im.width + gap
        return y + tallest

    def arrow():
        a = Image.new("RGBA", (7, 7), (0, 0, 0, 0))
        ad = ImageDraw.Draw(a)
        ad.line([(0, 3), (5, 3)], fill=hexc("8a8470"))
        ad.line([(3, 1), (5, 3), (3, 5)], fill=hexc("8a8470"))
        return upscale(a, 3)

    title = text("NICOTINE HUSTLE", 3, "d5d2b8")
    bg.alpha_composite(title, ((W - title.width) // 2, 16))
    tag = text("GROW  -  CURE  -  ROLL  -  AGE  -  VAPE  -  POP", 2, "8a8470")
    bg.alpha_composite(tag, ((W - tag.width) // 2, 16 + title.height + 10))

    # middle: the two plants with the leaf going from green to fermented between them
    top = 86
    tobacco, corn = sprite("plant", 3), sprite("corn_plant", 3)
    bg.alpha_composite(tobacco, (28, top))
    bg.alpha_composite(corn, (W - 28 - corn.width, top))
    row([sprite("leaf", 3), arrow(), sprite("cured", 3), arrow(), sprite("fermented", 3)], top + 18, 10,
        28 + tobacco.width, W - 28 - corn.width)

    # bottom: what you make
    cigars = stack([sprite("cigar", 3), sprite("cuban_cigar", 3)], 8)
    pods = stack([sprite("pod_device", 3), sprite("refill", 3)], 8)
    row([sprite("cigs", 3), sprite("cuban_cigs", 3), sprite("husk_cigs", 3), cigars, sprite("box", 3),
         sprite("pod", 3), pods, sprite("popcorn_bottle", 2), sprite("popcorn", 3)], 238, 8, align="bottom")
    return bg


def main():
    os.makedirs(ITEMS, exist_ok=True)
    parts = {
        "seed": seed_packet(),
        "leaf": tobacco_leaf("green"),
        "cured": tobacco_leaf("cured"),
        "fermented": tobacco_leaf("fermented"),
        "plant": tobacco_plant_overlay(),
        "papers": rolling_papers(),
        "cigs": cigarette_bundle(),
        "icon": network_icon(),
        "rack": rack_leaf("green"),
        "rack_cured": rack_leaf("cured"),
        "rack_fermented": rack_leaf("fermented"),
        "rack_cigar": rack_cigar(),
        "box": counterfeit_box(),
        "cuban_cigs": cuban_cigarettes(),
        "husk_cigs": husk_cigarettes(),
        "corn_seed": corn_seed_packet(),
        "husks": corn_husks(),
        "corn_plant": corn_plant_overlay(),
        "cigar": cigar(False),
        "cuban_cigar": cigar(True),
        "mold": cigar_mold(),
        "icon_corn": network_icon_corn(),
        "icon_cigar": network_icon_cigar(),
        "corn_ear": corn_ear_item(),
        "popcorn": popcorn_box(),
        "kernels": corn_kernels(),
        "kernel_bottle": filled_bottle("kernels"),
        "popcorn_bottle": filled_bottle("popcorn"),
        "pod": nicotine_pod(),
        "refill": nicotine_refill(),
        "pod_device": pod_device(True),
        "pod_device_empty": pod_device(False),
        "humidor": humidor(),
    }
    names = {
        "rack": "tbx_rack_leaf",
        "rack_cured": "tbx_rack_leaf_cured",
        "rack_fermented": "tbx_rack_leaf_fermented",
        "rack_cigar": "tbx_rack_cigar",
        "box": "tbx_counterfeit_box",
        "seed": "tbx_tobacco_seed",
        "leaf": "tbx_tobacco_leaf",
        "cured": "tbx_tobacco_leaf_cured",
        "fermented": "tbx_tobacco_leaf_fermented",
        "plant": "tbx_tobacco_leaf_p",
        "papers": "tbx_rolling_papers",
        "cigs": "tbx_hand_rolled_cigarettes",
        "icon": "tbx_icon_tobacco",
        "cuban_cigs": "tbx_cuban_cigarettes",
        "husk_cigs": "tbx_husk_cigarettes",
        "corn_seed": "tbx_corn_seed",
        "husks": "tbx_corn_husks",
        "corn_plant": "tbx_corn_husks_p",
        "cigar": "tbx_cigar",
        "cuban_cigar": "tbx_cuban_cigar",
        "mold": "tbx_cigar_mold",
        "icon_corn": "tbx_icon_corn",
        "icon_cigar": "tbx_icon_cigar",
        "corn_ear": "tbx_corn_ear",
        "popcorn": "tbx_popcorn",
        "kernels": "tbx_corn_kernels",
        "kernel_bottle": "tbx_kernel_bottle",
        "popcorn_bottle": "tbx_popcorn_bottle",
        "pod": "tbx_nicotine_pod",
        "refill": "tbx_nicotine_refill",
        "pod_device": "tbx_pod_device",
        "pod_device_empty": "tbx_pod_device_empty",
        "humidor": "tbx_humidor",
    }
    for key, img in parts.items():
        img.save(os.path.join(ITEMS, names[key] + ".png"))
    wide = preview_wide(parts)
    wide.save(os.path.join(HERE, "..", "preview.png"))
    os.makedirs(os.path.join(HERE, "..", "workshop"), exist_ok=True)
    upscale(wide, 2).save(os.path.join(HERE, "..", "workshop", "preview.png"))
    print(len(parts), "sprites written to", os.path.normpath(ITEMS))


if __name__ == "__main__":
    main()
