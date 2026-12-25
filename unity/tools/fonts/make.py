# Makes the game's three fonts (step U826) out of Nunito and Lora, both under the SIL Open Font License 1.1: letters, figures and signs the game writes, the signs they lack
# drawn here (✓ → ↶ ↺ ↻ ▾ ○ ●), and lines as high as those of the phone's own font, so that every panel keeps its measures. They get names of their own (Lora is a reserved name).
#   npm pack @expo-google-fonts/nunito@0.4.2 @expo-google-fonts/lora@0.4.2, unpack each into a folder of its own; pip install fonttools
#   make.py NUNITO/package LORA/package
import math, os, sys
from fontTools import subset
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '../../TerraMir/Assets/TerraMir/Resources/TerraMir/Fonts')
UP, DOWN = .915, .235                                   # over and under the line, as parts of the size: 1.15 together, capitals in the middle
CHARS = [*range(0x20, 0x7f), *range(0xa0, 0x180), *range(0x400, 0x530), *range(0x2010, 0x2027), 0x202f, 0x2030, 0x2032, 0x2033, 0x2039, 0x203a, 0x20ac, 0x20b4, 0x20bd, 0x2116, 0x2122, 0x2212, 0x2248, 0x2260, 0x2264, 0x2265]


def arc(x, y, r, a, b, n): return [(x + r * math.cos(math.radians(a + (b - a) * k / n)), y + r * math.sin(math.radians(a + (b - a) * k / n))) for k in range(n + 1)]


def stroke(at, w):                                      # a line of this width with round ends, as one outline
    def way(k):
        p, q = at[max(0, k - 1)], at[min(len(at) - 1, k + 1)]; l = math.hypot(q[0] - p[0], q[1] - p[1]) or 1; return (q[0] - p[0]) / l, (q[1] - p[1]) / l
    side = lambda s: [(x - way(k)[1] * w / 2 * s * f, y + way(k)[0] * w / 2 * s * f) for k, (x, y) in enumerate(at) for f in [bend(at, k)]]
    a0 = math.degrees(math.atan2(way(0)[1], way(0)[0])); a1 = math.degrees(math.atan2(way(len(at) - 1)[1], way(len(at) - 1)[0]))
    return side(1) + arc(*at[-1], w / 2, a1 + 90, a1 - 90, 8)[1:-1] + side(-1)[::-1] + arc(*at[0], w / 2, a0 - 90, a0 - 270, 8)[1:-1]


def bend(at, k):                                        # a corner is mitred
    if k in (0, len(at) - 1): return 1
    u = [at[k][i] - at[k - 1][i] for i in (0, 1)]; v = [at[k + 1][i] - at[k][i] for i in (0, 1)]; c = (u[0] * v[0] + u[1] * v[1]) / (math.hypot(*u) * math.hypot(*v)); return 1 / math.sqrt(max(.2, (1 + c) / 2))


def signs(w):                                           # width of the stroke → {sign: (advance, outlines)}
    ring = lambda r: [arc(300, 350, r, 0, -360, 40)[:-1]]; back = lambda a: a[::-1]
    def turned(from_, to, flip):                        # ↺ ↻: most of a circle with a head at its end
        c = arc(350, 345, 235, from_, to, 34); x, y = c[-1]; t = math.radians(to + 90); d = (math.cos(t), math.sin(t)); n = (-d[1], d[0]); h = 1.75 * w; o = [stroke(c, w), [(x - n[0] * h - d[0] * 20, y - n[1] * h - d[1] * 20), (x + d[0] * h * 1.5, y + d[1] * h * 1.5), (x + n[0] * h - d[0] * 20, y + n[1] * h - d[1] * 20)]]
        return 700, [[(700 - X, Y) for X, Y in q] for q in o] if flip else o
    def undo():                                         # ↶: an arch that comes down to the left, its head there
        c = arc(360, 270, 220, 0, 165, 24); x, y = c[-1]; h = 1.8 * w; return 700, [stroke(c, w), [(x - h, y + 10), (x + h, y + 10), (x - 12, y - h * 1.35)]]
    return {'✓': (720, [stroke([(110, 330), (290, 130), (610, 590)], w * 1.12)]), '→': (800, [stroke([(90, 340), (640, 340)], w), [(560, 340 + 2.1 * w), (720, 340), (560, 340 - 2.1 * w), (560 + .75 * w, 340)]]),
            '●': (600, ring(215)), '○': (600, ring(225) + [back(ring(225 - w)[0])]), '▾': (560, [[(90, 440), (470, 440), (280, 190)]]), '↺': turned(35, 330, False), '↻': turned(35, 330, True), '↶': undo()}


def clockwise(c, want):                                 # TrueType fills what goes round clockwise
    area = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(c, c[1:] + c[:1])); return c if (area < 0) == want else c[::-1]


def make(src, name, w, style):
    f = TTFont(src, recalcTimestamp=False); o = subset.Options(); o.layout_features = []; o.hinting = False; o.name_IDs = ['*']; o.notdef_outline = True; o.glyph_names = False; s = subset.Subsetter(o); s.populate(unicodes=CHARS); s.subset(f)
    k = f['head'].unitsPerEm / 1000; order = f.getGlyphOrder()
    for c, (wide, lines) in signs(w).items():
        pen = TTGlyphPen(None)
        for n, l in enumerate(lines):
            q = clockwise([(round(x * k), round(y * k)) for x, y in l], not (c == '○' and n == 1)); pen.moveTo(q[0]); [pen.lineTo(p) for p in q[1:]]; pen.closePath()
        g = 'sign%04X' % ord(c); order.append(g); f['glyf'][g] = pen.glyph(); f['hmtx'][g] = (round(wide * k), f['glyf'][g].xMin if hasattr(f['glyf'][g], 'xMin') else 0)
        for t in f['cmap'].tables:
            if t.isUnicode(): t.cmap[ord(c)] = g
    f.setGlyphOrder(order); u = f['head'].unitsPerEm; a, d = round(UP * u), round(DOWN * u); h, os2 = f['hhea'], f['OS/2']; h.ascent, h.descent, h.lineGap = a, -d, 0; os2.sTypoAscender, os2.sTypoDescender, os2.sTypoLineGap, os2.usWinAscent, os2.usWinDescent = a, -d, 0, a, d
    for r in f['name'].names:
        if r.nameID in (1, 3, 4, 6, 16): r.string = name.replace(' ', '') if r.nameID == 6 else name
        elif r.nameID in (2, 17): r.string = 'Regular'
    to = os.path.join(OUT, style + '.ttf'); f.save(to); print(to, os.path.getsize(to), len(f.getBestCmap()), 'characters')


if __name__ == '__main__':
    nunito, lora = sys.argv[1:3]; os.makedirs(OUT, exist_ok=True)
    make(nunito + '/600SemiBold/Nunito_600SemiBold.ttf', 'TerraMir Text', 84, 'Text'); make(nunito + '/800ExtraBold/Nunito_800ExtraBold.ttf', 'TerraMir Strong', 112, 'Strong'); make(lora + '/700Bold/Lora_700Bold.ttf', 'TerraMir Title', 92, 'Title')
    with open(os.path.join(OUT, 'OFL.txt'), 'w', encoding='utf-8') as t:
        t.write('The fonts of this game are made out of Nunito (Text.ttf, Strong.ttf) and Lora (Title.ttf); unity/tools/fonts/make.py says how.\n\n---- Nunito\n' + open(nunito + '/LICENSE_FONT', encoding='utf-8').read() + '\n---- Lora\n' + open(lora + '/LICENSE_FONT', encoding='utf-8').read().split('\n')[0] + '\nUnder the same license, printed above.\n')
