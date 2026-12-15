# CrossApp — Бібліотека

Наскрізний проєкт з крос-платформного програмування. Для захисту виконайте команди з кореня репозиторію.

## Швидкий запуск поточної версії

Потрібні Git і .NET SDK 10. Після клонування команди PowerShell виконуються з кореня `CrossApp`:

```powershell
git clone https://github.com/s-yaremchuk/CrossApp.git
cd CrossApp
dotnet build
dotnet run --project src/Cli -- data/sample.csv
dotnet run --project src/Cli -- --environment
dotnet run --project src/Cli -- --json
```

Без аргументів запускається каталог у пам’яті. CSV імпортується за явно переданим шляхом. `--json` виводить інформацію
про середовище, а для імпорту книг передай шлях до data/sample.json. Під час першої збірки потрібен доступ до
NuGet для відновлення відсутніх targeting packs, зокрема net8.0 для Core.

| Робота | Тег для захисту | Тема |
| --- | --- | --- |
| 1 | `lab01` | Середовище виконання |
| 2 | `lab02-full` | Core, Cli та публікація |
| 3 | `lab03-full` | Імпорт CSV та JSON |
| 4 | `lab04` | Видача та повернення примірників |
| 5 | `lab05` | Сервісний шар і два сховища |
| 6 | `lab06` | Доменні події та делегати |
| 7 | `lab07` | LINQ |
| 8 | `lab08` | Async і тести |
| 9 | `lab09` | Конфігурація |
| 10 | `lab10` | HTTP API |
| 11 | `lab11` | EF Core SQLite |
| 12 | `lab12` | Blazor |
| 13 | `lab13` | Архітектура |
| 14 | `lab14` | Docker |

## Лабораторна 1 — середовище виконання

Для відтворення цього етапу виконайте `git switch --detach lab01`.

### Предметна область: Бібліотека

- **Призначення:** Облік видач примірників видань (книг) читачам та їх своєчасного повернення.
- **Основні сутності:**
  - `Book` — бібліографічне видання (назва, автор, ISBN, рік).
  - `BookCopy` — фізичний примірник видання (інвентарний номер, стан, наявність).
  - `Reader` — читач бібліотеки (читацький квиток, ПІБ, контакти).
  - `Loan` — факт видачі примірника читачу (дата видачі, термін повернення, факт повернення).

---

### Середовище розробки

- **ОС:** Windows 11 Pro x64 (Build 10.0.26200)
- **.NET SDK:** 10.0.401
- **.NET Runtime:** .NET 10.0.12
- **RID машини розробника:** `win-x64`
- **Середовище/Редактор:** Visual Studio Code / Visual Studio 2026

---

Бібліотека підходить для наскрізного проєкту: має пов'язані сутності та зрозумілі
операції видачі й повернення, на яких можна поступово реалізувати DTO, доменні
правила, зберігання, звіти й API.

### Лабораторна 1: створення та запуск

Цей розділ описує стан **тега lab01**. У поточній версії поведінка запуску інша;
актуальні команди наведено на початку README.

Структура після першої роботи: `CrossApp.slnx`, `.gitignore`, `README.md`,
`src/Cli/Cli.csproj` і `src/Cli/Program.cs`. Наявний `.slnx` є форматом solution
і виконує роль `.sln` із прикладів методички.

Послідовність створення проєкту (довідково, повторно в готовому репозиторії не виконувати):

```powershell
dotnet --info
dotnet --list-sdks
git --version
mkdir CrossApp
cd CrossApp
git init
dotnet new gitignore
dotnet new sln -n CrossApp
mkdir src
dotnet new console -n Cli -o src/Cli -f net10.0
dotnet sln add src/Cli/Cli.csproj
dotnet sln list
```

Технічний момент: SDK і runtime мають різні ролі; для збірки net10.0 потрібен SDK 10.
Для кирилиці консоль налаштована на UTF-8, а bin/obj виключено через .gitignore.

Для демонстрації першої роботи спочатку виконайте `git switch --detach lab01`.

#### Збірка проєкту:

```bash
dotnet build
```

#### Запуск у звичайному режимі (табличний вивід):

```bash
dotnet run --project src/Cli
```

#### Запуск із прапорцем `--json` (додаткове завдання):

```bash
dotnet run --project src/Cli -- --json
```

---

### Історичний вивід лабораторної 1

#### Звичайний вивід:

Шляхи нижче збережено з початкового README; на іншому комп’ютері вони відрізнятимуться.

```text
CrossApp — практикум з крос-платформного програмування
Студент: Яремчук Сергій, ФЕІ-33с
----------------------------------------------------
OC (OSDescription) : Microsoft Windows 10.0.26200
OC (Environment)   : Microsoft Windows NT 10.0.26200.0
Архітектура процесу: X64
Версія .NET (CLR)  : 10.0.12
Runtime            : .NET 10.0.12
Каталог застосунку : C:\A_University\1sem3kurs\CrossProg\Lab1\src\Cli\bin\Debug\net10.0\
Поточний каталог   : C:\A_University\1sem3kurs\CrossProg\Lab1
----------------------------------------------------
Предметна область: Бібліотека (видання, примірники, читачі, видачі)
```

#### JSON-вивід (`--json`):

```json
{"project":"CrossApp — практикум з крос-платформного програмування","student":"Яремчук Сергій, ФЕІ-33с","osDescription":"Microsoft Windows 10.0.26200","osVersion":"Microsoft Windows NT 10.0.26200.0","processArchitecture":"X64","clrVersion":"10.0.12","runtime":".NET 10.0.12","baseDirectory":"C:\\A_University\\1sem3kurs\\CrossProg\\Lab1\\src\\Cli\\bin\\Debug\\net10.0\\","currentDirectory":"C:\\A_University\\1sem3kurs\\CrossProg\\Lab1","domain":"Бібліотека (видання, примірники, читачі, видачі)"}
```

---

### Додаткові завдання лабораторної 1

#### 1. Порівняння розмірів Self-Contained публікації

Результати, зафіксовані в лабораторній 1 (тег `lab01`), для двох RID:

- **Windows (win-x64):**
  ```bash
  dotnet publish src/Cli -c Release -r win-x64 --self-contained true
  ```
  Розмір каталогу `publish`: **76.83 MB**
  Запуск бінарника: `.\src\Cli\bin\Release\net10.0\win-x64\publish\Cli.exe`

- **Linux (linux-x64):**
  ```bash
  dotnet publish src/Cli -c Release -r linux-x64 --self-contained true
  ```
  Розмір каталогу `publish`: **78.79 MB**

#### 2. Аргумент командного рядка `--json`

Реалізовано перевірку прапорця `--json` за допомогою `System.Text.Json` з виводом структурованих даних одним рядком із підтримкою кодування кирилиці.

## Лабораторна 2 — Core + Cli, multi-targeting, публікація

Попередні розділи фіксують результати лабораторної 1. Поточний solution - `CrossApp.slnx`.
Core (`net8.0;net10.0`) отримує дані середовища; Cli (`net10.0`) форматує їх.
Залежність: `Cli → Core`. Докладний [звіт, структура, команди й сценарій захисту](reports/lab02.md).

### Хід роботи та структура solution на тегу lab02

1. Створено class library Core, додано до solution та підключено в Cli.
2. Видалено Class1.cs; збирання інформації про середовище перенесено в Core.
3. У Program.cs залишено виклик Core та форматування тексту/JSON.
4. Увімкнено multi-targeting Core, перевірено збірку обох TFM.
5. Виконано дві публікації, виміряно розміри та запущено Cli.exe напряму.

```text
CrossApp/
  CrossApp.slnx
  README.md
  reports/lab02.md
  src/
    Core/
      Core.csproj
      EnvironmentInfo.cs
      EnvironmentReport.cs
    Cli/
      Cli.csproj
      Program.cs
```

Команди додавання бібліотеки (вже виконані під час реалізації):

```powershell
dotnet new classlib -n Core -o src/Core -f net10.0
dotnet sln add src/Core/Core.csproj
dotnet add src/Cli/Cli.csproj reference src/Core/Core.csproj
```

У Cli.csproj є `<ProjectReference Include="..\Core\Core.csproj" />`.
Core не посилається на Cli. Зворотне посилання було тимчасово перевірено:
збірка виявила цикл, після чого посилання видалено.

У Core.csproj встановлено `<TargetFrameworks>net8.0;net10.0</TargetFrameworks>`.
Multi-targeting виконано успішно з SDK 10.0.401: обидва Core.dll збираються без
попереджень у `src/Core/bin/Debug/net8.0` та `src/Core/bin/Debug/net10.0`.
Cli залишається net10.0. `#if NET10_0_OR_GREATER` задає BuildNote для відповідного TFM.

Збирання даних розташоване у Core для повторного використання майбутніми Api/Web;
EnvironmentReport є record із результатами, а EnvironmentInfo відповідає за їх отримання:

```csharp
public static EnvironmentReport Collect() => new(
    RuntimeInformation.OSDescription,
    Environment.OSVersion.ToString(),
    Environment.Version.ToString(),
    RuntimeInformation.FrameworkDescription,
    RuntimeInformation.ProcessArchitecture.ToString(),
    DetectRid(),
    RuntimeInformation.RuntimeIdentifier,
    AppContext.BaseDirectory,
    Environment.CurrentDirectory,
    BuildNote);
```

Каталоги Core: `Core/Dto` - формати даних з лабораторної 3, `Core/Domain` - сутності з лабораторної 4,
`Core/Storage` - сховища з лабораторної 5. Створюються разом із першими типами.

| RID | Режим | Байтів | МіБ | Потрібен runtime |
| --- | --- | ---: | ---: | --- |
| win-x64 | self-contained | 80,588,118 | 76.855 | ні |
| win-x64 | framework-dependent | 203,766 | 0.194 | так, .NET 10 |

Self-contained включає runtime; framework-dependent потребує встановленого .NET 10.
Ці розміри виміряно для стану `lab02`, Windows x64, SDK 10.0.401, runtime 10.0.12.
Для інших версій коду/SDK вони можуть відрізнятися; 1 МіБ = 1 048 576 байтів.

### Збірка, публікація та запуск лабораторної 2

Перед цими командами перейдіть на `lab02`, щоб без аргументів отримати звіт середовища:

```powershell
git switch --detach lab02
dotnet sln list
dotnet build
dotnet build src/Core/Core.csproj
dotnet run --project src/Cli
dotnet publish src/Cli -c Release -f net10.0 -r win-x64 --self-contained true -o src/Cli/bin/publish/lab02/self-contained
dotnet publish src/Cli -c Release -f net10.0 -r win-x64 --self-contained false -o src/Cli/bin/publish/lab02/framework-dependent
.\src\Cli\bin\publish\lab02\self-contained\Cli.exe
.\src\Cli\bin\publish\lab02\framework-dependent\Cli.exe
```

Вимірювання та запуск саме з каталогів publish:

```powershell
(Get-ChildItem src/Cli/bin/publish/lab02/self-contained -Recurse -File | Measure-Object Length -Sum).Sum / 1MB
(Get-ChildItem src/Cli/bin/publish/lab02/framework-dependent -Recurse -File | Measure-Object Length -Sum).Sum / 1MB
Push-Location src/Cli/bin/publish/lab02/self-contained
.\Cli.exe
Pop-Location
Push-Location src/Cli/bin/publish/lab02/framework-dependent
.\Cli.exe
Pop-Location
```

Окремі каталоги запобігають змішуванню двох режимів. Обидва Cli.exe перевірено.
Вивід self-contained на етапі lab02:

```text
CrossApp — інформація про середовище
Студент: Яремчук Сергій, ФЕІ-33с
------------------------------------------------------------
ОС                 : Microsoft Windows 10.0.26200
ОС (Environment)   : Microsoft Windows NT 10.0.26200.0
Версія CLR         : 10.0.12
Runtime            : .NET 10.0.12
Архітектура        : X64
RID (визначено)    : win-x64
RID (від .NET)     : win-x64
Каталог застосунку : C:\A_University\1sem3kurs\CrossProg\CrossApp\src\Cli\bin\publish\lab02\self-contained\
Поточний каталог   : C:\A_University\1sem3kurs\CrossProg\CrossApp\src\Cli\bin\publish\lab02\self-contained
Ціль бібліотеки    : збірка Core під net10.0
------------------------------------------------------------
Предметна область: Бібліотека (видання, примірники, читачі, видачі)
```

Під час запуску framework-dependent змінюються шляхи до його каталогу;
дані про ОС, runtime та RID збігаються. bin/obj/publish не входять до Git.
Після перемикання етапу публікацію слід зібрати повторно.

Сценарій захисту: показати solution і ProjectReference, пояснити розподіл Core/Cli,
запустити консоль, обидва publish та порівняти таблицю розмірів і потребу у runtime.

### Додаткові завдання

~~~powershell
git switch --detach lab02-full
dotnet run --project src/Cli -p:DemoFramework=net8.0
dotnet run --project src/Cli
./scripts/Compare-Publish.ps1
~~~

Для першого запуску потрібен runtime .NET 8. Рядок `BuildNote` показує «збірка Core під net8.0» для першого запуску та «збірка Core під net10.0» для другого. Директива `#if NET10_0_OR_GREATER` вибирає текст під час компіляції.

Скрипт збирає чотири публікації Release для `win-x64` і запускає кожну через `Cli.exe --json`. На тегу `lab02-full` отримано такі результати.

| Режим | Файлів | Байтів | Запуск |
| --- | ---: | ---: | --- |
| Framework-dependent | 7 | 225146 | успішно |
| Self-contained | 194 | 80609498 | успішно |
| Self-contained + PublishSingleFile | 3 | 73581020 | успішно |
| Self-contained + PublishTrimmed | 35 | 20545385 | успішно |

`PublishSingleFile=true` пакує компоненти в один виконуваний файл. Поруч залишаються файли символів PDB. `PublishTrimmed=true` вилучає невикористаний код. Якщо застосунок знаходить член типу через рефлексію, аналізатор може вилучити потрібний член. Метадані для JSON генерує `ReportJsonContext`. Перевірена збірка завершилася без попереджень ILLink. [Звіт із вимірами](reports/lab02-extra.md)

## Лабораторна 3 — records, pattern matching, CSV

Повний [звіт із ходом роботи, поясненнями патернів, виводом та сценарієм захисту](reports/lab03.md).

```text
src/Core/Dto/BookDto.cs            - книга, необов'язковий Author
src/Core/Dto/ReaderDto.cs          - читач, необов'язковий Email
src/Core/Dto/ImportResult.cs       - прийняті записи та помилки
src/Core/Import/BookCsvImporter.cs - імпорт і ParseLine зі switch expression
src/Cli/Program.cs                - аргументи, виклики Core, вивід
```

### Record-типи та nullable

```csharp
public sealed record BookDto(
    string Id, string Isbn, string Title, int Year, string? Author = null);
public sealed record ReaderDto(string Id, string FullName, string? Email = null);
public sealed record ImportResult<T>(IReadOnlyList<T> Items, IReadOnlyList<string> Errors);
```

- BookDto: Id - обов'язковий рядковий ключ (наприклад B-001); Isbn і Title обов'язкові,
  тому non-nullable й додатково перевіряються на порожній вміст. Year - int, від 1450
  до поточного року включно. Author може бути невідомий; у поточному CSV його немає,
  тому значення null є очікуваним, а не помилкою.
- ReaderDto: Id та FullName потрібні для ідентифікації читача; Email може бути відсутнім.
  На тегу `lab03-full` змішаний CSV імпортує читачів із префіксом `R`.
- ImportResult<T>: Items та Errors завжди існують, навіть якщо порожні.
  Імпортер повертає колекції через AsReadOnly, щоб викликач не змінював результат.

Record обрано, бо рядок файлу представляє дані, які зручно порівнювати за значенням,
а не об'єкт із власним життєвим циклом. Наприклад, `book with { Author = "Автор" }`
створює копію, а початковий record залишається без змін.

### Розбір через switch expression

```csharp
    private static ParseOutcome ParseLine(string line)
    {
        string[] parts = line.Split(Separator, StringSplitOptions.TrimEntries);

        return parts switch
        {
            { Length: < 4 } => new ParseFailed($"очікую 4 колонки, отримав {parts.Length}"),
            ["", _, _, _] or [_, "", _, _] or [_, _, "", _]
                => new ParseFailed("ідентифікатор, ISBN або назва порожні"),
            [var id, var isbn, var title, var text]
                when int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int year)
                     && year is >= 1450 && year <= DateTime.Now.Year
                => new ParseOk(new BookDto(id, isbn, title, year)),
            [_, _, _, var text]
                => new ParseFailed($"рік '{text}' має бути цілим числом від 1450 до {DateTime.Now.Year}"),
            _ => new ParseFailed($"занадто багато колонок: {parts.Length}")
        };
    }
```

Використано такі патерни:

- Властивостей і реляційний `{ Length: < 4 }`: недостатня кількість колонок.
- Списків та константний `""`: порожнє обов'язкове поле; `or` об'єднує три варіанти.
- Списків із `var` і охоронною умовою `when`: перевірка TryParse та меж року.
- Реляційний `year is >= 1450`: нижня межа допустимого року.
- Discard `_`: будь-яке значення колонки або остання гілка для зайвих колонок.

Приватні ParseOk і ParseFailed успадковують ParseOutcome. У Load патерн типу
`case ParseOk ok` додає книгу, а `case ParseFailed failed` - причину з номером рядка.
Одна помилка не перериває імпорт. Файлові помилки обробляє Cli й повертає код 1.
У Program.cs немає Split або int.Parse: лише аргументи, виклик Core та вивід.

### Формат даних

CSV: UTF-8, роздільник `;`, колонки `id;isbn;title;year`, необов'язковий заголовок.
Author відсутній у CSV і залишається null. Порожні рядки та коментарі `#` ігноруються.
Рік - ціле число від 1450 до поточного року; використано InvariantCulture.
Назви з `;`, CSV-лапки та багаторядкові поля не підтримуються в цьому простому форматі.
Пошкоджені рядки повертаються як помилки з фізичними номерами рядків.
`data/valid.csv` містить 10 правильних записів, а `data/sample.csv` - ті самі 10
і 3 навмисно пошкоджені рядки: недостатньо колонок, нечисловий рік, порожня назва.

### Хід роботи та перевірка

Створено DTO → ImportResult → Load/ParseLine у Core → CSV із тестовими дефектами →
виклик і вивід у Cli → перевірка трьох обов'язкових сценаріїв.
Namespace файлові (`Core.Dto`, `Core.Import`); парсер відсутній у Program.cs.

```powershell
git switch --detach lab03
dotnet build
dotnet run --project src/Cli
dotnet run --project src/Cli -- data/sample.csv
dotnet run --project src/Cli -- data/valid.csv
dotnet run --project src/Cli -- data/missing.csv
$LASTEXITCODE
dotnet run --project src/Cli -- --environment
```

Очікувано: sample.csv - 10 книг, 3 помилки (рядки 12, 13, 14);
valid.csv - 10 книг, 0 помилок; неіснуючий файл - повідомлення з повним шляхом і код 1.
При успішному читанні, включно з частково пошкодженим CSV, код виходу 0.
Консоль показує перші 5 книг і всі причини пропуску. Перевірено 14 сценаріїв CLI.

Правильний файл, код виходу 0:

```text
Завантажено записів: 10
  B-001  9780141439518 Гордість і упередження         1813
  B-002  9780140449136 Одіссея                        1996
  B-003  9780141187761 1984                           1949
  B-004  9780141439600 Джейн Ейр                      1847
  B-005  9780142437230 Дон Кіхот                      1605
Пропущено рядків: 0
```

Файл із пошкодженнями, код виходу 0 (імпорт виконаний, дефекти перелічені):

```text
Завантажено записів: 10
  B-001  9780141439518 Гордість і упередження         1813
  B-002  9780140449136 Одіссея                        1996
  B-003  9780141187761 1984                           1949
  B-004  9780141439600 Джейн Ейр                      1847
  B-005  9780142437230 Дон Кіхот                      1605
Пропущено рядків: 3
  ! рядок 12: очікую 4 колонки, отримав 3
  ! рядок 13: рік 'невідомо' має бути цілим числом від 1450 до 2026
  ! рядок 14: ідентифікатор, ISBN або назва порожні
```

Неіснуючий файл, stderr і код виходу 1:

```text
Файл не знайдено: C:\A_University\1sem3kurs\CrossProg\CrossApp\data\missing.csv
```

Сценарій захисту: показати records і ParseLine, пояснити патерни, запустити обидва CSV,
дописати один зламаний рядок і показати нову помилку, потім перевірити неіснуючий шлях.
Після демонстрації видалити лише власний доданий рядок перед перемиканням тегів.

### Додаткові завдання

~~~powershell
git switch --detach lab03-full
dotnet run --project src/Cli -- data/sample.json
dotnet run --project src/Cli -- data/mixed.csv
dotnet run --project src/Cli -- data/sample.csv
git switch main
~~~

CLI вибирає імпортер за розширенням файла. JSON містить масив книг. Якщо один елемент має неправильний тип поля, програма вказує його номер і продовжує імпорт. Прапорець `--json` окремо виводить інформацію про середовище.

Для змішаного CSV перший змістовний рядок має бути `type;fields`. Префікс `B` позначає книгу у форматі `B;id;isbn;title;year`. Префікс `R` позначає читача у форматі `R;id;ім’я` або `R;id;ім’я;email`. Невідомий префікс дає помилку з номером рядка.

| Файл | Усього | Прийнято | Пропущено | Помилок |
| --- | ---: | ---: | ---: | ---: |
| sample.json | 3 | 2 | 1 | 33,33% |
| mixed.csv | 4 | 3 | 1 | 25,00% |
| sample.csv | 13 | 10 | 3 | 23,08% |

Після імпорту CLI друкує статистику одним рядком. Частка помилок дорівнює `100 × пропущено / усього`. Для порожнього набору результат дорівнює 0%. [Звіт із прикладами](reports/lab03-extra.md)

## Лабораторна 4 — доменна модель бібліотеки

Мета — захистити правила бібліотеки всередині сутностей. BookCopy представляє фізичний примірник, Loan — його видачу читачу, LoanRegister — набір видач. DTO з третьої роботи зберігають формати даних.

Версія для захисту — [lab04](https://github.com/s-yaremchuk/CrossApp/tree/lab04), коміт 464729f. Номери рядків нижче відповідають цьому тегу.

### Запуск і очікуваний результат

~~~powershell
git switch --detach lab04
dotnet build
dotnet run --no-build --project src/Cli -- --loans
~~~

Сценарій навмисно виконує неправильні операції та перехоплює очікувані винятки. Частина його виводу:

~~~text
Видано C-01: Open, читач R-1.
InvalidOperationException: Примірник C-01 вже видано.
ArgumentOutOfRangeException: Повернення примірника C-01 раніше дати видачі 2026-10-12.
ArgumentException: Для примірника C-02 потрібен ISBN.
Після відмов: Open, примірник видано: True.
InvalidOperationException: Видачу L-01 вже закрито.
Відновлено L-01: Closed, повернено 2026-10-13.
InvalidOperationException: Читач R-1 уже має 5 відкритих видач.
Після повернення читач отримав N-6.
Імпорт примірників: 1, помилок: 2.
рядок 3: очікую 4 колонки, отримав 1
рядок 4: Повторний інвентарний номер C-01.
~~~

Повний вивід містить також параметри винятків і повторну перевірку ранньої дати під час FromDto. Рядок «Після відмов» підтверджує збереження попереднього стану.

### Інваріанти

| Правило | Місце перевірки на lab04 | Виняток |
| --- | --- | --- |
| Номер примірника, ISBN, назва та код видання обов’язкові | BookCopy.cs, Create, рядки 16–21 | ArgumentException / ArgumentNullException |
| Рік видання від 1450 до поточного | BookCopy.cs, рядки 22–23 | ArgumentOutOfRangeException |
| Номер видачі унікальний | LoanRegister.cs, рядки 14–15 | InvalidOperationException |
| Примірник має бути вільним | BookCopy.cs, рядки 40–42; LoanRegister.cs, 16–17 | InvalidOperationException |
| До п’яти відкритих видач на читача | LoanRegister.cs, рядки 18–19 | InvalidOperationException |
| Повернення в день видачі або пізніше | Loan.cs, рядки 33–34 | ArgumentOutOfRangeException |
| Закриття лише відкритої видачі | Loan.cs, рядок 32 | InvalidOperationException |

Файли сутностей розташовані в src/Core/Domain.

### Підтвердження Definition of Done

| № | Критерій | Що конкретно показати |
| --- | --- | --- |
| 1 | Сутності в Domain, DTO збережені | src/Core/Domain та src/Core/Dto. BookCopy, Loan, LoanRegister і окремі BookDto, ReaderDto, LoanDto. |
| 2 | Інкапсуляція стану | BookCopy.cs, рядки 7–10. Поле _book, Id лише з get та IsIssued з private set. Issue змінює стан у рядку 42 після перевірки. |
| 3 | Фабрика, приватний конструктор | BookCopy.cs, рядок 12 і Create у рядках 14–25. |
| 4 | Щонайменше три інваріанти | Запуск --loans. Порожній ISBN, повторна видача, раннє повернення та незмінний стан після відмов. |
| 5 | Відповідні типи винятків | BookCopy.cs, 19; Loan.cs, 32–34. Некоректний аргумент і заборонена станом операція мають різні типи. |
| 6 | ToDto / FromDto | Loan.cs, 41–50. FromDto викликає BookCopy.Create, Open і Close. |
| 7 | Успішний та невдалий сценарії в Cli | src/Cli/LoanDemo.cs, 13–23. Reject у 40–49 друкує тип та Message. |
| 8 | Колекція лише для читання | LoanRegister.cs, 5–6. Приватний List і AsReadOnly. |
| 9 | README та коміт lab04 | Таблиця інваріантів вище; git log -1 --oneline lab04. |

### План показу коду

1. Відкрийте BookCopy.cs на рядках 7–24. Поясніть, що Create перевіряє аргументи до створення, а приватні поля й сетери захищають стан.
2. Запустіть --loans. Зіставте три відмови з перевірками таблиці. Покажіть «Після відмов».
3. Відкрийте Loan.cs на 28–50. Поясніть перехід Open → Closed та повторне застосування перевірок у FromDto.
4. Відкрийте LoanRegister.cs на 5–6 та 18–19. Поясніть захист колекції й ліміт читача.

За потреби підтвердьте недоступність прямого присвоєння:

~~~powershell
$probe = "src/Cli/Probe$([guid]::NewGuid().ToString('N')).cs"
try {
    'class Probe { void Try(Core.Domain.BookCopy c) { c.IsIssued = true; } }' |
        Set-Content -LiteralPath $probe
    dotnet build src/Cli
} finally { Remove-Item -LiteralPath $probe }
dotnet build
~~~

Перша збірка має показати CS0272, повторна після видалення файла має бути успішною.

### Додаткові завдання

- CopyImporter.FromBooks перетворює ImportResult<BookDto> на примірники та зберігає причини й номери помилкових рядків. У data/copies.csv один примірник прийнято, два рядки відхилено.
- LoanRegister перевіряє ліміт п’яти відкритих видач. LoanDemo.cs, 25–31 показує відмову для N-6 та успіх після повернення. Таке правило охоплює набір видач, тому перевіряється на рівні реєстру.
- LoanStatus та switch у Loan.Close задають допустимий перехід Open → Closed і відхиляють повторне закриття.

[Докладний звіт і сценарій захисту](reports/lab04.md).

~~~powershell
git switch main
~~~

## Лабораторна 5 — сервісний шар і два сховища

Мета — виконувати операції каталогу з різними джерелами даних. Схема залежностей — Cli → LendingService → IBookStore → InMemoryBookStore або FileBookStore.

Версія для захисту — [lab05](https://github.com/s-yaremchuk/CrossApp/tree/lab05), коміт 31b9420. Номери рядків нижче відповідають цьому тегу.

### Запуск обох режимів

~~~powershell
git switch --detach lab05
dotnet build
dotnet run --no-build --project src/Cli
dotnet run --no-build --project src/Cli
dotnet run --no-build --project src/Cli -- --file
Get-Content src/Cli/bin/Debug/net10.0/data/catalog.json
dotnet run --no-build --project src/Cli -- --file
~~~

| Режим | До додавання | Після завершення |
| --- | --- | --- |
| Пам’ять, кожен новий процес | 16 | 17 |
| Файл, перший запуск зі свіжим файлом | 0 | 1 |
| Файл, другий запуск | 1 | 2 |

Наявний файл може вже містити більше записів. Кожен запуск додає один новий номер. Сценарій показує знайдений id, видачу True, відмову дубля, повернення False і список каталогу.

FileBookStore зберігає масив BookCopyDto у data/catalog.json поруч зі збіркою. Елемент містить Id, вкладений Book та IsIssued. Для Debug/net10.0 шлях наведено в команді Get-Content вище. Під час першого звернення Load читає файл, після зміни Change записує новий JSON через тимчасовий файл.

### Підтвердження Definition of Done

| № | Критерій | Що конкретно показати на lab05 |
| --- | --- | --- |
| 1 | Інтерфейс сховища в Core | src/Core/Abstractions/IBookStore.cs, 5–11. List, GetById, Add, Update, Remove. |
| 2 | Реалізації в пам’яті та файлі | src/Core/Storage/InMemoryBookStore.cs, 9–13; FileBookStore.cs, 15–24 та 34–55. Повторіть запуски обох режимів. |
| 3 | Сервіс залежить від інтерфейсу | src/Core/Services/LendingService.cs, 7–9. Параметр IBookStore store і поле _store. |
| 4 | Вибір реалізації у Cli | src/Cli/Program.cs, 16–19 та 113–124. StoreFactory у цьому файлі обирає реалізацію за --file. |
| 5 | Додавання, зміна, список, пошук | src/Cli/CatalogDemo.cs, 10–21. AddBook, IssueCopy, Find, ReturnCopy та foreach по All. |
| 6 | Зрозуміле повідомлення помилки | CatalogDemo.cs, 16–17. Повторний AddBook і catch. InMemoryBookStore.cs, 18–19 відхиляє дубль. |
| 7 | DI-контейнер не підключено | Списки пакетів Core та Cli не містять Microsoft.Extensions.DependencyInjection. |
| 8 | README і коміт lab05 | Назви компонентів у цьому розділі; git log -1 --oneline lab05. |

~~~powershell
dotnet list src/Core/Core.csproj package
dotnet list src/Cli/Cli.csproj package
git log -1 --oneline lab05
~~~

### План показу коду

1. В IBookStore.cs покажіть методи на 7–11. Поясніть, що GetById повертає null для відсутнього запису.
2. У LendingService.cs покажіть конструктор 7–9. Поясніть, що залежність передає Cli.
3. У Program.cs покажіть 119–122. Прапорець --file обирає реалізацію, --cache додає декоратор.
4. У CatalogDemo.cs покажіть 10–21 та запустіть обидва режими. Сервіс знаходить примірник, викликає доменну операцію й Update.
5. У FileBookStore.cs покажіть 19–22 та 43–49. JSON містить DTO, відновлення викликає FromDto. Після повторного запуску попередні записи присутні.

### Додаткові завдання

~~~powershell
dotnet run --no-build --project src/Cli -- --cache
dotnet run --no-build --project src/Cli -- --file --cache
~~~

- CachingBookStore приймає IBookStore і реалізує той самий контракт. Покажіть TryGetValue, Hits++ і скидання ключа в Update. Лічильник підтверджує повторні читання з кешу.
- LendingService.Search приймає Func<BookCopy, bool>. У LendingService.cs, 34–35 покажіть Where(predicate), у CatalogDemo.cs, 14 — item => item.IsIssued.
- StoreFactory.Create(args) у Program.cs, 117–123 зосереджує вибір реалізації та декоратора. Сервіс отримує готове сховище через конструктор.

[Докладний звіт і сценарій захисту](reports/lab05.md).

~~~powershell
git switch main
~~~

### Збереження історії видач

На main окремий сценарій зберігає LoanDto та дати повернення між процесами через CatalogService і JsonLoanRepository. Перед командами цього сценарію виконайте git switch main.

~~~powershell
$catalog = Join-Path $env:TEMP ("library-" + [guid]::NewGuid() + ".json")
dotnet run --project src/Cli -- --storage issue $catalog
dotnet run --project src/Cli -- --storage show $catalog
dotnet run --project src/Cli -- --storage return $catalog
dotnet run --project src/Cli -- --storage show $catalog
Remove-Item -LiteralPath $catalog,($catalog + ".lock")
~~~

Перші два запуски показують Open, останній — Closed. Повторне повернення повертає код 1.

## Лабораторна 6 — доменні події та делегати

LendingService.Changed повідомляє про успішні зміни. Cli підписує логер і лічильник. Журнали зберігаються у logs поруч із виконуваним файлом. Повторна видача не збільшує лічильник. Після відписки логера працює лічильник, після обох відписок змінюється лише стан.

~~~powershell
git switch --detach lab06
dotnet build
dotnet run --no-build --project src/Cli -- --events
Get-Content src/Cli/bin/Debug/net10.0/logs/app.log -Tail 3
dotnet run --no-build --project src/Cli -- --events --sink-console
dotnet run --no-build --project src/Cli -- --events --sink-file
git switch main
~~~

Додаткові завдання реалізують INotificationSink із ConsoleSink та FileSink і callback Action<string> в імпортері CSV. Пошук використовує Func<BookCopy, bool>. [Звіт і детальний сценарій захисту](reports/lab06.md).


## Лабораторна 7 — LINQ

ReportService приймає IEnumerable<BookCopy>. Топ сортує за роком і номером, групування рахує примірники та видані книги. Порожній набір повертає нулі.

~~~powershell
git switch --detach lab07
dotnet build
dotnet run --project src/Cli -- report-top
dotnet run --project src/Cli -- report-low
dotnet run --project src/Cli -- report-groups
dotnet run --project src/Cli -- report-sum
dotnet run --project src/Cli -- report-deferred
dotnet run --project src/Cli -- report-bonus
~~~

Where створює відкладений запит. Count виконує його на поточному джерелі. Додавання змінює кількість з 8 до 9. ToArray фіксує дев’ять результатів, очищення джерела не змінює знімок. Додатково є GroupJoin видач, TopBy у двох звітах, query syntax та Stopwatch для 100000 записів. Методний синтаксис зручний для послідовності викликів, query syntax виразніше показує групування.

## Лабораторна 8 — async та тести

~~~powershell
git switch --detach lab08
dotnet test --collect:"XPlat Code Coverage"
dotnet run --project src/Cli -- import-async data/catalog-import.json
dotnet run --project src/Cli -- import-async data/catalog-import.json --cancel
~~~

JsonCatalogImporter використовує асинхронний FileStream і потоковий DeserializeAsyncEnumerable. Токен проходить від Cli до імпортера й перевіряється у циклах. Ctrl+C та пов’язаний токен таймауту скасовують імпорт. DomainException описує бізнес-правила, ArgumentException — неправильні аргументи. Події надсилаються після додавання, повторний імпорт пропускає наявні id. IProgress повідомляє відсотки. Тести покривають стан після відмови, події, звіти, порожній набір, скасування, таймаут та неправильний запис. Покриття поза цими сценаріями, зокрема доступ до файлового сховища та environment-report, потребує інтеграційної перевірки.


## Лабораторна 9 — JSON та конфігурація

~~~powershell
git switch --detach lab09
dotnet run --project src/Cli -- config
dotnet run --project src/Cli -- export
$env:CROSSAPP_DATA_PATH = Join-Path $env:TEMP "crossapp-data"
dotnet run --project src/Cli -- export
Remove-Item Env:CROSSAPP_DATA_PATH
dotnet run --project src/Cli -- import-async src/Cli/bin/Debug/net10.0/data/catalog.json
~~~

| Ключ | Значення / призначення |
| --- | --- |
| Storage:DataPath | data, відносно AppContext.BaseDirectory |
| Storage:FileName | catalog.json |
| Logging:MinimumLevel | Information, у Development Debug |
| Integration:ApiKey | лише user-secrets або CROSSAPP_Integration__ApiKey |
| CROSSAPP_DATA_PATH | окреме перевизначення кореня даних |
| CROSSAPP_ENVIRONMENT | вибір профілю |

Порядок джерел: базовий JSON → профіль JSON → user-secrets → CROSSAPP_ змінні. Проста CROSSAPP_DATA_PATH має пріоритет для шляху. Код друкує лише факт наявності секрету. User-secrets у Windows розміщені в AppData/Roaming/Microsoft/UserSecrets поза Git. Bash-приклад: CROSSAPP_DATA_PATH=/tmp/crossapp dotnet run --project src/Cli -- export. Для перевірки довільного cwd виконайте з src/Cli команду dotnet run -- config: повний шлях такий самий. Запис DTO атомарний через File.Move.

## Лабораторна 10 — Minimal API

~~~powershell
git switch --detach lab10
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/Api --no-launch-profile -- --urls http://localhost:5080
~~~

Scalar — http://localhost:5080/scalar/v1, OpenAPI — /openapi/v1.json. Маршрути /api/books підтримують GET списку (page, pageSize, search, sort), GET /{id}, POST, PUT /{id}, DELETE /{id}. JSON тіла: {"id":"C1","isbn":"isbn","title":"Книга","year":2000,"isIssued":false}. POST повертає 201 з Location, PUT/DELETE 204, відсутній id 404, валідація 400 з errors, конфлікт 409. FluentValidation викликається endpoint-фільтром. Неочікувані помилки дають ProblemDetails без деталей реалізації.

~~~powershell
curl.exe -i http://localhost:5080/api/books
curl.exe -i -H "Content-Type: application/json" -d '{"id":"C1","isbn":"isbn","title":"Книга","year":2000}' http://localhost:5080/api/books
dotnet test
~~~

Сховище Singleton захищене lock, сервіс Scoped. DTO визначає HTTP-контракт, доменна сутність перевіряє стан. Інтеграційний тест WebApplicationFactory виконує створення, читання, редагування, валідацію та видалення.

## Лабораторна 11 — EF Core SQLite

Таблиці Books(Isbn PK, Title, Year) та Copies(Id PK, Isbn FK, IsIssued) пов’язані 1:N. DbContext і EfBookStore мають Scoped lifetime. Core містить контракт IBookStore та не посилається на EF. DTO/сутності відновлюються через фабрики. Копії одного ISBN поділяють бібліографічні поля.

~~~powershell
git switch --detach lab11
dotnet tool restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api --no-launch-profile -- --urls http://localhost:5080
dotnet test
~~~

Рядок ConnectionStrings:AppDb читається з appsettings або ConnectionStrings__AppDb. Відносний шлях API обчислюється від ContentRootPath. DesignFactory для CLI міграцій приймає CROSSAPP_DB_PATH, інакше data/app.db від поточного каталогу. Щоб працювати з тим самим файлом для ef і API, задайте обом абсолютний шлях через відповідні змінні. Міграція InitialCreate збережена в Git. API також застосовує міграції під час старту. EnsureCreated не використовується. Перезапуск не очищає SQLite. База та WAL виключені з Git.

## Лабораторна 12 — Blazor

Обрано InteractiveServer: C# компонента виконується на сервері Web, браузер отримує оновлення через SignalR. Web посилається лише на Contracts, API — окремий HTTP процес.

Термінал 1:
~~~powershell
git switch --detach lab12
dotnet run --project src/Api --no-launch-profile -- --urls http://localhost:5080
~~~
Термінал 2:
~~~powershell
dotnet run --project src/Web --no-launch-profile -- --urls http://localhost:5180
~~~

Відкрийте http://localhost:5180. Форма створює й редагує записи до SQLite. Серверні errors показуються біля списку. Для 404 є окремий текст, недоступне API має видиме повідомлення. Api:BaseUrl у Web/appsettings.json задає адресу API, WebOrigin у конфігурації API задає дозволений origin (типово http://localhost:5180). Для InteractiveServer HttpClient виконується сервером, тому браузерний CORS не блокує цей виклик.

| Сторінка | Виклик API | Успіх |
| --- | --- | --- |
| /, список і пошук | GET /api/books?search=...&sort=... | 200 |
| /, створення | POST /api/books | 201 |
| /, редагування | PUT /api/books/{id} | 204 |
| /, видалення | DELETE /api/books/{id} | 204 |

Додатково реалізовано підтвердження видалення, пошук/сортування на API, спільні Contracts та скасування попереднього запиту й Dispose. Спільний контракт зменшує дублювання, але потребує узгодженого оновлення клієнта й сервера. У браузері перевірено створення UI-01, редагування назви й відображення помилок порожньої форми.


## Лабораторна 13 — архітектура та якість

Залежності спрямовані до контрактів Core. Core не посилається на інші проєкти. Infrastructure → Core. Api → Core, Infrastructure, Contracts. Cli → Core. Web → Contracts і HTTP API. Core.Tests → Core. Api.Tests → Api. EF та міграції вже розміщені в Infrastructure з lab11. Мертвий MemoryApiStore та шаблонні Counter/Weather видалено. Перевірку бізнес-правил збережено в Core.

~~~powershell
git switch --detach lab13
dotnet list src/Core/Core.csproj reference
dotnet list src/Core/Core.csproj package
dotnet format --verify-no-changes
dotnet build
dotnet test
~~~

.editorconfig задає відступи й LF, Directory.Build.props вмикає аналізатори та TreatWarningsAsErrors. Архітектурний тест забороняє зовнішні залежності Core. Усі 400/404 використовують ProblemDetails; для валідації є errors. Приклад 404: {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Примірник не знайдено.","status":404}. JSON має camelCase. Маршрути /api/v1/books мають той самий контракт, /api/books лишається сумісною адресою. Подальші несумісні зміни потребуватимуть v2, v1 зберігатиметься на час переходу клієнтів.

Залишковий технічний борг: IBookStore синхронний для SQLite; кеш читання розрахований на локальні зміни через цей декоратор; додатковий режим історії видач має окреме JSON-сховище.


## Лабораторна 14 — Docker та Compose

~~~powershell
git switch --detach lab14
Copy-Item .env.example .env
docker compose up --build -d
docker compose ps
curl.exe http://localhost:8080/health
docker compose logs -f api
docker compose down
docker compose up -d
~~~

API — http://localhost:8080/api/books, health — http://localhost:8080/health, Web — http://localhost:8081. Scalar доступний лише у Development. Фінальні образи використовують aspnet:10.0 та користувача app. SDK лишається на build-етапі. У Dockerfile.web publish повторно відновлює залежності після копіювання Razor-файлів, щоб додати неявні статичні ресурси Blazor.

SQLite розміщено в named volume library-data, файл у контейнері /app/data/app.db. Docker керує фізичним розташуванням тому на хості. down зберігає том, down -v видаляє його разом із даними. ConnectionStrings__AppDb та ASPNETCORE_URLS передаються через environment. Web звертається до http://api:8080 усередині мережі Compose.

### Перевірка персистентності

~~~powershell
$item = @{id="DEMO-14";isbn="9780141439518";title="Книга";year=1813}
Invoke-RestMethod http://localhost:8080/api/books -Method Post -ContentType application/json -Body ($item | ConvertTo-Json)
docker compose down
docker compose up -d
Invoke-RestMethod http://localhost:8080/api/books/DEMO-14
~~~

Після готовності API остання команда має повернути ту саму книгу. У перевіреному запуску health=200, POST=201, GET=200 та GET після down/up=200. Образ API має розмір 435 MB за docker images, список SDK у ньому порожній.

### Додаткові завдання

- Другий сервіс web запускає Blazor однією командою Compose.
- .env.example задає API_PORT, WEB_PORT, DB_NAME. Файл .env ігнорується Git. Якщо 8080 зайнятий, змініть API_PORT=8082 у .env і виконайте docker compose up -d. Змінюється порт хоста, порт контейнера залишається 8080.
- Багатоплатформна збірка перевірена для linux/amd64 та linux/arm64. Build-етап використовує BUILDPLATFORM, managed-збірки разом із runtime-залежностями пакуються для фінального runtime відповідної платформи.

~~~powershell
docker buildx build --platform linux/amd64,linux/arm64 --output type=oci,dest=crossapp-multi.tar -t crossapp-api:multi .
docker tag crossapp-api:lab14 ghcr.io/s-yaremchuk/crossapp:lab14
docker push ghcr.io/s-yaremchuk/crossapp:lab14
~~~

Публікація GHCR потребує docker login ghcr.io та права write:packages. Локальна збірка й Compose перевірені. Реєстр поки відхиляє push повідомленням denied, тому опублікований образ ще не підтверджено.
