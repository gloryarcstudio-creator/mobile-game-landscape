# Step U857: paints Resources/TerraMir/Textures/Lanes.png, the kinds of path beside the flagstones of HeadlandPaving (Core/Lanes): bricks laid herringbone, planks, cobbles and gravel.
#   python3 lanes.py [Textures folder] [preview.jpg]
# Two tiles across and two down (from the upper left: brick, planks; cobbles, gravel). As in VillageCladding, each closes on itself and stands in a margin of its own pattern, a 14th of it wide.
import sys
import numpy as np
from PIL import Image

CELL, CONTENT, FINE = 512, 448, 2
N = CONTENT * FINE
luck = np.random.default_rng(857)
Y, X = np.mgrid[0:N, 0:N] / N


# noise that closes on itself, about 0, of features so large (parts of the tile); stretch: longer along x
def noise(size, stretch=1.0):
    f = np.fft.fftfreq(N) * N
    q = np.exp(-((f[None, :] * stretch) ** 2 + f[:, None] ** 2) * (size * 2.2) ** 2)
    a = np.fft.ifft2(np.fft.fft2(luck.standard_normal((N, N))) * q).real
    return a / a.std()


def soft(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


# stones by a loose grid: which one a point belongs to and how far it is from the joint, in parts of the tile
def stones(cells, loose):
    at = luck.uniform(.5 - loose, .5 + loose, (cells, cells, 2))
    gx, gy = np.floor(X * cells).astype(int), np.floor(Y * cells).astype(int)
    best = np.full((3, N, N), 9.0)
    who = np.zeros((N, N), int)
    near = np.zeros((N, N, 2))
    sites = []
    for dy in (-2, -1, 0, 1, 2):
        for dx in (-2, -1, 0, 1, 2):
            cx, cy = gx + dx, gy + dy
            p = at[cy % cells, cx % cells]
            px, py = (cx + p[..., 0]) / cells, (cy + p[..., 1]) / cells
            sites.append((px, py, (cy % cells) * cells + cx % cells))
    for px, py, k in sites:
        d = np.hypot(X - px, Y - py)
        less = d < best[0]
        best[0] = np.where(less, d, best[0])
        who = np.where(less, k, who)
        near[..., 0] = np.where(less, px, near[..., 0])
        near[..., 1] = np.where(less, py, near[..., 1])
    edge = np.full((N, N), 9.0)
    for px, py, k in sites:      # to the line half way to every other one; a little rounded where two lines meet
        ox, oy = px - near[..., 0], py - near[..., 1]
        l = np.hypot(ox, oy)
        other = l > 1e-9
        d = np.where(other, ((px + near[..., 0]) / 2 - X) * ox / np.maximum(l, 1e-9) + ((py + near[..., 1]) / 2 - Y) * oy / np.maximum(l, 1e-9), 9)
        r = .10 / cells
        edge = np.where(other, -r * np.logaddexp(-edge / r, -d / r), edge)
    return who, edge


# a rounded box of half sizes hx, hy: how far inside
def box(x, y, hx, hy, r):
    qx, qy = np.abs(x) - hx + r, np.abs(y) - hy + r
    return -(np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r)


# the colour of things that rise from a joint: base and joint are colours, own: a shade for every thing, deep: how round their edges are
def paint(edge, who, base, joint, own, tint, gap, deep, grain, relief=.55):
    n = who.max() + 1
    high = soft(0, deep, edge - gap)
    slope = (np.roll(high, 1, 0) - np.roll(high, -1, 0) + np.roll(high, 1, 1) - np.roll(high, -1, 1)) * deep * N * .25
    light = 1 - relief * slope * .42
    shade = 1 + luck.uniform(-own, own, n)[who] + grain
    warm = luck.uniform(-tint, tint, n)[who]
    c = np.array(base)[None, None, :] * shade[..., None] * light[..., None]
    c = c * np.stack([1 + warm, 1 + warm * .2, 1 - warm], -1)
    j = np.array(joint)[None, None, :] * (1 + .10 * noise(.012) + .06 * noise(.05))[..., None]
    cover = soft(gap - .6 / N, gap + 1.8 / N, edge)
    under = 1 - .30 * soft(gap * 2.2, 0, edge)      # the joint is darkest beside the stone
    return j * (under * (1 - cover) + cover)[..., None] * (1 - cover)[..., None] + c * cover[..., None]


def brick():
    u = 8
    x, y = X * u, Y * u
    cx, cy = np.floor(x).astype(int), np.floor(y).astype(int)
    fx, fy = x - cx, y - cy
    k = (cx - cy) % 4
    flat = k < 2
    lx = np.where(flat, np.where(k == 0, fx - 1, fx), fx - .5)
    ly = np.where(flat, fy - .5, np.where(k == 2, fy, fy - 1))
    edge = np.where(flat, box(lx, ly, 1, .5, .13), box(lx, ly, .5, 1, .13)) / u
    ix, iy = np.where(k == 1, cx - 1, cx) % u, np.where(k == 3, cy + 1, cy) % u
    who = iy * u + ix + np.where(flat, 0, u * u)
    grain = .045 * noise(.006) + .05 * noise(.03) - .10 * soft(1.5, 2.6, noise(.009))
    return paint(edge, who, (192, 112, 84), (206, 184, 152), .13, .035, .0055, .016, grain)


def planks():
    n = 7
    y = Y * n
    k = np.floor(y).astype(int)
    edge = (.5 - np.abs(y - k - .5)) / n
    wave = noise(.05, 8)
    rings = np.sin((y - k) * 17 + wave * 1.5 + k * 2.1) * .5 + .5
    grain = .055 * noise(.004, 20) + .05 * noise(.02, 10) - .085 * soft(.62, 1, rings) + .03 * noise(.12)
    return paint(edge, k, (178, 120, 70), (74, 46, 28), .12, .03, .0065, .013, grain, .45)


def cobbles():
    who, edge = stones(7, .30)
    grain = .05 * noise(.008) + .06 * noise(.035)
    return paint(edge, who, (158, 160, 158), (122, 120, 96), .15, .035, .005, .034, grain, .8)


def gravel():
    who, edge = stones(26, .32)
    grain = .05 * noise(.01) + .035 * noise(.09)
    a = paint(edge, who, (206, 192, 165), (168, 150, 120), .13, .05, .0022, .009, grain, .6)
    return a


def tile(a):
    a = np.clip(a, 0, 255).reshape(CONTENT, FINE, CONTENT, FINE, 3).mean((1, 3))
    m = (CELL - CONTENT) // 2
    return np.pad(a, ((m, m), (m, m), (0, 0)), mode='wrap')


if __name__ == '__main__':
    to = sys.argv[1] if len(sys.argv) > 1 else '../../TerraMir/Assets/TerraMir/Resources/TerraMir/Textures'
    rows = np.concatenate([np.concatenate([tile(brick()), tile(planks())], 1), np.concatenate([tile(cobbles()), tile(gravel())], 1)], 0)
    Image.fromarray((rows + .5).astype(np.uint8)).save(to + '/Lanes.png', optimize=True)
    if len(sys.argv) > 2:
        m, c = (CELL - CONTENT) // 2, CONTENT
        Image.fromarray(np.concatenate([np.tile(rows[y + m:y + m + c, x + m:x + m + c], (2, 2, 1)) for y in (0, CELL) for x in (0, CELL)], 1).astype(np.uint8)).save(sys.argv[2], quality=90)
