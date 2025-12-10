"""
Basit ve tek amaçlı: fareyi küçük oynatarak bilgisayarın boşta kalmasını engelle.

Neden yalnızca fare? Kısa bir hareket, yazı yazmaktan daha az müdahaleci ve
uygulamaların giriş alanlarını kirletmiyor. Hareketler ekranda fark
edilmesin diye çok küçük tutulur.
"""

import argparse
import time

import pyautogui


def jitter_mouse(distance: int, pause: float) -> None:
    """Move the mouse a tiny amount left/right to signal activity."""

    # Fail-safe bir anda köşeye gitmeye çalışırsa script durmasın diye kapattık.
    pyautogui.FAILSAFE = False
    pyautogui.PAUSE = pause

    current_x, current_y = pyautogui.position()
    pyautogui.moveTo(current_x + distance, current_y, duration=0.05)
    pyautogui.moveTo(current_x, current_y, duration=0.05)


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description=(
            "Küçük mouse hareketleriyle boşta kalmayı engelleyen basit yardımcı."
        )
    )
    parser.add_argument(
        "--interval",
        type=float,
        default=60.0,
        help="Her hareket arasındaki süre (saniye). Varsayılan: 60",
    )
    parser.add_argument(
        "--distance",
        type=int,
        default=2,
        help="Fareyi oynatma mesafesi (piksel). Varsayılan: 2",
    )
    parser.add_argument(
        "--pause",
        type=float,
        default=0.05,
        help="pyautogui hareketleri arasındaki bekleme. Varsayılan: 0.05",
    )
    return parser.parse_args()


def main() -> None:
    args = parse_args()
    print(
        "Fareyi küçük aralıklarla oynatmaya başlıyorum. Ctrl+C ile çıkabilirsiniz. "
        f"Aralık: {args.interval}s, mesafe: {args.distance}px"
    )
    try:
        while True:
            jitter_mouse(args.distance, args.pause)
            time.sleep(args.interval)
    except KeyboardInterrupt:
        print("Durduruldu.")


if __name__ == "__main__":
    main()
