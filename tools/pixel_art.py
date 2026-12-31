from pathlib import Path
import struct
import zlib

ROOT = Path(__file__).resolve().parents[1] / "GodslayersLegacy"
TRANSPARENT = (0, 0, 0, 0)
OUTLINE = (15, 13, 24, 255)
WHITE = (255, 248, 214, 255)


def palette(main, dark, light, accent=None, secondary=None):
    return {
        "K": OUTLINE,
        "D": dark,
        "M": main,
        "L": light,
        "W": WHITE,
        "A": accent or light,
        "B": secondary or dark,
        "d": tuple(max(0, c - 24) for c in dark[:3]) + (255,),
        "s": tuple(max(0, c - 12) for c in main[:3]) + (255,),
        "l": tuple(min(255, c + 24) for c in main[:3]) + (255,),
    }


def canvas(width, height):
    return [[TRANSPARENT for _ in range(width)] for _ in range(height)]


def put(pixels, x, y, color):
    if 0 <= y < len(pixels) and 0 <= x < len(pixels[0]):
        pixels[y][x] = color


def stamp(destination, rows, x, y, colors, scale=1, flip=False):
    width = max(len(row) for row in rows)
    for source_y, row in enumerate(rows):
        for source_x, key in enumerate(row):
            if key == ".":
                continue
            if key not in colors:
                raise ValueError(f"Unknown palette key {key!r}")
            target_x = x + (width - source_x - 1 if flip else source_x) * scale
            target_y = y + source_y * scale
            for offset_y in range(scale):
                for offset_x in range(scale):
                    put(destination, target_x + offset_x, target_y + offset_y, colors[key])


def stamp_pixels(destination, source, x, y, flip=False):
    width = len(source[0])
    for source_y, row in enumerate(source):
        for source_x, color in enumerate(row):
            if color == TRANSPARENT:
                continue
            target_x = x + (width - source_x - 1 if flip else source_x)
            put(destination, target_x, y + source_y, color)


def sheet(frames):
    width = len(frames[0][0])
    frame_height = len(frames[0])
    result = canvas(width, frame_height * len(frames))
    for index, frame in enumerate(frames):
        for y in range(frame_height):
            result[index * frame_height + y] = list(frame[y])
    return result


def scale_pixels(pixels, factor):
    result = canvas(len(pixels[0]) * factor, len(pixels) * factor)
    for y, row in enumerate(pixels):
        for x, color in enumerate(row):
            for offset_y in range(factor):
                for offset_x in range(factor):
                    put(result, x * factor + offset_x, y * factor + offset_y, color)
    return result


def detail_item(pixels, name):
    if "Blade" in name or name == "SolarEdge":
        for x, y in ((54, 4), (50, 10), (46, 16), (42, 22), (38, 28), (34, 34), (30, 40), (26, 46)):
            put(pixels, x, y, WHITE)
        for x, y in ((52, 8), (44, 20), (36, 32), (28, 44)):
            put(pixels, x, y, OUTLINE)
        for x, y in ((8, 48), (16, 52), (24, 56)):
            put(pixels, x, y, GOLD["W"])
    elif "Staff" in name or "Wand" in name or "Rod" in name or "Scepter" in name:
        for x, y in ((20, 8), (28, 12), (36, 8), (30, 40), (34, 48), (38, 56)):
            put(pixels, x, y, WHITE)
    elif "Helmet" in name or "Breastplate" in name or "Leggings" in name:
        for x, y in ((10, 10), (30, 10), (20, 20), (10, 30), (30, 30)):
            put(pixels, x, y, GOLD["W"])


def detail_npc(pixels, name):
    frame_height = len(pixels) // (4 if name in ("Aurelion", "Sylvana", "Thalassa", "Gephest", "Eol") else 2)
    frames = 4 if frame_height == 96 else 2
    for frame in range(frames):
        base = frame * frame_height
        for x, y in ((8, 20), (16, 16), (24, 12), (72, 20), (80, 16), (88, 12)):
            if x < len(pixels[0]):
                put(pixels, x, base + y, WHITE)
        for x, y in ((40, 40), (56, 40), (48, 64)):
            put(pixels, x, base + y, GOLD["W"])


def detail_projectile(pixels):
    frame_height = 32 if len(pixels) != 96 else 48
    frames = len(pixels) // frame_height
    for frame in range(frames):
        base = frame * frame_height
        for x, y in ((4, 26), (8, 22), (12, 18), (20, 8)):
            if x < len(pixels[0]) and base + y < len(pixels):
                put(pixels, x, base + y, WHITE)


def save(path, pixels):
    path.parent.mkdir(parents=True, exist_ok=True)
    height = len(pixels)
    width = len(pixels[0])
    raw = b"".join(b"\x00" + b"".join(bytes(color) for color in row) for row in pixels)

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xFFFFFFFF)

    data = b"\x89PNG\r\n\x1a\n"
    data += chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0))
    data += chunk(b"IDAT", zlib.compress(raw, 9))
    data += chunk(b"IEND", b"")
    path.write_bytes(data)


GEM = (
    "..KKKK..",
    ".KLLLLK.",
    "KLLWWLLK",
    "KLWMMWLK",
    "KLWMMWLK",
    "KLLMMMLK",
    ".KLLLLK.",
    "..KKKK..",
)

CORE = (
    "...KKKK...",
    ".KKAAAAKK.",
    "KAAK..KAAK",
    "KAK.KK.KAK",
    "KA.KLLK.KA",
    "K.KLWLK.KA",
    "K.KLWLK.KA",
    "KA.KLLK.KA",
    "KAK.KK.KAK",
    "KAAK..KAAK",
    ".KKAAAAKK.",
    "...KKKK...",
)

SPIKE = (
    "....KK..",
    "...KAAK.",
    "..KALAAK",
    ".KALWWWK",
    "KALWWWWK",
    ".KALWWK.",
    "..KAAK..",
    "...KK...",
)

def pixel_row(width, *segments):
    row = ["."] * width
    for start, end, key in segments:
        start = max(0, start)
        end = min(width - 1, end)
        if start > end:
            continue
        for x in range(start, end + 1):
            row[x] = key
    return "".join(row)


BLADE_RUNS = (
    ((27, 28, "K"),),
    ((26, 29, "K"), (27, 28, "M")),
    ((25, 30, "K"), (26, 29, "M"), (27, 28, "L")),
    ((24, 31, "K"), (25, 30, "M"), (26, 29, "L"), (27, 28, "W")),
    ((23, 31, "K"), (24, 30, "M"), (25, 29, "L"), (26, 28, "W"), (29, 30, "A")),
    ((22, 31, "K"), (23, 30, "M"), (24, 29, "L"), (25, 28, "W"), (29, 30, "A")),
    ((21, 30, "K"), (22, 29, "M"), (23, 28, "L"), (24, 27, "W"), (28, 29, "A")),
    ((20, 29, "K"), (21, 28, "M"), (22, 27, "L"), (23, 26, "W"), (27, 28, "A")),
    ((19, 28, "K"), (20, 27, "M"), (21, 26, "L"), (22, 25, "W"), (26, 27, "A")),
    ((18, 27, "K"), (19, 26, "M"), (20, 25, "L"), (21, 24, "W"), (25, 26, "A")),
    ((17, 26, "K"), (18, 25, "M"), (19, 24, "L"), (20, 23, "W"), (24, 25, "A")),
    ((16, 25, "K"), (17, 24, "M"), (18, 23, "L"), (19, 22, "W"), (23, 24, "A")),
    ((15, 24, "K"), (16, 23, "M"), (17, 22, "L"), (18, 21, "W"), (22, 23, "A")),
    ((14, 23, "K"), (15, 22, "M"), (16, 21, "L"), (17, 20, "W"), (21, 22, "A")),
    ((13, 22, "K"), (14, 21, "M"), (15, 20, "L"), (16, 19, "W"), (20, 21, "A")),
    ((12, 21, "K"), (13, 20, "M"), (14, 19, "L"), (15, 18, "W"), (19, 20, "A")),
    ((11, 20, "K"), (12, 19, "M"), (13, 18, "L"), (14, 17, "W"), (18, 19, "A")),
    ((10, 19, "K"), (11, 18, "M"), (12, 17, "L"), (13, 16, "W"), (17, 18, "A")),
    ((9, 18, "K"), (10, 17, "M"), (11, 16, "L"), (12, 15, "W"), (16, 17, "A")),
    ((8, 17, "K"), (9, 16, "M"), (10, 15, "L"), (11, 14, "W"), (15, 16, "A")),
    ((7, 16, "K"), (8, 15, "M"), (9, 14, "L"), (10, 13, "W"), (14, 15, "A")),
    ((6, 15, "K"), (7, 14, "M"), (8, 13, "L"), (9, 12, "W"), (13, 14, "A")),
    ((5, 14, "K"), (6, 13, "M"), (7, 12, "L"), (8, 11, "W"), (12, 13, "A")),
    ((4, 13, "K"), (5, 12, "M"), (6, 11, "L"), (7, 10, "W"), (11, 12, "A")),
    ((3, 12, "K"), (4, 11, "M"), (5, 10, "L"), (6, 9, "W"), (10, 11, "A")),
    ((2, 11, "K"), (3, 10, "M"), (4, 9, "L"), (5, 8, "W"), (9, 10, "A")),
    ((0, 5, "K"), (1, 4, "D"), (6, 9, "K"), (10, 12, "K")),
    ((0, 3, "K"), (1, 2, "D"), (5, 8, "K"), (9, 11, "K")),
    ((0, 2, "K"), (1, 1, "D"), (4, 7, "K"), (8, 10, "K")),
    ((0, 1, "K"), (3, 6, "K"), (7, 9, "K")),
    ((0, 0, "K"), (2, 5, "K"), (6, 8, "K")),
    ((0, 0, "K"), (1, 3, "K"), (5, 7, "K")),
)

BLADE_CURVE = {4: 0, 5: 1, 6: 2, 7: 2, 8: 3, 9: 3, 10: 4, 11: 4, 12: 4, 13: 4, 14: 3, 15: 3, 16: 2, 17: 2, 18: 1, 19: 1}


def curved_blade_row(index, segments):
    shift = BLADE_CURVE.get(index, 0)
    shifted = tuple((start + shift, end + shift, key) for start, end, key in segments)
    return pixel_row(32, *shifted)


BLADE = tuple(curved_blade_row(index, segments) for index, segments in enumerate(BLADE_RUNS))

SHAFT = (
    ".KKK..",
    "KDDDK.",
    "KDMMDK",
    "KDMLK.",
    "KDMMDK",
    "KDDDK.",
)

BOW = (
    "....KK..........",
    "...KMMK.........",
    "..KMLMK.........",
    ".KML..MK........",
    "KML....MK.......",
    "KML.....MK......",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML......MK.....",
    "KML.....MK......",
    "KML....MK.......",
    ".KML..MK........",
    "..KMLMK.........",
    "...KMMK.........",
    "....KK..........",
    "................",
    "................",
    "................",
)

STRING = tuple("K" for _ in range(24))

ARROW = (
    "KKKKKKKKKKKKKKKK",
    "KWWWWWWWWWWWWWWK",
    "KMMMMMMMMMMMMMMK",
    "KKKKKKKKKKKKKKKK",
)

GUN = (
    "......KKKKKKKKKKKKKKKK..",
    "....KKDDDDDDDDDDDDDDDDK.",
    "...KDDMMMMMMMMMMMMMMMMDK",
    "..KDDMMMLLLLLLMMMMMMMMDK",
    ".KDDMMMLWWWWWWLLMMMMMMDK",
    "KDDMMMLWWWWWWWWLLMMMMDK.",
    "KDDDKKKKKKKKKKKKKKKKKK..",
    "..KDDK....KDDK..........",
    "..KDDK....KDDK..........",
    ".KDDK......KDDK.........",
    ".KDDK......KDDK.........",
    "KDDK........KDDK........",
    "KKK..........KKK........",
    "........................",
)

WING = (
    "..........KKKK......",
    "........KKMMMMKK....",
    ".......KMMMLLLMMK...",
    "......KMMMLLLLLMMK..",
    ".....KMMMLLLLLLLMMK.",
    "....KMMMLLLLLLLLLMMK",
    "...KMMMLLLLLLLLLLLMK",
    "..KMMMLLLLLLLLLLLLMK",
    ".KMMMLLLLLLLLLLLLLMK",
    "KMMMLLLLLLLLLLLLLMK.",
    "KMMMLLLLLLLLLLLLMK..",
    ".KMMMLLLLLLLLLLMK...",
    "..KMMMLLLLLLLLMK....",
    "...KMMMLLLLLLMK.....",
    "....KMMMLLLLMK......",
    ".....KMMMLLMK.......",
    "......KMMMMK........",
    ".......KDDK.........",
    "......KDDDDK........",
    ".....KDDMMMDK.......",
    "....KDDK.KDDK.......",
    "...KDDK...KDDK......",
    "..KDDK.....KDDK.....",
    ".KDDK.......KDDK....",
    "KDDK.........KDDK...",
    "KDK...........KDK...",
    "KK.............KK...",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
)

FEATHER = (
    "...KK...",
    "..KMMK..",
    ".KMLMK..",
    "KMLLMK..",
    "KMLLLMK.",
    "KMLLLMK.",
    "KMLLLMK.",
    ".KMLMK..",
    ".KMLMK..",
    "..KMMK..",
    "..KDMK..",
    ".KDDMK..",
    "KDDK.KK.",
    "KDK..K..",
    "KK......",
    "........",
    "........",
    "........",
    "........",
    "........",
)

BODY = (
    "......KKKKKKKKKKKK......",
    "....KKDDDDDDDDDDDDKK....",
    "...KDDMMMMMMMMMMMMDDK...",
    "..KDDMMMLLLLLLLLMMMMDK..",
    ".KDDMMMLLWWWWWWLLMMMMDK.",
    "KDDMMMLLWWWWWWWWLLMMMMDK",
    "KDDMMMLLWWWWWWWWLLMMMMDK",
    "KDDMMMLLLLLLLLLLMMMMDDK.",
    ".KDDDDDDDDDDDDDDDDDDDDK.",
    "..KKDDDDDDDDDDDDDDDDKK..",
    "...KDDKDDDDDDDDDDKDDK...",
    "..KDDK.KDDDDDDDDK.KDDK..",
    ".KDDK..KDDDDDDDDK..KDDK.",
    ".KDK...KDDDDDDDDK...KDK.",
    ".KK....KDDDDDDDDK....KK.",
    ".......KDDDDDDDDK.......",
    "......KDDMMMMMMMDDK.....",
    ".....KDDMMMLLLMMMMDK....",
    ".....KDDMMMLWWLMMMMDK...",
    ".....KDDMMMLWWLMMMMDK...",
    ".....KDDMMMMMMMMMMDK....",
    "......KDDDDDDDDDDDK.....",
    ".....KDDK......KDDK.....",
    "....KDDK........KDDK....",
    "...KDDK..........KDDK...",
    "..KDDK............KDDK..",
    ".KDDK..............KDDK.",
    "KDDK................KDDK",
)

HEAD = (
    "...KK......KK...",
    "..KAAK....KAAK..",
    "..KAAAKKKKKAAAK.",
    ".KAAAAAAAAAAAAK.",
    "KAAKLLLLLLLLKAAK",
    "KAKLWWWWWWWWLKAK",
    "KAKLWWMMMMWWLKAK",
    "KAKLWWMMMMWWLKAK",
    "KAKLWWWWWWWWLKAK",
    "KAAKLLLLLLLLKAAK",
    ".KAAAAAAAAAAAAK.",
    "..KKDDDDDDDDKK..",
    "...KDDDDDDDDK...",
    "....KDDDDDDK....",
    ".....KKKKKK.....",
    "................",
)

ARM = (
    "...KKKK...",
    "..KDDDDK..",
    ".KDDMMMDK.",
    "KDDMMMLMDK",
    "KDDMMMLMDK",
    ".KDDDDDDK.",
    "..KDDDDK..",
    "...KDDK...",
    "...KDDK...",
    "..KDDDDK..",
    ".KDDMMMDK.",
    "KDDMMMLMDK",
    "KDDMMMLMDK",
    ".KDDDDDDK.",
    "..KDDDDK..",
    "...KDDK...",
    "...KDDK...",
    "..KDDDDK..",
    ".KDDMMMDK.",
    ".KKKKKKKK.",
)

HALO = (
    "...KKKKKKKKKKKK...",
    "..KAAAAAAAAAAAAK..",
    ".KAAK..KK..KAAK...",
    "KAAK..KLLK..KAAK..",
    ".KKK..KLLK..KKK...",
    "......KKKK........",
)

MOB_BODY = (
    ".....KKKK.....",
    "...KKMMMMKK...",
    "..KMMMLLMMMK..",
    ".KMMMLWWLMMMK.",
    "KMMMLWWWWLMMMK",
    "KMMMLWWWWLMMMK",
    ".KMMMLWWLMMMK.",
    "..KMMMMMMMMK..",
    "...KMMMMMMK...",
    "..KDMK.KDMK...",
    ".KDDK...KDDK..",
    "KDDK.....KDDK.",
    "KDK.......KDK.",
    "KK.........KK.",
    "..............",
    "..............",
)

CLAW = (
    "..KKK...",
    ".KAAAK..",
    "KALWWAK.",
    "KALWWAK.",
    ".KAAAK..",
    "..KDK...",
    ".KDDDK..",
    "..KKK...",
)

BOLT = (
    "........KK......",
    ".......KMMK.....",
    "......KMWWK.....",
    ".....KMWWWWK....",
    "KK..KMWWWWWWK...",
    "KAAKKMWWWWWWK...",
    ".KAAKMMMMMMMK...",
    "..KKKMMMMMK.....",
    "....KMMMK.......",
    "...KDMK.........",
    "..KDDK..........",
    ".KDDK...........",
    "KDDK............",
    "KKK.............",
    "................",
    "................",
)

BEAM = (
    "................",
    "................",
    "..KK............",
    ".KAAK.....KKK...",
    "KALWWK...KMMMK..",
    "KALWWWWKKKMWWWWK",
    ".KAAKMMMMMMMWWWWK",
    "..KKKMMMMMMMMMK.",
    "....KDDDDDDDK...",
    "...KDDK...KDDK..",
    "..KDDK.....KDDK.",
    ".KDDK.......KKK.",
    "KDDK............",
    "KKK.............",
    "................",
    "................",
)

ALTAR_TILE = (
    ".....KKKKKK.....",
    "....KDDDDDDK....",
    "...KDDMMMMDDK...",
    "...KDMMLLWMDK...",
    "...KDMMLLWMDK...",
    "...KDDMMMMDDK...",
    "....KDDDDDDK....",
    ".....KDDDDK.....",
    ".....KDDDDK.....",
    "....KDDDDDDK....",
    "...KDDMMMMDDK...",
    "..KDDMMMMMMMDDK.",
    ".KDDMMMMMMMMMMDDK",
    "KDDDDDDDDDDDDDDDK",
    ".KKKKKKKKKKKKKKK.",
    "................",
)

TILE_BASE = (
    "dddddddddddddddd",
    "dssssssssssssssd",
    "dslssssssssssssd",
    "dssssssssssssssd",
    "dssssslssssssssd",
    "dssssssssssssssd",
    "dssssssssslssssd",
    "dssssssssssssssd",
    "dssssssssssssssd",
    "dsslsssssssssssd",
    "dssssssssssssssd",
    "dssssssslssssssd",
    "dssssssssssssssd",
    "dssssssssssssssd",
    "dssssssssssssssd",
    "dddddddddddddddd",
)

ORE_PIXEL = (
    ".KK.",
    "KAAK",
    "KAWK",
    ".KK.",
)

INGOT = (
    "......KKKKKKKKKKKK......",
    "....KKDDDDDDDDDDDDKK....",
    "...KDDMMMMMMMMMMMMMDK...",
    "..KDDMMMLLLLLLMMMMMMDK..",
    ".KDDMMMLWWWWWWLLMMMMDK..",
    "KDDMMMLWWWWWWWWLLMMMMDK.",
    "KDDMMMLLLLLLLLLLMMMMDK..",
    ".KDDDDDDDDDDDDDDDDDDK...",
    "..KKKKKKKKKKKKKKKKKKK...",
    "........................",
    "........................",
    "........................",
)

ARMOR_HEAD = (
    "....KK......KK......",
    "...KAAK....KAAK.....",
    "...KAAKKKKKKAAK.....",
    "..KAAAAAAAAAAK......",
    ".KAAKLLLLLLKAAK.....",
    ".KAKLWWWWWWLKAK.....",
    "KAAKLWMMMMWLKAAK....",
    "KAAKLWMMMMWLKAAK....",
    ".KAKLWWWWWWLKAK.....",
    ".KAAKLLLLLLKAAK.....",
    "..KAAAAAAAAAAK......",
    "...KKDDDDDDKK.......",
    "....KDDDDDDK........",
    ".....KKKKKK.........",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
)

ARMOR_BODY = (
    "....KKKKKKKKKK......",
    "..KKDDDDDDDDDDKK....",
    ".KDDMMMMMMMMMMDDK...",
    "KDDMMMLLLLLLMMMMDK..",
    "KDMMLLWWWWWWLLMMDK..",
    "KDMMLWWWWWWWWLLMDK..",
    "KDDMMMLLLLLLLMMMMDK.",
    ".KDDDDDDDDDDDDDDDK..",
    "..KDDK......KDDK....",
    ".KDDK........KDDK...",
    "KDDK..........KDDK..",
    "KDK............KDK..",
    "KK..............KK..",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
)

ARMOR_LEGS = (
    "....KKKKKKKKKK......",
    "..KKDDDDDDDDDDKK....",
    ".KDDMMMMMMMMMMDDK...",
    "KDDMMMLLLLLLMMMMDK..",
    "KDDMMMMMMMMMMMMMMDK.",
    ".KDDDDDDDDDDDDDDDK..",
    "..KDDK......KDDK....",
    "..KDDK......KDDK....",
    ".KDDK........KDDK...",
    ".KDDK........KDDK...",
    "KDDK..........KDDK..",
    "KDDK..........KDDK..",
    "KDK............KDK..",
    "KKK............KKK..",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
    "....................",
)

GOLD = palette((238, 178, 55, 255), (104, 55, 30, 255), (255, 232, 142, 255), (90, 180, 240, 255))
AQUA = palette((60, 205, 215, 255), (25, 70, 115, 255), (175, 248, 244, 255), (235, 250, 255, 255))
FIRE = palette((235, 82, 38, 255), (90, 28, 35, 255), (255, 196, 82, 255), (255, 238, 160, 255))
GREEN = palette((70, 185, 100, 255), (28, 80, 48, 255), (184, 248, 150, 255), (240, 220, 120, 255))
STORM = palette((145, 115, 235, 255), (55, 40, 115, 255), (218, 214, 255, 255), (100, 220, 255, 255))
STEEL = palette((115, 135, 160, 255), (40, 48, 65, 255), (210, 225, 235, 255), (245, 245, 255, 255))
RED = palette((190, 35, 50, 255), (60, 18, 30, 255), (255, 120, 80, 255), (255, 210, 120, 255))


def item_canvas():
    return canvas(32, 32)


def save_item(name, pixels):
    pixels = scale_pixels(pixels, 2)
    detail_item(pixels, name)
    save(ROOT / "Content" / "Items" / f"{name}.png", pixels)


def make_blade(colors, accent=False):
    p = item_canvas()
    hilt = GOLD if colors is AQUA else RED if colors is GOLD else FIRE
    metal = STEEL if colors is not STEEL else GOLD
    stamp(p, BLADE, 0, 0, colors)
    stamp(p, SPIKE, 21, 3, metal)
    stamp(p, SPIKE, 17, 9, metal, flip=True)
    stamp(p, SPIKE, 13, 15, metal)
    stamp(p, SPIKE, 3, 20, hilt)
    stamp(p, SPIKE, 12, 22, hilt, flip=True)
    stamp(p, CORE, 0, 20, hilt)
    stamp(p, GEM, 7, 25, colors)
    if accent:
        stamp(p, SPIKE, 25, 7, metal)
        stamp(p, SPIKE, 8, 17, hilt, flip=True)
    return p


def make_staff(colors, ring=True):
    p = item_canvas()
    stamp(p, SHAFT * 4, 13, 10, GOLD)
    stamp(p, CORE, 4, 0, colors, scale=2)
    stamp(p, SPIKE, 2, 5, GOLD)
    stamp(p, SPIKE, 24, 5, GOLD, flip=True)
    stamp(p, SPIKE, 7, 0, STEEL)
    stamp(p, SPIKE, 19, 0, STEEL, flip=True)
    if ring:
        stamp(p, HALO, 6, 0, colors)
    stamp(p, GEM, 13, 25, RED if colors is not RED else AQUA)
    return p


def make_bow(colors):
    p = item_canvas()
    stamp(p, BOW, 5, 2, colors)
    stamp(p, STRING, 17, 3, colors)
    stamp(p, ARROW, 8, 14, colors)
    stamp(p, GEM, 3, 22, colors)
    return p


def make_gun(colors):
    p = item_canvas()
    stamp(p, GUN, 4, 8, colors)
    stamp(p, GEM, 19, 3, colors)
    stamp(p, SPIKE, 3, 20, colors)
    return p


def make_whip(colors):
    p = item_canvas()
    for index, (x, y) in enumerate(((3, 24), (7, 20), (11, 16), (15, 12), (19, 8), (23, 4))):
        stamp(p, CLAW, x, y, colors, flip=index % 2 == 0)
    stamp(p, GEM, 2, 25, colors)
    return p


def make_ore(colors):
    p = item_canvas()
    stamp(p, GEM, 3, 5, colors)
    stamp(p, GEM, 15, 3, colors)
    stamp(p, GEM, 9, 15, colors)
    for x, y in ((2, 20), (24, 12), (20, 25), (5, 14)):
        stamp(p, ORE_PIXEL, x, y, colors)
    return p


def make_ingot(colors):
    p = item_canvas()
    stamp(p, INGOT, 4, 10, colors)
    stamp(p, GEM, 23, 3, colors)
    return p


def make_accessory(index, colors):
    p = item_canvas()
    stamp(p, CORE, 10, 5, colors)
    stamp(p, GEM, 12, 18, colors)
    stamp(p, SPIKE, 5 + index * 2, 3, colors)
    stamp(p, SPIKE, 21 - index, 21, colors, flip=True)
    return p


def make_spark(index, colors):
    p = item_canvas()
    stamp(p, CORE, 10, 9, colors)
    for x, y in ((3, 3), (23, 3), (3, 23), (23, 23)):
        stamp(p, SPIKE, x, y, colors)
    stamp(p, GEM, 12, 12, colors)
    return p


def make_altar(index, colors):
    p = item_canvas()
    stamp(p, ARMOR_BODY, 6, 5, colors)
    stamp(p, CORE, 10, 8, colors)
    stamp(p, SPIKE, 4, 2, colors)
    stamp(p, SPIKE, 22, 2, colors, flip=True)
    return p


def make_armor(part, colors):
    rows = {"Head": ARMOR_HEAD, "Body": ARMOR_BODY, "Legs": ARMOR_LEGS}[part]
    p = canvas(20, 20)
    stamp(p, rows, 0, 0, colors)
    return p


def make_buff(index, colors):
    p = canvas(16, 16)
    stamp(p, CORE if index % 2 == 0 else GEM, 2, 2, colors)
    stamp(p, SPIKE, 0, 0, colors)
    stamp(p, SPIKE, 10, 10, colors, flip=True)
    return p


def make_tile(base_colors, ore_colors, positions):
    p = canvas(16, 16)
    stamp(p, TILE_BASE, 0, 0, base_colors)
    for x, y in positions:
        stamp(p, ORE_PIXEL, x, y, ore_colors)
    return p


def make_biome(index, colors):
    p = canvas(16, 16)
    stamp(p, WING, 0, 0, colors)
    stamp(p, WING, 15, 0, colors, flip=True)
    stamp(p, CORE, 4, 4, colors)
    return p


def make_wing(colors, frame):
    p = canvas(24, 24)
    positions = ((0, 8), (3, 4), (6, 1), (10, 0), (14, 2), (17, 5))
    if frame == 2:
        positions = ((0, 5), (2, 1), (5, 0), (9, 0), (13, 1), (17, 3))
    for x, y in positions:
        stamp(p, FEATHER, x, y, colors)
    stamp(p, SPIKE, 13, 12, colors)
    stamp(p, GEM, 15, 15, colors)
    return p


def make_boss(index, colors, frame):
    p = canvas(48, 48)
    body_colors = palette(colors["M"], STEEL["D"], colors["L"], colors["A"], STEEL["M"])
    flap = (0, 2, 0, -2)[frame]
    wing = make_wing(colors, frame)
    stamp_pixels(p, wing, 0, 5 + flap)
    stamp_pixels(p, wing, 24, 5 - flap, flip=True)
    stamp(p, ARM, 6, 18 - flap, body_colors)
    stamp(p, ARM, 32, 18 + flap, body_colors, flip=True)
    stamp(p, BODY, 12, 12, body_colors)
    stamp(p, SPIKE, 9, 13, colors)
    stamp(p, SPIKE, 31, 13, colors, flip=True)
    stamp(p, HEAD, 16, 1 + flap // 2, body_colors)
    stamp(p, CORE if frame != 2 else GEM, 18, 22, colors)
    stamp(p, GEM, 20, 35, colors)
    if index in (0, 4):
        stamp(p, HALO, 14, 0, colors)
    if index == 1:
        stamp(p, CLAW, 4, 28, colors)
        stamp(p, CLAW, 36, 28, colors, flip=True)
    if index == 3:
        stamp(p, GUN, 0, 25, colors)
        stamp(p, GUN, 24, 25, colors, flip=True)
    return p


def make_mob(index, colors, frame):
    p = canvas(24, 24)
    flap = frame * 2
    if index == 0:
        stamp(p, FEATHER, 0, 3 - flap, colors)
        stamp(p, FEATHER, 16, 3 + flap, colors, flip=True)
        stamp(p, FEATHER, 2, 7 + flap, colors)
        stamp(p, FEATHER, 14, 7 - flap, colors, flip=True)
    elif index == 1:
        stamp(p, CLAW, 0, 8, colors)
        stamp(p, CLAW, 16, 8, colors, flip=True)
    else:
        stamp(p, ARM, 1, 8 - flap, colors)
        stamp(p, ARM, 17, 8 + flap, colors, flip=True)
    body_colors = palette(colors["M"], STEEL["D"], colors["L"], colors["A"], STEEL["M"])
    stamp(p, MOB_BODY, 4, 4, body_colors)
    stamp(p, GEM, 9, 8, colors)
    return p


def make_bolt(colors):
    p = canvas(16, 16)
    stamp(p, BOLT, 0, 0, colors)
    stamp(p, ORE_PIXEL, 0, 12, colors)
    stamp(p, ORE_PIXEL, 3, 10, colors)
    stamp(p, SPIKE, 0, 7, colors)
    stamp(p, GEM, 10, 2, colors)
    return p


def make_minion(colors, frame):
    p = canvas(24, 24)
    stamp(p, WING, 0, 2 + frame * 2, colors)
    stamp(p, WING, 16, 2 - frame * 2, colors, flip=True)
    stamp(p, MOB_BODY, 4, 4, colors)
    stamp(p, CORE, 7, 7, colors)
    return p


def generate_items():
    save_item("AquaBlade", make_blade(AQUA, True))
    save_item("SolarEdge", make_blade(GOLD, True))
    save_item("PyroWand", make_staff(FIRE))
    save_item("VerdantRod", make_staff(GREEN))
    save_item("CycloneStaff", make_staff(STORM))
    save_item("StormScepter", make_staff(STORM, False))
    save_item("SolariteBow", make_bow(GOLD))
    save_item("TidalLongbow", make_bow(AQUA))
    save_item("SolariteGun", make_gun(GOLD))
    save_item("ThornWhip", make_whip(GREEN))
    for name, colors in (("SolariteOreItem", GOLD), ("AquamariniteOreItem", AQUA), ("PyroclastOreItem", FIRE)):
        save_item(name, make_ore(colors))
    for name, colors in (("SolariteBar", GOLD), ("AquamariniteBar", AQUA), ("PyroclastBar", FIRE)):
        save_item(name, make_ingot(colors))
    for index, colors in enumerate((GOLD, AQUA, FIRE)):
        save_item(f"Accessory{index}", make_accessory(index, colors))
    for index, colors in enumerate((GOLD, GREEN, AQUA, FIRE, STORM)):
        save_item(f"Spark{index}", make_spark(index, colors))
        save_item(f"Altar{index}", make_altar(index, colors))
        save_item(f"Summon{index}", make_spark(index, colors))
    for prefix, colors in (("Solarite", GOLD), ("Titan", FIRE)):
        for part, suffix in (("Head", "Helmet"), ("Body", "Breastplate"), ("Legs", "Leggings")):
            name = prefix + suffix
            pixels = make_armor(part, colors)
            save_item(name, pixels)
            equipment = scale_pixels(pixels, 2)
            detail_item(equipment, name)
            save(ROOT / "Content" / "Items" / f"{name}_{part}.png", equipment)


def generate_npcs():
    boss_colors = (GOLD, GREEN, AQUA, FIRE, STORM)
    for index, name in enumerate(("Aurelion", "Sylvana", "Thalassa", "Gephest", "Eol")):
        frames = [make_boss(index, boss_colors[index], frame) for frame in range(4)]
        pixels = scale_pixels(sheet(frames), 2)
        detail_npc(pixels, name)
        save(ROOT / "Content" / "NPCs" / f"{name}.png", pixels)
    mob_colors = (AQUA, AQUA, FIRE)
    for index, name in enumerate(("SkyWisp", "ReefCrab", "ForgeHound")):
        frames = [make_mob(index, mob_colors[index], frame) for frame in range(2)]
        pixels = scale_pixels(sheet(frames), 2)
        detail_npc(pixels, name)
        save(ROOT / "Content" / "NPCs" / f"{name}.png", pixels)


def generate_projectiles():
    bolt_colors = (GOLD, GREEN, AQUA, FIRE, STORM)
    frames = []
    for colors in bolt_colors:
        frames.append(make_bolt(colors))
    pixels = scale_pixels(sheet(frames), 2)
    detail_projectile(pixels)
    save(ROOT / "Content" / "Projectiles" / "ElementalBolt.png", pixels)
    beam = canvas(16, 16)
    stamp(beam, BEAM, 0, 0, FIRE)
    pixels = scale_pixels(sheet([beam]), 2)
    detail_projectile(pixels)
    save(ROOT / "Content" / "Projectiles" / "PyroBeam.png", pixels)
    bullet = canvas(16, 16)
    stamp(bullet, BOLT, 0, 0, GOLD)
    pixels = scale_pixels(sheet([bullet]), 2)
    detail_projectile(pixels)
    save(ROOT / "Content" / "Projectiles" / "SolarBullet.png", pixels)
    minion_frames = [make_minion(AQUA, frame) for frame in range(2)]
    pixels = scale_pixels(sheet(minion_frames), 2)
    detail_projectile(pixels)
    save(ROOT / "Content" / "Projectiles" / "VerdantMinion.png", pixels)
    whip = canvas(32, 32)
    stamp(whip, BOW, 5, 2, GREEN)
    stamp(whip, CLAW, 21, 20, GREEN)
    pixels = scale_pixels(sheet([whip]), 2)
    save(ROOT / "Content" / "Projectiles" / "ThornWhip.png", pixels)


def generate_tiles_and_icons():
    tile_specs = (
        ("SkyMarble", STEEL, GOLD, ((2, 3), (11, 5), (5, 11))),
        ("SolariteOre", STEEL, GOLD, ((2, 2), (10, 4), (5, 10), (12, 12))),
        ("AquamariniteOre", STEEL, AQUA, ((3, 4), (11, 2), (6, 11))),
        ("PyroclastOre", STEEL, FIRE, ((2, 10), (10, 3), (5, 6), (12, 12))),
        ("ForgeStone", FIRE, STEEL, ((3, 3), (11, 11))),
    )
    for name, base, ore, positions in tile_specs:
        save(ROOT / "Content" / "Tiles" / f"{name}.png", make_tile(base, ore, positions))
    altar_names = ("AurelionAltar", "SylvanaAltar", "ThalassaAltar", "GephestAltar", "EolAltar")
    for index, name in enumerate(altar_names):
        pixels = canvas(16, 16)
        stamp(pixels, ALTAR_TILE, 0, 0, (GOLD, GREEN, AQUA, FIRE, STORM)[index])
        save(ROOT / "Content" / "Tiles" / f"{name}.png", pixels)
    for index, name in enumerate(("SkyHighlandsIcon", "TitanForgeIcon")):
        save(ROOT / "Content" / "Biomes" / f"{name}.png", scale_pixels(make_biome(index, (GOLD, FIRE)[index]), 2))
    buff_names = ("ElementalMinionBuff", "SolariteFury", "AquamariniteFlow", "PyroclastHeat", "SolariteSetBonus", "TitanSetBonus")
    buff_colors = (AQUA, GOLD, AQUA, FIRE, GOLD, FIRE)
    for index, name in enumerate(buff_names):
        pixels = make_buff(index, buff_colors[index])
        save(ROOT / "Content" / "Buffs" / f"{name}.png", scale_pixels(pixels, 2))


def generate_mod_icons():
    icon = canvas(100, 100)
    stamp_pixels(icon, scale_pixels(make_boss(0, GOLD, 0), 2), 2, 2)
    save(ROOT / "icon.png", icon)
    small = canvas(30, 30)
    stamp(small, CORE, 9, 8, GOLD)
    stamp(small, SPIKE, 1, 1, GOLD)
    stamp(small, SPIKE, 21, 1, GOLD, flip=True)
    stamp(small, SPIKE, 1, 21, GOLD)
    stamp(small, SPIKE, 21, 21, GOLD, flip=True)
    save(ROOT / "icon_small.png", small)


def main():
    generate_items()
    generate_npcs()
    generate_projectiles()
    generate_tiles_and_icons()
    generate_mod_icons()
    print("Generated explicit-pixel assets")


if __name__ == "__main__":
    main()
