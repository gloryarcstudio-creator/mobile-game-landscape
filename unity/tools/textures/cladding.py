# Step U786: weaves Resources/TerraMir/Textures/VillageCladding.png out of the tiles of VillageSurfaces.png that Core/Cladding lays over the plain buildings.
#   python3 cladding.py [Textures folder] [preview.jpg]
# The painted tiles do not close on themselves: on a large roof or wall the next tile began with a hard line and in another tone. Here every tile gives up a strip at two of its sides, which is
# sewn over the opposite side along the line where both are most alike, and loses its broad shades. Only its light is kept (the buildings have their own colours): 128 of 255 is the mean, as light.
import sys
import numpy as np
from PIL import Image

# as Cladding.STUFF counts them from 1: column and row in VillageSurfaces, how much of the broad shades goes
STUFF = [('thatch', 2, 0, .7), ('tiles', 5, 2, .9), ('boards', 1, 2, .8), ('siding', 0, 0, .9), ('plaster', 1, 1, .6), ('stone', 2, 2, .8), ('flags', 7, 1, .8), ('leaves', 4, 1, .8), ('painted', 3, 0, .8), ('cloth', 5, 0, .5)]
CELL, CONTENT = 512, 448


def linear(a):
    a = a / 255.0
    return np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)


def painted(a):
    a = np.clip(a, 0, 1)
    return np.where(a <= .0031308, a * 12.92, 1.055 * a ** (1 / 2.4) - .055) * 255


def blur(a, s):
    k = np.exp(-.5 * (np.arange(-3 * s, 3 * s + 1) / s) ** 2)
    k /= k.sum()
    for axis in (0, 1):
        p = np.pad(a, [(3 * s, 3 * s) if i == axis else (0, 0) for i in (0, 1)], mode='symmetric')
        a = np.apply_along_axis(lambda v: np.convolve(v, k, 'valid'), axis, p)
    return a


# the line from top to bottom through a strip along which the difference is least; around: the strip closes on itself
def seam(cost, around):
    h, w = cost.shape
    c = np.concatenate([cost] * 3) if around else cost
    best = c.copy()
    come = np.zeros(c.shape, int)
    for y in range(1, len(c)):
        up = np.stack([np.concatenate([[1e9], best[y - 1, :-1]]), best[y - 1], np.concatenate([best[y - 1, 1:], [1e9]])])
        come[y] = up.argmin(0) - 1
        best[y] += up.min(0)
    x = int(best[-1].argmin())
    total = best[-1, x] / len(c)
    path = np.zeros(len(c), int)
    for y in range(len(c) - 1, -1, -1):
        path[y] = x
        x += come[y, x]
    return (path[h:2 * h] if around else path), total


# the tile without its last `over` columns: they are sewn over its first ones
def close(t, over, around):
    w = t.shape[1] - over
    a, b = t[:, w:], t[:, :over]
    cost = np.abs(a - b) + 1e-4
    edge = 6
    cost[:, :edge] += 9
    cost[:, -edge:] += 9
    path, total = seam(cost, around)
    m = 1 / (1 + np.exp(-(np.arange(over)[None, :] - path[:, None]) / 1.6))
    r = t[:, :w].copy()
    r[:, :over] = a * (1 - m) + b * m
    return r, total


def weave(t):
    best = None
    for over in range(40, 176, 3):
        cost = close(t, over, False)[1] + close(t.T, over, False)[1]
        if best is None or cost < best[0]:
            best = cost, over
    over = best[1]
    r = close(t.T, over, False)[0].T
    return close(r, over, True)[0], over, best[0]


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else '../../TerraMir/Assets/TerraMir/Resources/TerraMir/Textures'
    source = Image.open(folder + '/VillageSurfaces.png').convert('RGB')
    size = source.width // 8
    sheet = np.full((CELL * 4, CELL * 4), 188, np.uint8)
    show = Image.new('L', (5 * 460, 2 * 460))
    for n, (name, col, row, flat) in enumerate(STUFF):
        t = linear(np.asarray(source.crop((col * size + 5, row * size + 5, (col + 1) * size - 5, (row + 1) * size - 5))).astype(float)) @ np.array([.3, .5, .2])
        t = t / (blur(t, 48) / t.mean()) ** flat
        r, over, cost = weave(t)
        r = r / r.mean() * .5
        full = painted(r).round().astype(np.uint8)
        tile = np.asarray(Image.fromarray(full).resize((CONTENT, CONTENT), Image.LANCZOS))
        gutter = (CELL - CONTENT) // 2
        at = n % 4, n // 4
        sheet[at[1] * CELL:(at[1] + 1) * CELL, at[0] * CELL:(at[0] + 1) * CELL] = np.pad(tile, gutter, mode='wrap')
        print('%-8s sewn over %3d px, its size times %.3f, difference %.3f, brightest %.2f' % (name, over, r.shape[0] / (size * .96), cost, r.max() * 2))
        twice = Image.fromarray(np.tile(full, (2, 2))).resize((450, 450), Image.LANCZOS)
        show.paste(twice, (n % 5 * 460, n // 5 * 460))
    Image.fromarray(sheet).save(folder + '/VillageCladding.png')
    if len(sys.argv) > 2:
        show.save(sys.argv[2], quality=90)


main()
