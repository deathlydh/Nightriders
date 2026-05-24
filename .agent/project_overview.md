# Обзор проекта Nightriders

Добро пожаловать в проект **Nightriders**! Данный документ содержит полное описание игры, её архитектуры и технического стека. Это поможет вам быстро сориентироваться в кодовой базе и структуре проекта.

---

## 1. Суть проекта и Игровой цикл

**Nightriders** — это казуальная аркадная дрифт-игра, созданная для платформы **Яндекс Игры**.

### Целевая аудитория и платформа:
* **Платформа**: WebGL (Яндекс Игры). Игра должна быстро загружаться, корректно работать во всех современных браузерах (включая мобильные браузеры внутри приложения Яндекс) и адаптироваться под любые разрешения экранов.
* **Управление**: Поддержка как клавиатуры (WASD / стрелки для ПК), так и сенсорных кнопок/джойстиков на экране (для мобильных устройств). Автоматическое определение платформы и переключение UI реализовано через интеграцию с Яндекс Играми.

### Основной игровой цикл (Core Loop):
1. **Главное меню**: Игрок выбирает автомобиль из гаража. Если автомобиль заблокирован, его можно купить за заработанные монеты.
2. **Заезд (Gameplay)**: Игрок едет по трассе, отправляя машину в занос (дрифт).
3. **Дрифт и Комбо**: За время непрерывного заноса игрок накапливает очки дрифта. Чем дольше длится занос, тем выше множитель комбо. Столкновение со стеной или препятствием сбрасывает накопленный множитель и текущие очки заезда.
4. **Сбор монет и Конвертация**: Накопленные очки дрифта конвертируются в монеты. Также монеты можно собирать прямо на трассе.
5. **Мета-игра**: Накопленные монеты сохраняются в профиле игрока на сервере Яндекс Игр. В магазине главного меню игрок открывает более быстрые и маневренные машины.

---

## 2. Технологический стек и Зависимости

* **Игровой движок**: Unity 6.2.
* **Язык программирования**: C# (.NET / Mono).
* **Сборка**: WebGL.
* **Интеграция с платформой**:
  * **YandexGame (YG SDK)** и **PluginYourGames**: Инструменты для прямого взаимодействия с API Яндекс Игр. Обеспечивают сохранение прогресса игрока в облако (Cloud Saves), отображение межстраничной рекламы (Interstitial Ads), рекламы за вознаграждение (Rewarded Video Ads) для удвоения монет, покупку внутриигровых товаров и интеграцию с таблицами лидеров (Leaderboards).
* **Физика автомобилей**: Кастомная аркадная физика, основанная на силах трения и контроле скольжения колес, оптимизированная для приятного дрифта на мобильных устройствах.
* **Дорожная система**: Использование дорожной системы Barmetler (`Barmetler.RoadSystem`) для генерации трасс и путей.
* **Интерфейс**: TextMesh Pro для качественного отображения шрифтов на любых разрешениях, кастомные WebGL-шаблоны для интеграции рекламы на этапе загрузки.

---

## 3. Архитектура и Структура папок

Скрипты проекта организованы в папке `Assets/_Scripts/` по функциональному признаку:

### 📂 Основные папки скриптов:
* **`Assets/_Scripts/Car/`** — физика, управление и поведение машины игрока:
  * [CarConfigSO.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarConfigSO.cs) — ScriptableObject с настройками физики конкретной машины (скорость, сила поворота, сцепление, коэффициенты дрифта).
  * [CarDriftController.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarDriftController.cs) — обработка сил заноса, скольжения и физического сцепления колес с дорогой.
  * [CarEngine.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarEngine.cs) — двигатель машины, трансмиссия и передача крутящего момента.
  * [CarInputHandler.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarInputHandler.cs) — сбор ввода (клавиатура / мобильный UI джойстик).
  * [CarPointsManager.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarPointsManager.cs) — подсчет очков дрифта, управление комбо-множителем, сброс очков при столкновениях.
  * [CarUIUpdater.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/CarUIUpdater.cs) — обновление игрового UI (спидометр, очки дрифта, текущее комбо).
  * [MobileUIController.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Car/MobileUIController.cs) — отображение и скрытие экранных кнопок управления в зависимости от обнаруженной платформы.

* **`Assets/_Scripts/Architecture/`** — легковесная событийно-управляемая архитектура на основе ScriptableObjects:
  * [FloatVariable.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Architecture/FloatVariable.cs) — разделяемые переменные-контейнеры.
  * [GameEvent.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Architecture/GameEvent.cs) и [GameEventListener.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Architecture/GameEventListener.cs) — система событий для минимизации жестких связей между компонентами.

* **`Assets/_Scripts/` (Корневая папка скриптов)** — общие игровые менеджеры, ИИ трафика и меню:
  * [ShopManager.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/ShopManager.cs) и [ShopButton.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/ShopButton.cs) — логика покупки, разблокировки и выбора автомобилей, интеграция с сохранениями.
  * [MoneyManager.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/MoneyManager.cs) — баланс игрока, начисление монет.
  * [CarAI.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/CarAI.cs), [AICarController.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/AICarController.cs), [AiPolice.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/AiPolice.cs) — искусственный интеллект обычного трафика и преследующей полиции.
  * [WaypointNavigation.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/WaypointNavigation.cs) и [Waypoint.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/Waypoint.cs) — навигация ИИ по заданным путям на трассе.
  * [MainMenu.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/MainMenu.cs), [PauseMenu1.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/PauseMenu1.cs), [LoadScreen.cs](file:///c:/Users/mrart/Документы/Fork/Nightriders/Assets/_Scripts/LoadScreen.cs) — управление экранами игры.

### 📂 Основные папки ресурсов:
* **`Assets/_Scenes/`** — игровые сцены: сцена загрузки/заставки (Splash), главное меню (MainMenu) и игровые трассы.
* **`Assets/_Prefab/`** — префабы автомобилей игрока, полиции, элементов трассы, собираемых монет и UI-панелей.
* **`Assets/YandexGame/`** и **`Assets/PluginYourGames/`** — SDK для связи с платформой Яндекс Игр.

---

## 4. Важные архитектурные принципы

1. **Мягкие связи через События (GameEvents)**: Избегайте прямых ссылок игровых менеджеров на контроллер машины. Используйте ScriptableObject события (`GameEvent`), чтобы сообщать, например, о начале дрифта, столкновении или начислении монет.
2. **Настройки в ScriptableObjects**: Параметры машин хранятся исключительно в `CarConfigSO`. Не хардкодьте физические величины в коде дрифт-контроллера. Это позволяет легко балансировать игру без изменения кода.
3. **Сохранения через SDK**: Любые изменения баланса игрока или разблокированных машин должны дублироваться в `YandexGame.savesData` (или PluginYourGames) и отправляться на сервер Яндекс Игр (`YandexGame.SaveProgress()`), чтобы прогресс игрока не терялся при очистке кэша браузера.
