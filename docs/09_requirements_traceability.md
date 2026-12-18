# Соответствие индивидуальному заданию

Номера тестов взяты из [таблицы](08_testing.md). Снимки показывают экран соответствующего сценария. Внутренние свойства алгоритмов проверяются кодом и тестами.

|Требование|Функция|Файл|Класс и метод|Проверка|Снимок|Статус|
|---|---|---|---|---|---|---|
|1. Однопользовательская пошаговая стратегия против компьютера.|Ответ ИИ|AI/Players.cs|MediumAI.Choose|26–28 и ui-test|[9](screenshots/09-ai-turn.png)|Выполнено|
|2. Использование графических классов GDI+.|Кадр GDI+|WinForms/MainForm.cs|MainForm.OnPaint|render-test|[26](screenshots/26-full-gameplay.png)|Выполнено|
|3. Разработка внешнего вида грибов и цветов.|Десять вариантов|WinForms/Art.cs|SpriteRenderer.Flower, Cap|осмотр|[2](screenshots/02-team-selection.png)|Выполнено|
|4. Размещение фигур на игровом поле.|Стартовые зоны|Core/Model.cs|PlacementService.Create|3|[5](screenshots/05-auto-placement.png)|Выполнено|
|5. Возможность выбора команды игроком.|Карточки|WinForms/Screens.cs|MainForm.Screens|ui-test|[2](screenshots/02-team-selection.png)|Выполнено|
|6. Поочередное перемещение фигур.|Один шаг|Core/Engine.cs|GameEngine.Play|5–12|[7](screenshots/07-available-moves.png)|Выполнено|
|7. Захват флага противоположной команды.|Проверка обеих сторон|Core/Engine.cs|FlagCaptureService.Check|18–22, 25|[10](screenshots/10-flag-capture.png)|Выполнено|
|8. Превращение гриба в цветок, если рядом находится больше n цветов.|Смена на цветок|Core/Engine.cs|ConversionService.Apply|17, 23–24|[8](screenshots/08-unit-conversion.png)|Выполнено|
|9. Превращение цветка в гриб, если рядом находится больше n грибов.|Смена на гриб|Core/Engine.cs|ConversionService.Apply|16, demo0|[8](screenshots/08-unit-conversion.png)|Выполнено|
|10. Захват флага, если рядом находится больше m фигур противника.|Строгое сравнение|Core/Engine.cs|FlagCaptureService.Check|18–21, 25|[10](screenshots/10-flag-capture.png)|Выполнено|
|11. Управление начальной расстановкой фигур.|Изменение и запись|WinForms/Field.cs|MainForm.DrawGame|33–34 и ui-test|[4](screenshots/04-manual-placement.png)|Выполнено|
|12. Пауза игрового процесса.|Блокировка|Core/Engine.cs|GameEngine.Pause|9–11|[11](screenshots/11-pause.png)|Выполнено|
|13. Перезапуск игры.|Исходная доска|Core/Engine.cs|GameEngine.Restart|15 и ui-test|[11](screenshots/11-pause.png)|Выполнено|
|14. Игровое поле размером более 100 клеток.|144, 225 или 324|Core/Model.cs|GameRules.Valid|1–3|[3](screenshots/03-game-configuration.png)|Выполнено|
|15. Более 10 юнитов в каждой команде.|11–20 бойцов|Core/Model.cs|PlacementService.Valid|3–4|[6](screenshots/06-game-start.png)|Выполнено|
|16. Более пяти пользовательских настроек.|Правила, звук, вид|WinForms/Screens.cs|MainForm.Settings|31 и ui-test|[12](screenshots/12-settings.png)|Выполнено|
|17. Использование классов System.IO.|Потоки и файлы|Persistence/Storage.cs|Storage.Write|13–14|[13](screenshots/13-save-game.png)|Выполнено|
|18. Многомодульная архитектура.|Пять проектов|FlowersVsMushrooms.sln|MainForm.Attach, GameEngine.Play|сборка|[22](screenshots/22-project-structure.png)|Выполнено|
|19. Сохранение и загрузка данных.|XML и восстановление|Persistence/Storage.cs|Storage.Read, Write|13–14, 32|[14](screenshots/14-load-game.png)|Выполнено|
|Уточнение о фильтре|Именованные профили|WinForms/Screens.cs|MainForm.SaveFilter, Settings|35–36 и ui-test|[24](screenshots/24-display-filters.png)|Выполнено|

