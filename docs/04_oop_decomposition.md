# Объектная декомпозиция

GameEngine инкапсулирует очередь выполнения через Play, Pause и Revision. Данные XML открыты для сериализации. GameObject задаёт абстрактное свойство Side. FlowerUnit и MushroomUnit реализуют его через наследование от Unit. Board хранит списки объектов, а GameState объединяет правила, старт и текущее поле. MainForm ассоциирована с движком через Attach. Делегат Action<List<int>> переносит идентификаторы из события Moved в OnMove. Полиморфный вызов IComputerPlayer.Choose выбирает одну из трёх стратегий. HardAI переопределяет Evaluate класса MediumAI.

Ниже приведены объявленные члены по метаданным Release. Унаследованные методы см. у базового класса. Прототипы указаны в обозначениях CLR. Порядок параметров соответствует сигнатуре. Конструкторы и сгенерированные компилятором методы доступа опущены. Связи показаны на [диаграмме классов](diagrams/02-classes.svg).

### ConversionService

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`List[Int32] Apply(GameState)`|public|Применяет одну фазу превращений|s — позиция|

### FlagCaptureService

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Void Check(GameState)`|public|Ищет захваченные флаги|s — позиция|

### GameEngine

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Other(Team)`|public|Возвращает соперника|team — команда|
|`String Name(Team)`|public|Имя команды|team — команда|
|`Void Pause(Boolean)`|public|Меняет паузу и ревизию|value — значение|
|`Void Restart()`|public|Восстанавливает старт|—|
|`Void CheckPass()`|public|Передаёт очередь или фиксирует ничью|—|
|`Boolean Play(Move, Int32)`|public|Проверяет и проводит ход|move — переход, revision — ожидаемая версия|
|`GameState State`|public|Позиция движка|—|
|`Int32 Revision`|public|Номер версии для отбрасывания устаревших ходов|—|
|`Boolean Paused`|public|Признак паузы|—|
|`Action[List[Int32]] Moved`|public event|Событие со списком превращённых фигур|—|

### Team

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Flowers`|public|Цветы|—|
|`Team Mushrooms`|public|Грибы|—|

### Result

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Result Playing`|public|Партия активна|—|
|`Result Flowers`|public|Цветы|—|
|`Result Mushrooms`|public|Грибы|—|
|`Result Draw`|public|Ничья|—|

### Position

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Int32 Distance(Position)`|public|Манхэттенское расстояние|p — координаты|
|`Boolean Near(Position)`|public|Проверка восьми соседей|p — координаты|
|`String ToString()`|public|Адрес клетки|—|
|`Int32 X`|public|Горизонтальная координата|—|
|`Int32 Y`|public|Вертикальная координата|—|

### GameObject

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Side`|public|Сторона объекта|—|
|`Position At`|public|Положение|—|

### Flag

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Side`|public|Сторона объекта|—|
|`Team Owner`|public|Владелец флага|—|

### Unit

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Unit Create(Team, Int32, Position)`|public|Создаёт экземпляр по параметрам|team — команда, id — номер фигуры, at — клетка|
|`Unit Copy()`|public|Копирует объект|—|
|`Int32 Id`|public|Идентификатор фигуры|—|
|`Int32 Style`|public|Номер спрайта|—|

### FlowerUnit

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Side`|public|Сторона объекта|—|

### MushroomUnit

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Team Side`|public|Сторона объекта|—|

### Move

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Int32 Id`|public|Идентификатор фигуры|—|
|`Position From`|public|Источник хода|—|
|`Position To`|public|Назначение хода|—|

### GameRules

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Boolean Valid()`|public|Проверяет ограничения|—|
|`GameRules Copy()`|public|Копирует объект|—|
|`Int32 Size`|public|Сторона поля|—|
|`Int32 Count`|public|Начальный состав команды|—|
|`Int32 N`|public|Порог превращения|—|
|`Int32 M`|public|Порог захвата|—|
|`Int32 Level`|public|Сложность|—|
|`Int32 Mode`|public|Расстановка|—|
|`Team Human`|public|Команда игрока|—|

### Board

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Boolean Inside(Position)`|public|Проверяет границы|p — координаты|
|`Boolean Free(Position)`|public|Проверяет доступность клетки|p — координаты|
|`Int32 Enemies(GameObject)`|public|Считает соседних врагов|obj — объект окружения|
|`Board Copy()`|public|Копирует объект|—|
|`IEnumerable[Move] Moves(Team)`|public|Перечисляет законные ходы|team — команда|
|`List[Unit] Units`|public|Состав поля|—|
|`Flag[] Flags`|public|Два флага|—|
|`Int32 Size`|public|Сторона поля|—|

### PlacementService

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Boolean Zone(Position, Int32, Team)`|public|Проверяет стартовую полосу|p — координаты, size — размер, team — команда|
|`Board Create(GameRules)`|public|Создаёт экземпляр по параметрам|r — правила|
|`Boolean Valid(Board, GameRules, Boolean)`|public|Проверяет ограничения|b — доска, r — правила, start — проверять зоны|
|`Random Dice`|private|Генератор случайной расстановки|—|

### GameState

Сборка FlowersVsMushrooms.Core, пространство имён FlowersVsMushrooms.Core.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`GameState Start(Board, GameRules)`|public|Создаёт партию|b — доска, r — правила|
|`GameState Branch()`|public|Копирует позицию для поиска|—|
|`Boolean Valid()`|public|Проверяет ограничения|—|
|`Int32 Version`|public|Версия файла|—|
|`GameRules Rules`|public|Параметры партии|—|
|`Board Initial`|public|Стартовая доска|—|
|`Board Field`|public|Текущее поле|—|
|`Team Turn`|public|Очередь|—|
|`Result Outcome`|public|Итог|—|
|`Int32 Turns`|public|Число ходов|—|
|`Int32 Converted`|public|Счётчик превращений|—|
|`Int32 Captured`|public|Число захватов|—|
|`Double Seconds`|public|Время игры|—|
|`Move Last`|public|Последний ход|—|
|`String Reason`|public|Причина исхода|—|
|`List[String] Log`|public|Журнал|—|

### IComputerPlayer

Сборка FlowersVsMushrooms.AI, пространство имён FlowersVsMushrooms.AI.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Move Choose(GameState, Threading.CancellationToken)`|public|Находит ход|s — позиция, cancel — токен отмены|

### EasyAI

Сборка FlowersVsMushrooms.AI, пространство имён FlowersVsMushrooms.AI.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Move Choose(GameState, Threading.CancellationToken)`|public|Находит ход|s — позиция, cancel — токен отмены|

### MediumAI

Сборка FlowersVsMushrooms.AI, пространство имён FlowersVsMushrooms.AI.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`GameState After(GameState, Move)`|protected|Моделирует ход|s — позиция, move — переход|
|`Int32 Score(GameState, Team)`|protected|Считает ценность позиции|s — позиция, us — сторона ИИ|
|`Int32 Evaluate(GameState, Team, Threading.CancellationToken)`|protected|Оценивает вариант с учётом сложности|next — прогноз, us — сторона ИИ, cancel — токен отмены|
|`Move Choose(GameState, Threading.CancellationToken)`|public|Находит ход|s — позиция, cancel — токен отмены|

### HardAI

Сборка FlowersVsMushrooms.AI, пространство имён FlowersVsMushrooms.AI.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Int32 Evaluate(GameState, Team, Threading.CancellationToken)`|protected|Оценивает вариант с учётом сложности|next — прогноз, us — сторона ИИ, cancel — токен отмены|

### DisplayFilter

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`String Name`|public|Имя профиля|—|
|`Boolean Coordinates`|public|Показ адресов|—|
|`Boolean Moves`|public|Отображение ходов|—|
|`Boolean Last`|public|Показывать последний ход|—|
|`Boolean Danger`|public|Подсветка угроз|—|
|`Boolean Area`|public|Подсветка вокруг флага|—|
|`Boolean Effects`|public|Частицы|—|

### GameSettings

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Boolean Valid()`|public|Проверяет ограничения|—|
|`GameRules Rules`|public|Параметры партии|—|
|`DisplayFilter View`|public|Активный фильтр|—|
|`Boolean Full`|public|Полноэкранный режим|—|
|`Boolean Music`|public|Музыка включена|—|
|`Boolean Sound`|public|Звуковые эффекты|—|
|`Boolean Animation`|public|Анимации|—|
|`Boolean Introduced`|public|Обучение предложено|—|
|`Int32 MusicVolume`|public|Уровень музыки|—|
|`Int32 SoundVolume`|public|Уровень эффектов|—|

### Record

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Boolean Won()`|public|Проверяет победу человека|—|
|`DateTime Date`|public|Время завершения|—|
|`Team Human`|public|Команда игрока|—|
|`Result Outcome`|public|Итог|—|
|`Int32 Converted`|public|Счётчик превращений|—|
|`Int32 Captured`|public|Число захватов|—|
|`Int32 Turns`|public|Число ходов|—|
|`Double Seconds`|public|Время игры|—|

### History

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Void Add(GameState)`|public|Добавляет завершённую партию|s — позиция|
|`String Csv()`|public|Формирует текст отчёта|—|
|`List[Record] Games`|public|История|—|

### Profiles

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`List[DisplayFilter] Items`|public|Набор профилей|—|

### Storage

Сборка FlowersVsMushrooms.Persistence, пространство имён FlowersVsMushrooms.Persistence.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`String PathOf(String)`|public|Строит путь XML|key — имя ресурса|
|`T Read[T](String)`|public|Читает и проверяет XML|key — имя ресурса|
|`Void Write[T](String, T)`|public|Пишет XML через временный файл|key — имя ресурса, value — значение|
|`Void Export(History)`|public|Выгружает CSV|history — партии|
|`String Root`|public|Каталог данных|—|

### SpriteRenderer

Сборка FlowersVsMushrooms, пространство имён FlowersVsMushrooms.WinForms.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Void Oval(Drawing.Graphics, Int32, Int32, Int32, Int32, Drawing.Color, Drawing.Color)`|private|Рисует градиентный овал|g — контекст, x — абсцисса, y — ордината, w — ширина, h — высота, a — начальный цвет, b — конечный цвет|
|`Void Flower(Drawing.Graphics, Int32)`|private|Рисует цветок|g — контекст, style — вариант|
|`Void Cap(Drawing.Graphics, Int32)`|private|Рисует гриб|g — контекст, style — вариант|
|`Void Banner(Drawing.Graphics, Boolean)`|private|Создаёт знамя|g — контекст, flower — флаг цветов|
|`Void Dispose()`|public|Освобождает ресурсы|—|
|`Drawing.Bitmap[] Images`|public|Атлас фигур|—|
|`Drawing.Image Forest`|public|Лесной фон|—|

### BoardRenderer

Сборка FlowersVsMushrooms, пространство имён FlowersVsMushrooms.WinForms.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Position Cell(Int32, Int32)`|public|Преобразует пиксели в адрес|x — абсцисса, y — ордината|
|`Drawing.Bitmap Terrain(Int32)`|public|Строит кэш травы|n — сторона сетки|
|`Void Dispose()`|public|Освобождает ресурсы|—|
|`Drawing.Bitmap ground`|private|Кэш травы|—|
|`Int32 size`|private|Число клеток в строке|—|
|`Int32 X`|public|Горизонтальная координата|—|
|`Int32 Y`|public|Вертикальная координата|—|
|`Int32 Width`|public|Ширина поля|—|

### AudioManager

Сборка FlowersVsMushrooms, пространство имён FlowersVsMushrooms.WinForms.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Int32 mciSendString(String, IntPtr, Int32, IntPtr)`|private|Вызывает WinMM|command — строка MCI, output — буфер, count — длина буфера, handle — окно|
|`Void Send(String)`|private|Посылает команду MCI|command — строка MCI|
|`Void Start(String, String, Int32, Boolean)`|private|Открывает канал и запускает файл|alias — канал, key — имя ресурса, volume — громкость, loop — повтор|
|`Void Music(Boolean, GameSettings)`|public|Меняет композицию|game — игровая тема, options — настройки|
|`Void Play(String, GameSettings)`|public|Включает эффект|key — имя ресурса, options — настройки|
|`Void Dispose()`|public|Освобождает ресурсы|—|

### MainForm

Сборка FlowersVsMushrooms, пространство имён FlowersVsMushrooms.WinForms.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Void Shot(String)`|private|Сохраняет кадр окна|name — название|
|`Void CaptureAll()`|private|Воспроизводит сценарии захвата|—|
|`String Time(Double)`|private|Форматирует длительность|seconds — длительность|
|`Void Mark(Position, Drawing.Color, Int32)`|private|Подсвечивает клетку|p — координаты, color — цвет, width — ширина|
|`Void DrawGame()`|private|Формирует поле и панели|—|
|`Boolean SetProcessDPIAware()`|private|Включает учёт системного DPI|—|
|`Void Main(String[])`|private|Точка входа|args — аргументы запуска|
|`Void WindowMode()`|private|Переключает режим окна|—|
|`Void Notice(String)`|private|Показывает сообщение|text — надпись|
|`Void Guard(Action)`|private|Обрабатывает ошибку записи|action — обработчик|
|`Void SaveOptions()`|private|Сохраняет параметры|—|
|`Void Navigate(String)`|private|Переключает экран и отменяет расчёт|target — экран|
|`Void Open(String)`|private|Запоминает предыдущий экран|target — экран|
|`Void Escape()`|private|Обрабатывает возврат|—|
|`Void Attach(GameState)`|private|Подключает движок и событие|state — состояние|
|`Void LoadGame(Storage, String)`|private|Восстанавливает позицию|source — источник, key — имя ресурса|
|`Void OnMove(List[Int32])`|private|Обновляет звук, эффекты и автосохранение|ids — изменённые фигуры|
|`Void Think()`|private|Запускает фоновый поиск|—|
|`Void TickGame()`|private|Обновляет время и инициирует ход|—|
|`Boolean Won()`|private|Проверяет победу человека|—|
|`Void ClickCell(Position)`|private|Обрабатывает выбор клетки|p — координаты|
|`Drawing.Point Virtual(Drawing.Point)`|private|Переводит координаты мыши|p — координаты|
|`Void OnPaint(Windows.Forms.PaintEventArgs)`|protected|Формирует кадр|e — данные перерисовки|
|`Void Label(String, Int32, Int32, Int32, Int32, Int32, Boolean)`|private|Выводит надпись|text — надпись, x — абсцисса, y — ордината, w — ширина, h — высота, size — размер, gold — акцент|
|`Void Panel(Int32, Int32, Int32, Int32, Int32)`|private|Рисует рамку|x — абсцисса, y — ордината, w — ширина, h — высота, tone — палитра|
|`Void Btn(String, Int32, Int32, Int32, Action, Boolean, Int32, Int32)`|private|Регистрирует действие кнопки|text — надпись, x — абсцисса, y — ордината, w — ширина, action — обработчик, active — выделение, h — высота, size — размер|
|`Void Sprite(Int32, Single, Single, Single)`|private|Выводит спрайт|i — индекс, x — абсцисса, y — ордината, d — сторона|
|`Void Layer(Drawing.Bitmap ByRef, Drawing.Image, Int32, Int32, Int32, Int32)`|private|Кэширует растровый слой|cache — растровый слой, source — источник, x — абсцисса, y — ордината, w — ширина, h — высота|
|`Void Meadow(Int32)`|private|Выводит траву|size — размер|
|`Void Box(String, Int32)`|private|Показывает заголовок|title — заголовок, width — ширина|
|`Void Return()`|private|Добавляет кнопку возврата|—|
|`Void Row(String, String, Int32, Int32, Int32, Action)`|private|Рисует параметр|title — заголовок, value — значение, x — абсцисса, y — ордината, w — ширина, action — обработчик|
|`Void Toggle(String, Boolean, Int32, Int32, Action)`|private|Создаёт переключатель|title — заголовок, value — значение, x — абсцисса, y — ордината, action — обработчик|
|`Void RulesRows(GameRules, Int32, Int32, Int32)`|private|Выводит параметры партии|r — правила, x — абсцисса, y — ордината, w — ширина|
|`Void SaveFilter()`|private|Записывает именованный профиль|—|
|`Void Settings()`|private|Рисует настройки|—|
|`Void NewGame()`|private|Копирует правила по умолчанию|—|
|`Void Screens()`|private|Выводит текущий экран|—|
|`Void StartTutorial()`|private|Начинает обучение|—|
|`Void Slots()`|private|Формирует список файлов|—|
|`Void Statistics()`|private|Показывает результаты|—|
|`Void Press(Int32, Int32)`|private|Имитирует щелчок|x — абсцисса, y — ордината|
|`Void VerifyFlow()`|private|Проверяет маршрут по форме|—|
|`GameState S`|public|Доступ к состоянию движка|—|
|`SpriteRenderer art`|private|Спрайты|—|
|`BoardRenderer board`|private|Отрисовщик поля|—|
|`AudioManager audio`|private|Звук|—|
|`Storage store`|private|Файлы игрока|—|
|`Storage examples`|private|Примеры|—|
|`GameSettings opt`|private|Настройки|—|
|`History history`|private|Статистика|—|
|`Profiles profiles`|private|Профили|—|
|`GameRules rules`|private|Проект правил|—|
|`GameEngine engine`|private|Движок|—|
|`Unit selected`|private|Выбранная фигура|—|
|`List[Int32] changed`|private|Идентификаторы превращений|—|
|`String page`|private|Экран|—|
|`String back`|private|Экран возврата|—|
|`String message`|private|Уведомление|—|
|`String input`|private|Буфер ввода|—|
|`Boolean tutorial`|private|Обучение|—|
|`Boolean busy`|private|Идёт расчёт|—|
|`Int32 profile`|private|Номер профиля|—|
|`Double now`|private|Время кадра|—|
|`Double last`|private|Предыдущий кадр|—|
|`Double entered`|private|Время перехода|—|
|`Double noticeUntil`|private|Окончание уведомления|—|
|`Double moved`|private|Начало анимации|—|
|`Diagnostics.Stopwatch clock`|private|Секундомер|—|
|`Threading.CancellationTokenSource pending`|private|Источник отмены|—|
|`Windows.Forms.Timer timer`|private|Таймер формы|—|
|`Drawing.Graphics g`|private|Контекст рисования|—|
|`Drawing.Point mouse`|private|Указатель|—|
|`Single scale`|private|Масштаб|—|
|`Single dx`|private|Сдвиг X|—|
|`Single dy`|private|Сдвиг Y|—|
|`List[Tuple[Drawing.Rectangle,Action]] buttons`|private|Зоны нажатия|—|
|`Dictionary[Int32,Drawing.Font] fonts`|private|Кэш шрифтов|—|
|`Dictionary[Drawing.Rectangle,Double] hover`|private|Время наведения|—|
|`Drawing.Bitmap scenery`|private|Фон окна|—|
|`Drawing.Bitmap grass`|private|Масштабированный газон|—|
|`Int32 cachedSize`|private|Размер кэша поля|—|
|`Dictionary[String,String] slots`|private|Заголовки файлов|—|
|`Drawing.Color Gold`|private|Цвет акцента|—|
|`Drawing.Color Cream`|private|Цвет надписи|—|
|`String[] levels`|private|Имена уровней|—|
|`String[] modes`|private|Названия расстановок|—|

### Checks

Сборка FlowersVsMushrooms.Tests, пространство имён FlowersVsMushrooms.Tests.

|Член или прототип|Доступ|Назначение|Параметры|
|---|---|---|---|
|`Void Test(String, String, Object, Object)`|private|Сверяет значения|title — заголовок, data — вход, expected — эталон, actual — наблюдение|
|`GameState Fresh()`|private|Строит стартовую доску|—|
|`GameState Demo(Int32)`|private|Создаёт контрольную позицию|k — номер примера|
|`Move First(GameState)`|private|Находит контрольный ход|s — позиция|
|`Void Main()`|private|Точка входа|—|
|`Int32 count`|private|Счётчик проверок|—|
|`List[String] report`|private|Строки отчёта|—|

