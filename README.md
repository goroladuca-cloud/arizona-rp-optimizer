# Arizona RP Optimizer — Winter Pro Edition v2.1.0

Автономная утилита для Windows 10/11 с зимним интерфейсом и **индивидуальным подбором оптимизации под железо каждого ПК и ноутбука** (CPU, GPU, ОЗУ, ноутбук/ПК). Работает полностью оффлайн, без вреда для железа и с полным откатом в один клик.

## Индивидуальный подход (3 адаптивных профиля)

1. **Ультра-слабый (Potato)** — Intel HD/UHD, слабые встройки, 2 ядра, ≤6 ГБ ОЗУ: сжатые текстуры («Слабый ПК»), отключение тяжёлых шейдер-плагинов (`NormalMapFix.asi`, `RealSkybox.SA.asi`, `skygrad.asi`, `timecycle24.asi`), `ModernDisplay.ini` (`VSync=0`, `Hi-Z=1`, `DXT-кеш=1`, `aniso=1x`, дистанция `110`), безопасный пул памяти без вылетов.
2. **Слабый ПК / Ноутбук** — 6–12 ГБ ОЗУ, Vega 8, RX 560X, GTX 750–1050, MX150–MX450: 100+ FPS, отключение `NormalMapFix.asi` и `skygrad.asi`, снижение прорисовки в `arizona.set` (`0.925`) и `ModernDisplay.ini` (дистанция `180`, `VSync=0`, `Hi-Z=1`, `aniso=2x`), `stream.ini` до 1 ГБ, `preload`, `fpslimit=150`.
3. **Средний / Игровой ПК** — 12+ ГБ ОЗУ и мощные GPU: 120–200 FPS с чёткой картинкой (`aniso=8x`, дистанция `350`, `fpslimit=200`, `stream.ini` 1 ГБ).

## Все возможности (v2.1.0)

- **Проверка зависимостей** — автоматически проверяет наличие `DirectX 9 Runtime`, `VC++ Redist x86`, `Vulkan`, `ASI Loader`, `MoonLoader` и `SAMPFUNCS` с отчётом в журнале.
- **Очистка памяти стрима (`ArzStreamCleaner.lua`)** — автоматически освобождает память стрима при заполнении >72% (убирает фризы и вылеты на ЦР/АБ) + ручная команда в игре **`/sclean`**.
- **Снятие лимита 60 FPS у CEF-интерфейсов (`ArzCefFpsUnlock.lua`)** — разблокирует плавность CEF-меню и привязывает `cef_host.exe` / `cef_process.exe` к дискретной видеокарте.
- **Опциональный режим DXVK (Vulkan)** — отдельный тумблер с авто-генерацией `dxvk.conf` и защитой от конфликта с `ModernDisplay`.
- **Глубокая очистка кеша и временных файлов** — чистит `cef\!CEFLOG*.txt`, кеш лаунчера (`Cache`, `Code Cache`, `GPUCache`, `DawnCache`, `logs`), `SAMP\cache` и `crashlog` (скриншоты, чатлоги и моды не трогает).
- **ModernDisplay v3.0.9** (DirectX 11 / DXGI Flip Model, Hi-Z culling, DXT mip cache) + **ModernFpsBoost v1.1.13** (60+ SSE2/SSE4.1 CPU фиксов) — вшиты оффлайн. Автор плагинов: [xKumorio](https://github.com/xKumorio).
- **Видеокарта, Windows, питание и охлаждение** — дискретная GPU, фикс DX9, Game Mode ВКЛ, Xbox Game Bar / DVR ВЫКЛ, ЦП от сети `50–100%` (Turbo Boost) + активное охлаждение (`SYSCOOLPOL = 1`).
- **Полный безопасный откат** — кнопка **«Откатить изменения (.bak)»** возвращает все файлы, включает отключённые `.asi`, удаляет установленные плагины и Lua-скрипты.

## Скачать

Скачай и запусти `ArizonaOptimizer.exe` прямо из этого репозитория или из раздела [Releases](https://github.com/goroladuca-cloud/arizona-rp-optimizer/releases).
