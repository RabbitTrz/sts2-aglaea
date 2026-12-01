"""逐火试炼能力图标加工：
去掉发光晕 -> 图标本体改纯白 -> 外加黑色描边 -> 输出 250x250 / 500x500。

原始素材：'img/v0.2.0/raw/power' 下的 13 张中文命名 PNG（84x84）。
逐火之路复用旧的 ember_path_power.png（阈值单独调高，旧图的灰雾边缘需要更强过滤）。

算法：alpha 阈值取图标核心 -> 高斯平滑去掉锯齿 -> 4x 超采样 -> 外扩得到描边 ->
白色填充 + 黑色描边 -> 缩放到目标尺寸。
"""
from pathlib import Path

from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
RAW = Path(r"C:\Users\28415\Desktop\自我练习\杀戮尖塔自制mod\aglaea\img\v0.2.0\raw\power")
POWERS = ROOT / "Aglaea" / "images" / "powers"
BIG = POWERS / "big"
PREVIEW = ROOT / "tools" / "tmp_art"
PREVIEW.mkdir(parents=True, exist_ok=True)

WORK = 1000          # 内部工作分辨率（最终 250 的 4 倍）
CONTENT = 940        # 图标内容最大边长（留出描边边距）
OUTLINE = 12         # 工作分辨率下的描边半径 -> 250 图约 3px
CORE_THRESHOLD = 192 # alpha 核心阈值

MAPPING = {
    "浪漫": "romance_trial_power",
    "门径": "pathway_trial_power",
    "纷争": "strife_trial_power",
    "死生": "life_death_trial_power",
    "理性": "reason_trial_power",
    "天空": "sky_trial_power",
    "诡计": "trickery_trial_power",
    "负世": "world_bearing_trial_power",
    "律法": "law_trial_power",
    "海洋": "ocean_trial_power",
    "岁月": "time_trial_power",
    "大地": "earth_trial_power",
    "真我": "true_self_trial_power",
}


def process(path: Path, core_threshold: int = CORE_THRESHOLD) -> Image.Image:
    alpha = Image.open(path).convert("RGBA").getchannel("A")

    mask = alpha.point(lambda v: 255 if v >= core_threshold else 0)
    mask = mask.filter(ImageFilter.GaussianBlur(0.6))
    mask = mask.resize((WORK, WORK), Image.LANCZOS)
    mask = mask.filter(ImageFilter.GaussianBlur(2.0))
    mask = mask.point(lambda v: 255 if v >= 128 else 0)

    # 等比例缩放到 CONTENT 以内并居中，给描边留边距。
    mask = mask.crop(mask.getbbox())
    scale = CONTENT / max(mask.size)
    mask = mask.resize(
        (max(1, round(mask.width * scale)), max(1, round(mask.height * scale))),
        Image.LANCZOS,
    )
    canvas = Image.new("L", (WORK, WORK), 0)
    canvas.paste(mask, ((WORK - mask.width) // 2, (WORK - mask.height) // 2))

    # 外扩一圈做黑描边；再叠纯白本体。
    outline = canvas.filter(ImageFilter.MaxFilter(2 * OUTLINE + 1))
    result = Image.new("RGBA", (WORK, WORK), (0, 0, 0, 0))
    result.paste((0, 0, 0, 255), (0, 0), outline)
    result.paste((255, 255, 255, 255), (0, 0), canvas)
    return result


def save(big: Image.Image, slug: str) -> Image.Image:
    big.resize((500, 500), Image.LANCZOS).save(BIG / f"{slug}.png")
    small = big.resize((250, 250), Image.LANCZOS)
    small.save(POWERS / f"{slug}.png")
    return small


def main() -> None:
    previews = []
    for zh, slug in MAPPING.items():
        src = RAW / f"{zh}.png"
        if not src.exists():
            raise SystemExit(f"缺少素材：{src}")
        previews.append((slug, save(process(src), slug)))

    # 逐火之路：复用旧图，阈值更高以滤掉旧图的灰色雾边。
    ember = process(POWERS / "ember_path_power.png", core_threshold=208)
    previews.append(("ember_path_trial_power", save(ember, "ember_path_trial_power")))

    # 预览图（深色背景，5 列）。
    cell = 250
    cols = 5
    rows = (len(previews) + cols - 1) // cols
    sheet = Image.new("RGB", (cell * cols, cell * rows), (20, 20, 20))
    for i, (_, small) in enumerate(previews):
        bg = Image.new("RGBA", (cell, cell), (20, 20, 20, 255))
        sheet.paste(
            Image.alpha_composite(bg, small).convert("RGB"),
            ((i % cols) * cell, (i // cols) * cell),
        )
    sheet.save(PREVIEW / "trial_powers_final_dark.png")
    print(f"生成 {len(previews)} 个能力图标（250/500），预览：{PREVIEW / 'trial_powers_final_dark.png'}")


if __name__ == "__main__":
    main()
