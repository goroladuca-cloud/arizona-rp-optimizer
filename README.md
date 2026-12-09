# Arizona RP Optimizer

Лёгкая автономная утилита для Windows 10/11, которая автоматически оптимизирует **Arizona Role Play** и систему для повышения FPS и устранения фризов на слабых ноутбуках и ПК — без вреда для железа и с автоматическими резервными копиями (`.bak`).

## Возможности

- **Автопоиск игры и конфигов** на всех дисках (`gta_sa.exe`, `settings.json`, `sa-mp.cfg`, включая папки OneDrive).
- **Настройки лаунчера Arizona RP** — автоматически подбирает безопасный лимит памяти по объёму ОЗУ ПК (`1024–4096 МБ`), включает «Слабый ПК», отключает «Графика+», «Траву», HDR и `autoClean` (сохраняет JSON в UTF-8 без BOM).
- **Конфиги движка** — оптимизирует `sa-mp.cfg` (`multicore=1`, `fpslimit=90`, `disableheadmove=1`), `crashes.cfg`, `RealSkybox.SA.ini` и отключает фоновое логирование `SAMPFUNCS`.
- **ModernDisplay v3.0.9 (DirectX 11 / DXGI Flip Model)** — встроенная оффлайн-установка `ModernDisplay.asi` (быстрый Alt-Tab, снижение input lag, рендер через DX11). Автор плагина: [xKumorio/ModernDisplay](https://github.com/xKumorio/ModernDisplay).
- **ModernFpsBoost v1.1.13 (FPS Up)** — встроенная оффлайн-установка `ModernFpsBoost.asi` (60+ SSE2/SSE4.1 CPU и движковых оптимизаций). Автор плагина: [xKumorio/ModernFpsBoost](https://github.com/xKumorio/ModernFpsBoost).
- **Видеокарта и DirectX 9** — привязывает `gta_sa.exe` к дискретной видеокарте (Высокая производительность) и отключает оптимизацию во весь экран.
- **Игровой режим Windows** — включает Game Mode и отключает Xbox Game Bar / фоновую запись DVR.
- **Питание и охлаждение** — разблокирует Turbo Boost от сети (`100%`) и включает активную политику охлаждения (`SYSCOOLPOL = 1`).
- **Очистка логов** — удаляет старые краш-дампы и логи (скриншоты, чатлоги и моды не затрагиваются).
- **Безопасный откат** — кнопка **«Откатить изменения (.bak)»** возвращает все исходные файлы и удаляет установленные `.asi` плагины в один клик.

## Скачать

Скачай и запусти `ArizonaOptimizer.exe` прямо из этого репозитория или из раздела [Releases](https://github.com/goroladuca-cloud/arizona-rp-optimizer/releases).
Ничего дополнительно устанавливать не нужно — работает на любой Windows 10/11.
