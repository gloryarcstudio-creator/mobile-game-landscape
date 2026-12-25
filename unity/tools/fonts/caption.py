# The letters a postcard is signed with (step U842): Title.ttf (Lora, see make.py) painted at 72 points, because a picture is put together without Unity's text (Core/Caption).
#   pip install pillow; python3 caption.py
# "TMC1", the size, how many; for each letter its code, left, top (from the line down), width, height, step in 64ths; then the letters' points, two in a byte; the whole deflated.
import os, struct, zlib
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '../../TerraMir/Assets/TerraMir/Resources/TerraMir'); SIZE = 72
CHARS = [*range(0x20, 0x7f), 0xa0, 0xab, 0xb7, 0xbb, *range(0xc0, 0x100), *range(0x401, 0x410), *range(0x410, 0x450), *range(0x451, 0x460), 0x490, 0x491, 0x2013, 0x2014, 0x2019, 0x201c, 0x201d, 0x201e, 0x2026, 0x2116]
font = ImageFont.truetype(os.path.join(OUT, 'Fonts/Title.ttf'), SIZE); head = b''; points = []; n = 0
for c in CHARS:
    x0, y0, x1, y1 = font.getbbox(chr(c), anchor='ls'); w, h = max(0, x1 - x0), max(0, y1 - y0); step = round(font.getlength(chr(c)) * 64)
    if c in (0x20, 0xa0): w = h = 0
    img = Image.new('L', (max(1, w), max(1, h)), 0); ImageDraw.Draw(img).text((-x0, -y0), chr(c), 255, font, anchor='ls'); head += struct.pack('<HhhHHH', c, x0, y0, w, h, step); n += 1
    if w and h: points += [min(15, (v * 15 + 127) // 255) for v in img.tobytes()]
if len(points) % 2: points.append(0)
raw = b'TMC1' + struct.pack('<HH', SIZE, n) + head + bytes(points[k] | points[k + 1] << 4 for k in range(0, len(points), 2)); z = zlib.compressobj(9, zlib.DEFLATED, -15); packed = z.compress(raw) + z.flush()
to = os.path.join(OUT, 'caption.bytes'); open(to, 'wb').write(packed); print(to, len(packed), 'of', len(raw), 'bytes,', n, 'letters')
