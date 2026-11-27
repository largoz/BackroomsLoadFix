"""Builds the Thunderstore icon: the original Backrooms icon with a red "FIX" stamp, so the package reads as
related to Backrooms but clearly not the original.

Usage: python3 make_icon.py <original icon.png> <output.png>
"""
import sys

from PIL import Image, ImageDraw, ImageFont

SIZE = 256
FONT_BLACK = "/usr/share/fonts/noto/NotoSans-Black.ttf"
RED = (224, 28, 28, 255)
OUTLINE = (40, 6, 6, 255)
TEXT = "FIX"
TEXT_SIZE = 74
ANGLE = -10
CENTER = (128, 196)
PAD_X, PAD_Y = 16, 6
BORDER = 7


def stamp():
    font = ImageFont.truetype(FONT_BLACK, TEXT_SIZE)
    probe = ImageDraw.Draw(Image.new("RGBA", (1, 1)))
    left, top, right, bottom = probe.textbbox((0, 0), TEXT, font=font, stroke_width=4)
    w, h = right - left + 2 * (PAD_X + BORDER), bottom - top + 2 * (PAD_Y + BORDER)
    layer = Image.new("RGBA", (w + 8, h + 8), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    box = [4, 4, 4 + w, 4 + h]
    d.rounded_rectangle(box, radius=10, outline=OUTLINE, width=BORDER + 4)
    d.rounded_rectangle([box[0] + 2, box[1] + 2, box[2] - 2, box[3] - 2], radius=9, outline=RED, width=BORDER)
    d.text((4 + PAD_X + BORDER - left, 4 + PAD_Y + BORDER - top), TEXT, font=font, fill=RED,
           stroke_width=4, stroke_fill=OUTLINE)
    return layer.rotate(ANGLE, resample=Image.BICUBIC, expand=True)


def main(original, out):
    img = Image.open(original).convert("RGBA").resize((SIZE, SIZE), Image.LANCZOS)
    s = stamp()
    img.alpha_composite(s, (CENTER[0] - s.width // 2, CENTER[1] - s.height // 2))
    img.convert("RGB").save(out, "PNG", optimize=True)


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
