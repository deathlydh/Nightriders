# Как писать новый инструментарий (Расширение Unity MCP)

Если перед вами стоит задача, которую невозможно решить с помощью стандартного набора инструментов (например, требуется симулировать клик мыши по кастомному окну редактора, выполнить специфический импорт, настроить кастомный свет на сцене или автоматизировать экспорт WebGL сборки), вы **должны и можете написать свой собственный MCP-инструмент на C#**.

---

## 1. Принцип работы расширения

Каждый кастомный инструмент компилируется компилятором Unity прямо в проекте. MCP-сервер, запущенный в Unity, автоматически сканирует сборки на наличие атрибутов `[AiToolType]` и `[AiTool]` и регистрирует их в системе. После этого инструмент становится доступен для вызова через `run-tool` или `run-system-tool`.

---

## 2. Пошаговый гайд по созданию инструмента

### Шаг 1. Создание C# класса
Напишите класс C# в папке `Assets/Editor/` (или любой другой папке, компилируемой в редакторскую сборку). Класс должен удовлетворять следующим требованиям:
1. Быть в пространстве имен `com.IvanMurzak.Unity.MCP.Editor.API`.
2. Быть помеченным атрибутом `[AiToolType]`.
3. Быть `public partial class` с именем, начинающимся на `Tool_` (например, `Tool_MyMouseSimulator`).
4. Методы должны быть помечены атрибутом `[AiTool("my-tool-name", Title = "Category / Tool Name")]` и иметь атрибуты `[Description]` для параметров.
5. Любой вызов Unity API должен происходить на главном потоке редактора через `MainThread.Instance.Run` (для синхронных методов) или `MainThread.Instance.RunAsync` (для асинхронных).

### Шаг 2. Использование инструмента `unity-skill-create`
Для записи и регистрации скрипта на вашей стороне используйте системный инструмент `unity-skill-create`.
Запишите JSON-аргументы во временный файл и вызовите:
```powershell
npx.cmd unity-mcp-cli run-system-tool unity-skill-create --input-file C:\Users\mrart\.gemini\antigravity\brain\6182f396-40ca-44c2-ab37-d1f099dcb04d\scratch\create_args.json
```

---

## 3. Шаблон C# скрипта (Пример симуляции клика мыши / нажатия кнопок)

Если вам нужно симулировать клики в Unity Editor или вызвать метод у кастомного окна:

```csharp
#nullable enable
using System;
using System.ComponentModel;
using com.IvanMurzak.McpPlugin;
using com.IvanMurzak.ReflectorNet.Utils;
using com.IvanMurzak.Unity.MCP.Editor.Utils;
using AIGD;
using UnityEditor;
using UnityEngine;

namespace com.IvanMurzak.Unity.MCP.Editor.API
{
    [AiToolType]
    public partial class Tool_EditorInteraction
    {
        [AiTool("editor-click-button", Title = "Interaction / Click Button")]
        [Description("Находит кастомную кнопку на сцене или в окне и симулирует её нажатие.")]
        public string ClickButton(
            [Description("Имя кнопки или путь к ней в иерархии сцены.")] string buttonPath
        )
        {
            return MainThread.Instance.Run(() =>
            {
                // Ищем объект кнопки
                var buttonGo = GameObject.Find(buttonPath);
                if (buttonGo == null)
                    throw new ArgumentException($"Кнопка '{buttonPath}' не найдена на сцене.");

                // Пытаемся получить компонент UnityEngine.UI.Button
                var uiButton = buttonGo.GetComponent<UnityEngine.UI.Button>();
                if (uiButton != null)
                {
                    uiButton.onClick.Invoke(); // Симулируем нажатие UI-кнопки
                    
                    // Обновляем UI
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    EditorUtils.RepaintAllEditorWindows();
                    
                    return $"Успешно нажата UI кнопка '{buttonPath}'";
                }

                return $"Объект '{buttonPath}' найден, но не содержит компонента Button.";
            });
        }
    }
}
```

---

## 4. Важные правила при разработке инструментов

1. **Мгновенное обновление редактора**:
   Если ваш инструмент меняет сцену, префабы или ассеты, в конце метода (внутри `MainThread.Instance.Run`) всегда вызывайте:
   ```csharp
   AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
   EditorUtils.RepaintAllEditorWindows();
   ```
   Без этого изменения не отобразятся на экране редактора и скриншотах, хотя физически будут применены.

2. **Обработка ошибок**:
   Всегда валидируйте входящие параметры на старте метода и выбрасывайте понятные исключения (`ArgumentException`, `InvalidOperationException`). Текст ошибки возвращается AI-агенту, и он сможет автоматически скорректировать свои действия.

3. **Сложные возвращаемые типы данных (AIGD)**:
   Если ваш инструмент должен возвращать сложную структуру данных (а не просто строку), объявите класс структуры в пространстве имен `AIGD` в качестве самостоятельного (не вложенного) типа в отдельном файле (например, `Assets/Editor/Data/MyResult.cs`), и возвращайте его напрямую или через `ResponseCallValueTool<T>`. Это сгенерирует красивую и понятную JSON-схему для AI-агента.
