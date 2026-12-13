# CleanLocker 🧹⌨️

Минималистичное приложение, которое блокирует клавиатуру, пока вы протираете её и периферию. Мышь остаётся активной — ею вы нажимаете кнопку разблокировки.

## 📥 Скачать

Готовые сборки лежат в [Releases](https://gitea.app.home/ExoSeamoth/CleanLocker/releases). Для приватного репозитория нужен вход в Gitea — после него архивы скачиваются напрямую.

| Платформа | Архив |
| --- | --- |
| Windows x64 | `CleanLocker-<версия>-win-x64.zip` |
| Windows ARM64 | `CleanLocker-<версия>-win-arm64.zip` |
| Linux x64 | `CleanLocker-<версия>-linux-x64.tar.gz` |
| Linux ARM64 | `CleanLocker-<версия>-linux-arm64.tar.gz` |
| macOS Intel | `CleanLocker-<версия>-osx-x64.zip` |
| macOS Apple Silicon | `CleanLocker-<версия>-osx-arm64.zip` |

`x64` — обычные Intel/AMD-процессоры, `arm64` — ARM (Snapdragon, Raspberry Pi, Apple Silicon). Рядом с архивами лежит `SHA256SUMS.txt` для проверки целостности.

### Windows

Распакуйте архив и запустите `CleanLocker.exe`. Сборка не подписана, поэтому SmartScreen может попросить «Подробнее → Выполнить всё равно».

### Linux

```bash
tar -xzf CleanLocker-<версия>-linux-x64.tar.gz
cd CleanLocker-<версия>-linux-x64
./CleanLocker
```

Нужна сессия **X11**. В Wayland глобальная блокировка клавиатуры невозможна — приложение сообщит об этом вместо молчаливого отказа. На системах без `libX11` приложение тоже покажет ошибку. Как и большинству .NET-приложений, для работы с локалями нужна `libicu`.

### macOS

Распакуйте архив, перетащите `CleanLocker.app` в «Программы». При первом запуске: правый клик по приложению → «Открыть». Для блокировки клавиатуры разрешите доступ в **Системные настройки → Конфиденциальность и безопасность → Универсальный доступ**. Сборка не подписана и не нотаризована, поэтому Gatekeeper может показать предупреждение.

## 💡 Как пользоваться

1. Запустите приложение.
2. Нажмите «Заблокировать клавиатуру».
3. Протрите клавиатуру — нажатия игнорируются.
4. Нажмите кнопку мышью или закройте окно, чтобы разблокировать.

## 🖥 Поддержка платформ

| Платформа | Блокировка | Ограничения |
| --- | --- | --- |
| Windows 10/11 x64/ARM64 | `WH_KEYBOARD_LL` | Нет |
| Linux x64/ARM64 | `XGrabKeyboard` (X11) | Wayland не поддерживается |
| macOS 11+ Intel/Apple Silicon | CoreGraphics event tap | Нужно разрешение Accessibility |

Блокируется только клавиатура. Мышь специально оставлена рабочей, иначе кнопку разблокировки нельзя было бы нажать.

## 🛠 Сборка из исходников

Нужен [.NET SDK 11](https://dotnet.microsoft.com/download).

```bash
git clone https://gitea.app.home/ExoSeamoth/CleanLocker.git
cd CleanLocker
dotnet run --project CleanLocker
```

Портативная сборка под текущую ОС:

```bash
dotnet publish ./CleanLocker/CleanLocker.csproj -c Release -r linux-x64 -o ./publish/linux-x64
```

## 🚀 Релизы

CI собирает и упаковывает все платформы на каждый push в `main`. Релиз создаётся автоматически при push тега:

```bash
git tag -a v1.0.0 -m "CleanLocker 1.0.0"
git push origin v1.0.0
```

Workflow создаст релиз, приложит архивы и `SHA256SUMS.txt`. Повторный запуск на тот же тег обновит релиз и заменит ассеты.

## 🧱 Стек

- C# / .NET 11
- AvaloniaUI 12

## 📄 Лицензия

Проект распространяется под лицензией [GPL-3.0](LICENSE.md).
