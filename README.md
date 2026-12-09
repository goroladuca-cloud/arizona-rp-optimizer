# Arizona RP Optimizer

Лёгкая автономная утилита для Windows 10/11, которая автоматически оптимизирует **Arizona Role Play** и систему для повышения FPS и устранения фризов на слабых ноутбуках и ПК — без вреда для железа и с автоматическими резервными копиями (`.bak`).

## Возможности

- **Автопоиск игры и конфигов** на всех дисках (`gta_sa.exe`, `settings.json`, `sa-mp.cfg`, включая папки OneDrive).
- **Настройки лаунчера Arizona RP** — автоматически подбирает безопасный лимит памяти по объёму ОЗУ ПК (`1024–4096 МБ`), включает «Слабый ПК», отключает «Графика+», «Траву» и HDR (сохраняет JSON в UTF-8 без BOM).
- **Конфиги движка** — оптимизирует `sa-mp.cfg` (`multicore=1`, `fpslimit=90`, `disableheadmove=1`), `crashes.cfg`, `RealSkybox.SA.ini` и отключает фоновое логирование `SAMPFUNCS`.
- **Видеокарта и DirectX 9** — привязывает `gta_sa.exe` к дискретной видеокарте (Высокая производительность) и отключает оптимизацию во весь экран.
- **Игровой режим Windows** — включает Game Mode и отключает Xbox Game Bar / фоновую запись DVR.
- **Питание и охлаждение** — разблокирует Turbo Boost от сети (`100%`) и включает активную политику охлаждения (`SYSCOOLPOL = 1`).
- **Очистка логов** — удаляет старые краш-дампы и логи (скриншоты, чатлоги и моды не затрагиваются).
- **Безопасный откат** — кнопка **«Откатить изменения (.bak)»** возвращает все исходные файлы в один клик.

## Сборка из исходников

Скомпилировать проект можно встроенным компилятором .NET Framework 4.x (без установки Visual Studio):

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /platform:anycpu /utf8output /win32icon:app.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /out:ArizonaOptimizer.exe Program.cs
```
