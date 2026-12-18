# IT Tickets

Приложение для работы с IT-заявками. Репозиторий состоит из React-клиента в `frontend` и ASP.NET Core API в `backend/ItTickets.Api`. API хранит данные в SQLite и применяет миграции при запуске. В интерфейсе можно создавать и просматривать заявки, отслеживать статусы и SLA, а также экспортировать отфильтрованный список в Excel.

## Структура и файлы

### Корень проекта

- `README.md` — описание проекта и назначение файлов.

### `frontend`

- `frontend/package.json` — зависимости и команды запуска/сборки клиента.
- `frontend/pnpm-lock.yaml` — зафиксированные версии npm-пакетов для pnpm.
- `frontend/pnpm-workspace.yaml` — настройки pnpm workspace.
- `frontend/vite.config.js` — конфигурация сборщика Vite.
- `frontend/index.html` — HTML-шаблон, в который подключается React-приложение.
- `frontend/README.md` — стандартная справка шаблона React + Vite, из которого создавался клиент.
- `frontend/public/favicon.svg` — иконка вкладки браузера.
- `frontend/public/icons.svg` — SVG-иконки, доступные клиенту как статический ресурс.

#### `frontend/src`

- `frontend/src/main.jsx` — точка входа клиента: подключает React-приложение и стили.
- `frontend/src/App.jsx` — основной компонент приложения, маршрутизация экранов и общие данные состояния.
- `frontend/src/api.js` — HTTP-запросы клиента к API.
- `frontend/src/lib.js` — общие данные и функции: статусы, пользователи, категории, форматирование дат и расчёт SLA.
- `frontend/src/exportExcel.js` — формирование и скачивание Excel-файла со строками заявок.
- `frontend/src/styles.css` — стили экранов и компонентов.
- `frontend/src/contexts/TicketEditContext.jsx` — React-контекст для операций изменения заявки.
- `frontend/src/components/List.jsx` — список заявок, поиск, фильтры и экспорт текущего списка.
- `frontend/src/components/NewForm.jsx` — форма создания заявки.
- `frontend/src/components/Detail.jsx` — карточка заявки, комментарии, история и действия по статусу/исполнителю.
- `frontend/src/components/Badge.jsx` — визуальные метки статуса и SLA.
- `frontend/src/components/Report.jsx` — сводный экран по количеству заявок и статусам.

### `backend/ItTickets.Api`

- `backend/ItTickets.Api/ItTickets.Api.csproj` — настройки .NET-проекта и ссылки на NuGet-пакеты.
- `backend/ItTickets.Api/Program.cs` — настройка ASP.NET Core, SQLite, Entity Framework Core, миграций и контроллеров.
- `backend/ItTickets.Api/appsettings.json` — основные настройки API, включая строку подключения к базе данных.
- `backend/ItTickets.Api/appsettings.Development.json` — настройки API для среды разработки.
- `backend/ItTickets.Api/ItTickets.Api.http` — примеры HTTP-запросов для ручного обращения к API из поддерживаемого редактора.
- `backend/ItTickets.Api/Properties/launchSettings.json` — профили локального запуска API.
- `backend/ItTickets.Api/Controllers/TicketsController.cs` — HTTP-эндпоинты для работы с заявками и связанными данными.
- `backend/ItTickets.Api/Data/TicketsDbContext.cs` — контекст EF Core и описание таблиц базы данных.
- `backend/ItTickets.Api/Data/__EFMigrationsHistory.csv` — CSV-файл с историей миграций, если он используется в текущем рабочем процессе проекта.

#### `backend/ItTickets.Api/Data/Entities`

- `Category.cs` — сущность категории заявок.
- `SlaRule.cs` — сущность правила SLA.
- `Ticket.cs` — сущность заявки.
- `TicketComment.cs` — сущность комментария к заявке.
- `TicketHistoryEntry.cs` — сущность записи истории изменений заявки.
- `User.cs` — сущность пользователя.
- `UserCategory.cs` — связь пользователя с категорией.

#### `backend/ItTickets.Api/Migrations`

- `20261212025432_InitialCreate.cs` — начальная миграция схемы базы данных.
- `20261212025432_InitialCreate.Designer.cs` — метаданные начальной миграции, создаваемые EF Core.
- `TicketsDbContextModelSnapshot.cs` — снимок текущей модели EF Core, используемый при создании следующих миграций.

## Автоматически создаваемые файлы

Каталоги `frontend/node_modules`, `frontend/dist`, а также `backend/ItTickets.Api/bin` и `backend/ItTickets.Api/obj` создаются пакетным менеджером, Vite или .NET при установке, сборке и запуске. Их содержимое не описано пофайлово, поскольку оно генерируется инструментами и зависит от окружения. Файл SQLite `backend/ItTickets.Api/Data/it-tickets.db` создаётся при первом запуске API, если такой базы ещё нет.

## Запуск

Клиент:

```bash
cd frontend
pnpm install
pnpm dev
```

API запускается из каталога решения командой `dotnet run --project backend/ItTickets.Api`. Для сборки клиента выполните `pnpm build` из `frontend`.
