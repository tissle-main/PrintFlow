# PrintFlow
(Educational) 3D Printing Management App

REST API для управління замовленнями, обладнанням, матеріалами та виробничим процесом 3D-друку,
плюс Blazor WebAssembly UI.

## Стек

.NET 10 (LTS) · ASP.NET Core Minimal API · Mediator (source generator) · EF Core + PostgreSQL 18 ·
Serilog · OpenAPI (Swagger UI + Scalar) · Blazor WebAssembly + TailwindCSS ·
xUnit v3 + AwesomeAssertions + Testcontainers · Docker Compose + nginx

## Структура

```
src/
  PrintFlow.Domain/           сутності та бізнес-правила, без залежностей від EF/ASP.NET
  PrintFlow.Application/      use cases (Mediator handlers), інтерфейси
  PrintFlow.Infrastructure/   EF Core, PostgreSQL, міграції
  PrintFlow.Api/              Minimal API, OpenAPI, health checks
  PrintFlow.Representation/   Blazor WebAssembly UI (TailwindCSS)
tests/
  PrintFlow.UnitTests/
  PrintFlow.IntegrationTests/ WebApplicationFactory + PostgreSQL у Testcontainers
docker/nginx/                 конфіг nginx: статика Blazor + проксі /api
```

Спільні налаштування збірки — `Directory.Build.props`, версії пакетів — `Directory.Packages.props`,
версія SDK — `global.json`.

## Запуск у Docker

Потрібен Docker Desktop. Спершу створіть `.env`:

```powershell
Copy-Item .env.example .env
```

### Development

```powershell
docker compose up -d --build
```

| Адреса | Що |
|---|---|
| http://localhost:8080 | UI: статус системи, вхід, реєстрація, керування користувачами (Admin) |
| http://localhost:8080/health | health check API + БД |
| http://localhost:8080/api/system/info | версія, середовище, стан БД |
| http://localhost:5080/swagger | Swagger UI |
| http://localhost:5080/scalar | Scalar |
| localhost:5432 | PostgreSQL (`printflow` / пароль з `.env`) |

Міграції застосовуються під час старту API. Тоді ж створюється перший адміністратор із `SEED_ADMIN_EMAIL` / `SEED_ADMIN_PASSWORD` з `.env`, якщо його ще немає.

### Production

```powershell
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
```

- Назовні опубліковано лише nginx (`WEB_PORT`, за замовчуванням 80); API та БД доступні тільки всередині мережі.
- Swagger/Scalar вимкнені.
- Міграції виконує одноразовий контейнер `migrator` (`dotnet PrintFlow.Api.dll --migrate`) до старту API.
- Міграції й створення першого адміністратора виконує `migrator`.
- У `.env` задайте надійні `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` і `SEED_ADMIN_PASSWORD`.

Зупинка: `docker compose down` (дані БД зберігаються в томі `db-data`; `down -v` видаляє їх).

## Локальна розробка без Docker для API/UI

Ключ підпису JWT і перший адміністратор для `dotnet run` задаються через User Secrets (один раз):

```powershell
dotnet user-secrets set "Jwt:SigningKey" "printflow-dev-signing-key-change-me-0123456789" --project src/PrintFlow.Api
dotnet user-secrets set "Seed:AdminEmail" "admin@printflow.local" --project src/PrintFlow.Api
dotnet user-secrets set "Seed:AdminPassword" "Admin_dev_123" --project src/PrintFlow.Api
```

```powershell
docker compose up -d db
dotnet run --project src/PrintFlow.Api            # http://localhost:5080/scalar
dotnet run --project src/PrintFlow.Representation # http://localhost:5100
```

TailwindCSS збирається автоматично під час `dotnet build` (standalone CLI завантажується в `.tools/` при першій збірці, Node.js не потрібен).

## Автентифікація й ролі

- `POST /api/auth/register` створює користувача з роллю `User`; `POST /api/auth/login` повертає JWT access token (60 хв, без refresh token).
- Ролі: `User`, `Operator`, `Admin`. Користувачі, паролі й ролі зберігаються через ASP.NET Core Identity (таблиці `users`, `roles`, `user_roles`); у кожного користувача рівно одна роль.
- Адміністратор змінює ролі через `PATCH /api/admin/users/{id}/role`. Нова роль діє після повторного входу.
- У Swagger UI / Scalar токен вводиться через **Authorize**.

## Тести

```powershell
dotnet test --solution PrintFlow.slnx
```

Інтеграційні тести запускають PostgreSQL у контейнері, тому потрібен запущений Docker.

## CI

GitHub Actions ([.github/workflows/ci.yml](.github/workflows/ci.yml)) запускається на кожен pull request і push у `main`:

- **Build and test** — збірка в Release, перевірка стилю (`dotnet format style` і `analyzers`), unit- та інтеграційні тести.
- **Production stack** — збирає образи, піднімає prod-стек (`compose.prod.yaml`) і перевіряє `/health` через nginx.

## Міграції

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> --project src/PrintFlow.Infrastructure --startup-project src/PrintFlow.Api --output-dir Persistence/Migrations
```