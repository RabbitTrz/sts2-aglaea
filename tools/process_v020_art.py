"""v0.2.0 卡图 / 遗物 / 药水批处理：
- 卡图：1000x760 大图 -> 250x190 小图；大图原样入包。
- 遗物：500x500 大图 -> 250x250 图标 + 250x250 outline（alpha 转黑）+ 500x500 大图。
- 药水：500x500 -> 250x250 图标 + 250x250 outline + 500x500 大图。

outline 的规则：保留原图 alpha，RGB 全部涂黑（"涂黑有色区域"），
与游戏现有遗物 outline 的格式一致。
"""
import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
SRC = Path(r"C:\Users\28415\Desktop\自我练习\杀戮尖塔自制mod\aglaea\img\v0.2.0")
IMG = ROOT / "Aglaea" / "images"
PREVIEW = ROOT / "tools" / "tmp_art"
PREVIEW.mkdir(parents=True, exist_ok=True)

CARDS = {
    "打击": "aglaea_attack",
    "防御": "aglaea_defend",
    "浪漫的试炼": "aglaea_trial_romance",
    "门径的试炼": "aglaea_trial_pathway",
    "纷争的试炼": "aglaea_trial_strife",
    "死生的试炼": "aglaea_trial_life_death",
    "理性的试炼": "aglaea_trial_reason",
    "天空的试炼": "aglaea_trial_sky",
    "诡计的试炼": "aglaea_trial_trickery",
    "负世的试炼": "aglaea_trial_world_bearing",
    "律法的试炼": "aglaea_trial_law",
    "海洋的试炼": "aglaea_trial_ocean",
    "岁月的试炼": "aglaea_trial_time",
    "大地的试炼": "aglaea_trial_earth",
    "真我的试炼": "aglaea_trial_true_self",
}

RELICS = {
    "熔光手链-新": "aglaea_molten_bracelet",
    "识刻锚": "aglaea_knowledge_anchor",
    "金枝誓言": "aglaea_golden_branch_oath",
    "黑日狮鹫的头": "aglaea_black_sun_griffin_head",
}

POTIONS = {
    "阿赖耶华": "aglaea_alaya_flower",
    "仙馔秘酿": "aglaea_ambrosia_brew",
    "英雄变量": "aglaea_hero_variable",
}


def black_outline(image: Image.Image) -> Image.Image:
    """保留 alpha，RGB 置黑。"""
    outline = Image.new("RGBA", image.size, (0, 0, 0, 0))
    outline.putalpha(image.getchannel("A"))
    return outline


def process_cards() -> list[tuple[str, Image.Image]]:
    out_dir = IMG / "cards"
    big_dir = out_dir / "big"
    out_dir.mkdir(parents=True, exist_ok=True)
    big_dir.mkdir(parents=True, exist_ok=True)

    previews = []
    for zh, slug in CARDS.items():
        src = SRC / "card" / f"{zh}.png"
        image = Image.open(src).convert("RGBA")
        if image.size != (1000, 760):
            image = image.resize((1000, 760), Image.LANCZOS)
        image.save(big_dir / f"{slug}.png", optimize=True)
        small = image.resize((250, 190), Image.LANCZOS)
        small.save(out_dir / f"{slug}.png", optimize=True)
        previews.append((slug, small))
    return previews


def process_relics() -> list[tuple[str, Image.Image, Image.Image]]:
    out_dir = IMG / "relics"
    big_dir = out_dir / "big"
    out_dir.mkdir(parents=True, exist_ok=True)
    big_dir.mkdir(parents=True, exist_ok=True)

    previews = []
    for zh, slug in RELICS.items():
        src = SRC / "relic" / f"{zh}.png"
        image = Image.open(src).convert("RGBA")
        if image.size != (500, 500):
            image = image.resize((500, 500), Image.LANCZOS)

        image.save(big_dir / f"{slug}.png", optimize=True)
        small = image.resize((250, 250), Image.LANCZOS)
        small.save(out_dir / f"{slug}.png", optimize=True)
        outline = black_outline(small)
        outline.save(out_dir / f"{slug}_outline.png", optimize=True)
        previews.append((slug, small, outline))
    return previews


def process_potions() -> list[tuple[str, Image.Image, Image.Image]]:
    out_dir = IMG / "potions"
    big_dir = out_dir / "large"
    out_dir.mkdir(parents=True, exist_ok=True)
    big_dir.mkdir(parents=True, exist_ok=True)

    previews = []
    for zh, slug in POTIONS.items():
        src = SRC / "potion" / f"{zh}.png"
        image = Image.open(src).convert("RGBA")
        if image.size != (500, 500):
            image = image.resize((500, 500), Image.LANCZOS)

        image.save(big_dir / f"{slug}.png", optimize=True)
        small = image.resize((250, 250), Image.LANCZOS)
        small.save(out_dir / f"{slug}.png", optimize=True)
        outline = black_outline(small)
        outline.save(out_dir / f"{slug}_outline.png", optimize=True)
        previews.append((slug, small, outline))
    return previews


EXTRA_POWERS = {
    "叠茧": "stack_cocoon_power",
    "苦难织者": "sorrow_weaver_auto_play_power",
}


def fit_canvas(image: Image.Image, size: int, fill: float = 0.92) -> Image.Image:
    """等比缩放到 size*fill 内并居中。"""
    scale = (size * fill) / max(image.size)
    image = image.resize(
        (max(1, round(image.width * scale)), max(1, round(image.height * scale))),
        Image.LANCZOS,
    )
    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    canvas.paste(image, ((size - image.width) // 2, (size - image.height) // 2), image)
    return canvas


def process_extra_powers() -> list[tuple[str, Image.Image]]:
    out_dir = IMG / "powers"
    big_dir = out_dir / "big"
    out_dir.mkdir(parents=True, exist_ok=True)
    big_dir.mkdir(parents=True, exist_ok=True)

    previews = []
    for zh, slug in EXTRA_POWERS.items():
        src = SRC / "raw" / f"{zh}.png"
        image = Image.open(src).convert("RGBA")

        if image.width < 250:
            # 苦难织者只有 60px：放大后轻微锐化，减轻糊感。
            big = image.resize((500, 500), Image.LANCZOS).filter(
                ImageFilter.UnsharpMask(radius=1.6, percent=55, threshold=2)
            )
            small = image.resize((250, 250), Image.LANCZOS).filter(
                ImageFilter.UnsharpMask(radius=1.0, percent=55, threshold=2)
            )
            big.save(big_dir / f"{slug}.png", optimize=True)
            small.save(out_dir / f"{slug}.png", optimize=True)
        else:
            big = image.resize((500, 500), Image.LANCZOS)
            big.save(big_dir / f"{slug}.png", optimize=True)
            small = image.resize((250, 250), Image.LANCZOS)
            small.save(out_dir / f"{slug}.png", optimize=True)

        previews.append((slug, small))

    # 光速螺旋桨：程序绘制的矢量风叶图标（中心圆 + 4 片叶子，绿色实心 + 黑描边）。
    slug = "aglaea_light_speed_strength_power"
    icon = draw_light_speed_icon()
    icon.resize((500, 500), Image.LANCZOS).save(big_dir / f"{slug}.png", optimize=True)
    small = icon.resize((250, 250), Image.LANCZOS)
    small.save(out_dir / f"{slug}.png", optimize=True)
    previews.append((slug, small))
    return previews


def _cubic(p0, p1, p2, p3, n: int = 120):
    points = []
    for i in range(n + 1):
        t = i / n
        mt = 1 - t
        x = mt**3 * p0[0] + 3 * mt * mt * t * p1[0] + 3 * mt * t * t * p2[0] + t**3 * p3[0]
        y = mt**3 * p0[1] + 3 * mt * mt * t * p1[1] + 3 * mt * t * t * p2[1] + t**3 * p3[1]
        points.append((x, y))
    return points


def draw_light_speed_icon() -> Image.Image:
    """中心圆 + 4 片对称叶子；绿色实心、黑色描边。1000x1000 超采样后缩小。"""
    size = 1000
    center = size // 2
    green = (64, 200, 90, 255)
    black = (0, 0, 0, 255)
    stroke = 14
    reach = 430
    width = 240
    hub_radius = 115

    # 单片叶子（朝上），再旋转 4 份。
    start = (0, -hub_radius * 0.4)
    tip = (0, -reach)
    leaf = [start]
    leaf += _cubic(start, (width * 0.95, -reach * 0.35), (width * 0.75, -reach * 0.82), tip)
    leaf += _cubic(tip, (-width * 0.75, -reach * 0.82), (-width * 0.95, -reach * 0.35), start)

    icon = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(icon)
    for k in range(4):
        radians = math.radians(90 * k)
        ca, sa = math.cos(radians), math.sin(radians)
        points = [
            (center + x * ca - y * sa, center + x * sa + y * ca)
            for x, y in leaf
        ]
        draw.polygon(points, fill=green, outline=black, width=stroke)

    draw.ellipse(
        (center - hub_radius, center - hub_radius, center + hub_radius, center + hub_radius),
        fill=green,
        outline=black,
        width=stroke,
    )
    return icon


def preview_grid(items, filename, with_outline: bool) -> None:
    cell = 250
    cols = 5
    rows = (len(items) + cols - 1) // cols
    width = cell * cols * (2 if with_outline else 1)
    sheet = Image.new("RGB", (width, cell * rows), (20, 20, 20))
    for i, item in enumerate(items):
        slug, small = item[0], item[1]
        x = (i % cols) * cell
        y = (i // cols) * cell
        bg = Image.new("RGBA", (cell, cell), (20, 20, 20, 255))
        sheet.paste(Image.alpha_composite(bg, small).convert("RGB"), (x, y))
        if with_outline:
            outline = item[2]
            out_bg = Image.new("RGBA", (cell, cell), (255, 255, 255, 255))
            sheet.paste(
                Image.alpha_composite(out_bg, outline).convert("RGB"),
                (x + cell * cols, y),
            )
    sheet.save(PREVIEW / filename)
    print("preview:", PREVIEW / filename)


def main() -> None:
    cards = process_cards()
    relics = process_relics()
    potions = process_potions()
    extras = process_extra_powers()

    # 卡图太多，单独做缩略联系表。
    cell = 260
    cols = 4
    rows = (len(cards) + cols - 1) // cols
    sheet = Image.new("RGB", (cell * cols, cell * rows), (20, 20, 20))
    for i, (_, small) in enumerate(cards):
        sheet.paste(small.convert("RGB"), ((i % cols) * cell + 5, (i // cols) * cell + 5))
    sheet.save(PREVIEW / "trial_cards_final.png")

    preview_grid(relics, "relics_final_icons_outlines.png", with_outline=True)
    preview_grid(potions, "potions_final_icons_outlines.png", with_outline=True)

    cell = 250
    sheet = Image.new("RGB", (cell * len(extras), cell), (20, 20, 20))
    for i, (_, small) in enumerate(extras):
        bg = Image.new("RGBA", (cell, cell), (20, 20, 20, 255))
        sheet.paste(Image.alpha_composite(bg, small).convert("RGB"), (i * cell, 0))
    sheet.save(PREVIEW / "extra_powers_final.png")

    print(f"完成：卡牌 {len(cards)}、遗物 {len(relics)}、药水 {len(potions)}、补充能力 {len(extras)}")


if __name__ == "__main__":
    main()
