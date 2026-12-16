# CLAUDE.md

Інструкції для Claude Code в цьому репозиторії. Стиль коду описано в [CODESTYLE.md](CODESTYLE.md), запуск — у [README.md](README.md).

## Проєкт

PrintFlow — навчальний REST API для управління 3D-друком: замовлення, принтери, матеріали та котушки філаменту, виробнича черга. Є також Blazor WebAssembly UI. Реалізація йде за технічним завданням «PrintFlow — 3D Printing Management API» v1.0, якого в репозиторії немає.

Головний критерій прийняття з ТЗ: матеріал ніколи не резервується понад доступний залишок, один принтер не отримує два активні завдання одночасно, а виробничі операції зберігаються в БД узгоджено. Тому код резервування й призначення завжди транзакційний і має тести на одночасні запити.

## Як працювати з користувачем

- План і рішення щодо реалізації пропонує користувач. Не розписуй великі плани й не ухвалюй архітектурних рішень без запиту. Роби поточний крок, а суперечності з ТЗ чи ризики коротко називай.
- Перш ніж додати новий NuGet-пакет, Docker-образ або інструмент, назви його й альтернативи та дочекайся згоди.
- GitHub issues формулює користувач. Створюй або змінюй issues, коміти, пуші й PR лише на його прохання.
- Нова робота — на окремій гілці від `main`.
- Не додавай XML-документацію, описи й коментарі, доки про це не попросять явно. Коментар допустимий лише для неочевидного в коді.
- Відповідай українською. Код, ідентифікатори й коментарі в коді — англійською.

## Команди

```powershell
dotnet build PrintFlow.slnx
dotnet test --solution PrintFlow.slnx                       # потрібен запущений Docker (Testcontainers)
dotnet test --project tests/PrintFlow.UnitTests             # лише unit-тести, без Docker
docker compose up -d --build                                # dev-стек: UI :8080, API :5080, БД :5432
docker compose -f compose.yaml -f compose.prod.yaml up -d --build   # prod-стек
dotnet ef migrations add <Name> --project src/PrintFlow.Infrastructure --startup-project src/PrintFlow.Api --output-dir Persistence/Migrations
```

- Перед `docker compose` має існувати `.env`: `Copy-Item .env.example .env`.
- `dotnet test` використовує Microsoft.Testing.Platform (див. `global.json`), тому рішення передається через `--solution`, а проєкт — через `--project`.
- Перша збірка `PrintFlow.Representation` завантажує Tailwind CLI в `.tools/`. Згенерований `wwwroot/css/app.css` не комітиться.

## Архітектура

Чисті шари, залежності спрямовані лише всередину:

```
Domain  ←  Application  ←  Infrastructure  ←  Api
                                              Representation (окремо, спілкується з Api через HTTP)
```

| Проєкт | Що містить | Чого там не має бути |
|---|---|---|
| `PrintFlow.Domain` | Сутності, enum-и статусів, бізнес-правила, доменні винятки | Посилань на EF Core, ASP.NET Core, Mediator |
| `PrintFlow.Application` | Use cases як Mediator handlers, DTO, інтерфейси (`I…`) для інфраструктури, валідація | EF-специфічного коду, HTTP |
| `PrintFlow.Infrastructure` | `PrintFlowDbContext`, Fluent API конфігурації, міграції, реалізації інтерфейсів Application, транзакції й блокування | Бізнес-правил |
| `PrintFlow.Api` | Minimal API endpoints, DI, автентифікація, OpenAPI, ProblemDetails | Бізнес-логіки: endpoint лише викликає `IMediator.Send` і повертає результат |
| `PrintFlow.Representation` | Blazor WASM сторінки, компоненти, HTTP-клієнти до API | Посилань на інші проєкти рішення |

- Mediator source generator підключено лише в `Api`. Він сканує збірки, перелічені в `options.Assemblies` у `Program.cs`.
- Версії всіх пакетів задаються в `Directory.Packages.props`. У `.csproj` пиши `<PackageReference Include="…" />` без версії.
- Спільні властивості збірки (`TargetFramework`, nullable, analyzers) задано в `Directory.Build.props`. Не дублюй їх у `.csproj`.

## Конвенції проєкту

Загальний стиль коду — у [CODESTYLE.md](CODESTYLE.md). Тут лише те, що стосується саме PrintFlow.

- **Мова UI:** тексти інтерфейсу — українською.
- **Domain:** сутності самі захищають інваріанти: сеттери приватні, стан змінюється методами на кшталт `order.Approve()`. Переходи статусів перевіряються в Domain, порушення кидає доменний виняток.
- **Application:** кожен use case — Mediator handler. Фіча складається з трьох файлів у папці області (`Diagnostics/`, `Orders/`…): `{Action}{Entity}Query : IQuery<TResponse>` або `{Action}{Entity}Command : ICommand<TResponse>`, `…Response`, `{Action}{Entity}Handler`. Handler повертає `ValueTask<T>` і не звертається до `HttpContext`. Доступ до даних — через інтерфейси, які реалізує Infrastructure.
- **Infrastructure:** для кожної сутності окремий `IEntityTypeConfiguration<T>` у `Persistence/Configurations`. Імена таблиць і колонок — snake_case автоматично (`UseSnakeCaseNamingConvention`). Точність `decimal` задається через `HasPrecision`. Обмеження цілісності (FK, CHECK, унікальні й часткові індекси) задаються в БД, а не лише в коді.
- **Api:** endpoints групуються за ресурсом у `Endpoints/{Resource}Endpoints.cs` з extension-методом `Map{Resource}Endpoints`, який викликається в `Program.cs`. Група створюється через `MapGroup("/api/…")` з `WithTags`, кожен endpoint має `WithName` і `WithSummary`. Результати — через `TypedResults`, помилки — `ProblemDetails` з кодами з ТЗ: 400, 401, 403, 404, 409, 413. Інфраструктурні extension-методи (OpenAPI, CORS) — в `Extensions/`. Сутності EF з API не повертаються, лише DTO.
- **Representation:** сторінки в `Pages/`, layout у `Layout/`, HTTP-клієнти до API в `Services/` (`{Area}ApiClient`). Стилі — лише утиліти Tailwind у розмітці; власний CSS у `Styles/app.css` лише коли утиліт не вистачає; inline `style` не використовуємо.
- **Тести:** перевірки — AwesomeAssertions (`result.Should()…`), `CancellationToken` — з `TestContext.Current.CancellationToken`. Інтеграційні тести використовують `PrintFlowApiFactory` з PostgreSQL у Testcontainers, спільний для класів через `[Collection(ApiTestGroup.Name)]`.

## Інфраструктура

- **Docker:** `compose.yaml` — спільна база, `compose.override.yaml` — dev (підвантажується автоматично), `compose.prod.yaml` — prod.
- **CI:** `.github/workflows/ci.yml` — збірка, перевірка стилю й тести, а також запуск prod-стеку з перевіркою `/health`. Кроки CI повторюють розділ «Перевірка змін».
- **nginx** (`docker/nginx/default.conf.template`) віддає статику Blazor і проксює `/api`, `/health`, `/openapi`, `/swagger`, `/scalar` на API. UI та API мають один origin, тому CORS потрібен лише для `dotnet run` UI на :5100.
- **Образи:** API — `aspnet:10.0-noble-chiseled-extra` (без shell, non-root), UI — `nginx-unprivileged`, БД — `postgres:18`.
- **Міграції:** у dev застосовуються під час старту (`Database:MigrateOnStartup`), у prod їх виконує контейнер `migrator` (`--migrate`).
- **Секрети** беруться лише з `.env` або змінних середовища. `appsettings.Development.json` містить тільки dev-пароль локальної БД.

## Перевірка змін

- Порядок перевірки описано в розділі «Як перевіряти» [CODESTYLE.md](CODESTYLE.md): окремий прохід по стилю робиться після збірки й тестів, а не замість них.
- Після змін: `dotnet build PrintFlow.slnx`, `dotnet format style PrintFlow.slnx --verify-no-changes` і `dotnet format analyzers PrintFlow.slnx --verify-no-changes`. Не запускай `dotnet format` без підкоманди чи `dotnet format whitespace`: вони ламають наш стиль пробілів (див. CODESTYLE.md). Попередження збірку не зупиняють, але нові попередження не залишай: виправ або назви їх користувачу.
- Нова поведінка отримує тести. Бізнес-правила покривай unit-тестами, endpoints і все, що залежить від PostgreSQL (транзакції, обмеження, конкурентність), — інтеграційними. EF Core InMemory не використовуй.
- Якщо зачеплено Docker, nginx або UI, підніми `docker compose up -d --build` і перевір http://localhost:8080.