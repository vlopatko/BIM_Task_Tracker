# Engineering Task Tracker

Тестове завдання з архітектури бекенду на ASP.NET Core і PostgreSQL. Інфраструктура зберігає та читає дані через EF Core. HTTP-контролери публікують контракт для фронтенду. Для коректного запиту демонстраційний API повертає `501` з тілом `ProblemDetails`. Валідація JSON працює і може повернути `400` ще до виклику контролера.

## Локальний запуск

Потрібні .NET SDK 10 і запущений Docker з Compose v2. Виконайте команди з кореня репозиторію.

```sh
docker compose up -d --wait db
dotnet restore ACC_BE.sln
dotnet tool restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api --no-launch-profile -- --urls http://127.0.0.1:5080
```

Відкрийте [Swagger UI](http://127.0.0.1:5080/swagger/index.html). JSON-специфікація доступна за адресою [OpenAPI v1](http://127.0.0.1:5080/swagger/v1/swagger.json). Для локального виклику в Swagger токен не потрібен. JWT Bearer описує заплановану автентифікацію.

PostgreSQL слухає на `127.0.0.1:55432`. Локальні параметри в `src/Api/appsettings.json` узгоджені з Compose. Для власної бази задайте змінну середовища `ConnectionStrings__Tracker` перед запуском команд EF і API. Щоб змінити порт контейнера на хості, задайте також `TRACKER_DB_PORT`. Завершіть API через Ctrl+C, а базу зупиніть командою `docker compose stop db`. Дані зберігаються в іменованому томі.

## Архітектурні рішення

| Проєкт | Відповідальність |
| --- | --- |
| Domain | Сутності трекера й допустимі статуси задач. |
| Application | DTO, контракти сервісів та інтерфейси доступу до даних. Залежить від Domain. |
| Infrastructure | Контекст EF Core, обмеження PostgreSQL, міграції, початкові дані та реалізації репозиторіїв. Залежить від Application. |
| Api | HTTP-маршрути, прив’язка та валідація JSON, документація OpenAPI. У `Program.cs` реєструються реалізації Infrastructure через DI. |

Список проєктів, перегляд і створення задач, зміна статусу, коментарі та вкладення охоплюють вісім операцій. Контролери мають заглушки відповідно до обсягу завдання. У Swagger для кожної операції зазначено успішну відповідь майбутнього сервісу та код заглушки. Для створення задачі, наприклад, передбачено `201`, для відсутнього проєкту — `404`, для призначення користувача поза проєктом — `409`.

Складений ключ у `project_members` забезпечує унікальність членства. Задача може залишатися без виконавця. Для призначеної задачі складений зовнішній ключ перевіряє пару «проєкт, виконавець». Дедлайн зберігається як календарна дата. Коментар посилається на автора і задачу, а вкладення містить ім’я файлу, MIME-тип та розмір у байтах. Для читання коментарів у часовому порядку використовується індекс за задачею та часом створення.

## Схема бази даних

```mermaid
erDiagram
    projects ||--o{ project_members : "має учасників"
    users ||--o{ project_members : "бере участь"
    projects ||--o{ tasks : "містить"
    project_members o|--o{ tasks : "виконує"
    users ||--o{ comments : "пише"
    tasks ||--o{ comments : "має коментарі"
    tasks ||--o{ attachments : "має вкладення"

    projects {
        uuid Id PK
        varchar Name
    }
    users {
        uuid Id PK
        varchar Name
    }
    project_members {
        uuid ProjectId PK, FK
        uuid UserId PK, FK
    }
    tasks {
        uuid Id PK
        uuid ProjectId FK
        varchar Title
        varchar Status
        uuid AssigneeId FK "nullable"
        date Deadline "nullable"
    }
    comments {
        uuid Id PK
        uuid TaskId FK
        uuid AuthorId FK
        varchar Body
        timestamptz CreatedAt
    }
    attachments {
        uuid Id PK
        uuid TaskId FK
        varchar FileName
        varchar ContentType
        bigint SizeBytes
    }
```

Пара `tasks(ProjectId, AssigneeId)` посилається на `project_members(ProjectId, UserId)`. Поле `tasks.ProjectId` також має окремий зовнішній ключ до `projects.Id`, тому проєкт обов’язковий і для задачі без виконавця.

## Автоматичні перевірки

Запустіть Docker і виконайте з кореня репозиторію

```sh
dotnet test ACC_BE.sln -c Release
```

Тестовий проєкт `tests/Tracker.Tests` містить три групи перевірок.

- `ArchitectureTests` перевіряє залежності шарів через NetArchTest і виявляє пряме звернення контролерів до сховища.
- `StatusContractTests` запускає API у пам’яті через `WebApplicationFactory` та перевіряє статуси в OpenAPI, валідацію JSON і відповіді контролера.
- `RepositoryTests` запускає тимчасовий PostgreSQL 17 через Testcontainers, застосовує міграції та перевіряє демодані, читання, запис і обмеження БД. Контейнер має власну базу та випадковий порт. Після тестів Testcontainers його видаляє.

Для перевірки архітектури й HTTP-контракту без Docker виконайте

```sh
dotnet test ACC_BE.sln -c Release --filter "Category!=Postgres"
```

## Ручна перевірка

Після локального запуску API відкрийте [Tracker.http](Tracker.http) у редакторі з HTTP-клієнтом. На початку файлу задані адреса API та ID демоданих. Кожний блок `###` містить очікуваний код відповіді. Запустіть окремий запит кнопкою **Send Request**. Для перевірки валідації порівняйте `Done` (код `501`) і `Open, InProgress` (код `400`).

```sh
dotnet build ACC_BE.sln -c Release
docker compose exec db psql -U tracker -d tracker -c "TABLE tasks"
```

Міграція створює демопроєкт **Bridge inspection** (`10000000-0000-0000-0000-000000000001`). Його задача **Review deck drawing** (`30000000-0000-0000-0000-000000000001`) призначена учаснику Alex, має коментар і метадані файлу `deck.pdf`. Повторне застосування міграції зберігає наявні дані.

У Swagger той самий сценарій доступний через `PATCH /api/tasks/{taskId}/status`. Натисніть **Try it out**, підставте ID демозадачі, введіть `{"status":"Done"}` та натисніть **Execute**. Запити до заглушок залишають демодані доступними для наступної перевірки.
