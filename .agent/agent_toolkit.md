# Доступный инструментарий агента (Unity MCP Playbook)

Для управления редактором Unity и проектом Nightriders вам доступен мощный набор инструментов, объединенных в систему **Unity MCP** (Model Context Protocol). Все эти инструменты вызываются через командную строку на вашей стороне.

---

## 1. Базовые правила вызова инструментов

Из-за особенностей парсинга кавычек в Windows-окружении (PowerShell и `cmd.exe`), **категорически запрещено** передавать сложные JSON-строки напрямую через аргумент `--input`. Это приводит к синтаксическим ошибкам разбора JSON.

### Единственно верный и безопасный способ вызова:
1. Создайте временный JSON-файл с аргументами в вашей рабочей директории кэша (папка `scratch` вашего conversation ID), например:
   `C:\Users\mrart\.gemini\antigravity\brain\6182f396-40ca-44c2-ab37-d1f099dcb04d\scratch\my_args.json`
2. Наполните этот файл валидным JSON-содержимым.
3. Вызовите команду через `run_command` с флагом `--input-file`, указав путь к этому файлу.
4. Рабочая директория (`Cwd`) для запуска команд всегда должна быть корнем проекта: `c:\Users\mrart\Документы\Fork\Nightriders`.

---

## 2. Категории инструментов и их запуск

Все инструменты разделены на две группы: **системные инструменты** (system-tools) и **инструменты уровня редактора** (tools).

### А. Системные инструменты (system-tools)
Используются для проверки связи, настройки MCP и создания других инструментов.
* **Синтаксис вызова**:
  ```powershell
  npx.cmd unity-mcp-cli run-system-tool <tool-name> --input-file <path_to_json>
  ```
* **Доступные системные инструменты**:
  * `ping` — проверка связи с Unity.
  * `unity-tool-list` — список всех доступных инструментов.
  * `unity-skill-create` — создание нового C# инструмента (см. [extending_toolkit.md](file:///c:/Users/mrart/Документы/Fork/Nightriders/.agent/extending_toolkit.md)).
  * `unity-skill-generate` — регенерация документации.

### Б. Обычные инструменты редактора (tools)
Используются для работы со сценой, объектами, ассетами и тестами.
* **Синтаксис вызова**:
  ```powershell
  npx.cmd unity-mcp-cli run-tool <tool-name> --input-file <path_to_json>
  ```
* **Доступные инструменты редактора**:
  * `editor-application-get-state` / `set-state` — просмотр и изменение режима игры (Play Mode / Compile / Pause).
  * `assets-find` / `get-data` / `modify` / `move` / `delete` — поиск и манипуляция ресурсами и файлами в проекте.
  * `scene-list-opened` / `open` / `save` / `unload` / `get-data` — управление сценами в редакторе.
  * `gameobject-find` / `create` / `modify` / `destroy` / `duplicate` — управление объектами на сцене или в префабе.
  * `gameobject-component-add` / `get` / `modify` / `destroy` — управление компонентами на объектах.
  * `assets-prefab-open` / `save` / `close` / `instantiate` — работа с префабами.
  * `script-read` / `update-or-create` / `delete` — работа с `.cs` файлами с автоматической компиляцией в редакторе.
  * `tests-run` — запуск тестов Unity (EditMode / PlayMode).
  * `screenshot-camera` / `game-view` / `scene-view` / `isolated` — визуальный захват экрана для контроля верстки UI и графики.
  * `package-list` / `search` / `add` / `remove` — управление пакетами UPM.
  * `reflection-method-find` / `call` — вызов произвольных C# методов редактора через рефлексию.
  * `profiler-start` / `stop` / `save-data` — сбор метрик производительности.

---

## 3. Супер-инструмент: Динамическое выполнение C# (`script-execute`)

Один из самых мощных инструментов в вашем распоряжении — `script-execute`. Он компилирует C# код на лету с помощью Roslyn и запускает его в контексте редактора Unity. Это позволяет вам выполнять глубокий аудит сцены и проверять внутреннее состояние объектов во время работы.

### Пример вызова для проверки баланса денег у игрока:
1. Записываем аргументы в JSON-файл:
   ```json
   {
     "csharpCode": "var moneyManager = UnityEngine.Object.FindAnyObjectByType<MoneyManager>(); return moneyManager != null ? $\"Coins: {moneyManager.GetMoneyCount()}\" : \"MoneyManager not found\";",
     "isMethodBody": true
   }
   ```
2. Вызываем команду:
   ```powershell
   npx.cmd unity-mcp-cli run-tool script-execute --input-file C:\Users\mrart\.gemini\antigravity\brain\6182f396-40ca-44c2-ab37-d1f099dcb04d\scratch\exec_args.json
   ```
3. Это позволяет выполнять произвольную логику без изменения кода самого проекта и без создания постоянных файлов!

---

## 4. Стандартный файловый инструментарий (Вне Unity MCP)

Помимо вызовов Unity MCP, вам всегда доступны локальные инструменты для работы с файлами на диске:
* `view_file` — чтение текстовых и бинарных файлов (изображения, pdf, аудио, видео).
* `write_to_file` — создание новых файлов.
* `replace_file_content` / `multi_replace_file_content` — редактирование существующих файлов.
* `grep_search` — быстрый полнотекстовый поиск по всей кодовой базе.
* `list_dir` — сканирование директорий.

Используйте локальные файловые инструменты для написания скриптов C#, редактирования конфигураций и ведения плейбука.
Для работы с запущенным редактором Unity и его сценами всегда переходите на **Unity MCP** команды.
