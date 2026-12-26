
# ИИ-система планирования графика отпусков и расчёта явочной численности

## Автор

**ФИО:** Крец Мария Романовна

**Группа:** ТРИС-1-23

## Тема проекта

Разработка ИИ-системы планирования графика отпусков и расчёта явочной численности для транспортного предприятия (заказ РЖД).

## Заказчик

ОАО «РЖД»

## Стек

- Vue 3 (Vite 6, порт 5173)
- JavaScript
- ASP.NET Core 8 (порт 5000), BCrypt.Net-Next
- Entity Framework Core 8
- Npgsql
- PostgreSQL 16 (порт 5432)

## Основная сущность

Заявка на планирование отпуска.

## Справочник

Участки предприятия.

## Статус темы

На проверке.

## Развёртывание стенда (ЛР12–13)

Требуется: Node.js LTS, .NET SDK 8.0+, PostgreSQL 16, dotnet-ef 8 (`dotnet tool install --global dotnet-ef`).

### 1. База данных

```bash
sudo -u postgres createdb course_vacation_planning
sudo -u postgres psql -d course_vacation_planning -f db/schema.sql
sudo -u postgres psql -d course_vacation_planning -f db/seed.sql
```

Учебная схема хранится в отдельной базе `course_vacation_planning`; повторный запуск `schema.sql` пересоздаёт таблицы проекта.

### 2. Строка подключения (User Secrets)

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=course_vacation_planning;Username=<ваш_пользователь>;Password=<ваш_пароль>"
```

После обновления до справочников `roles`/`statuses` пересоздайте учебную базу (`schema.sql`, затем `seed.sql`; введённые заявки удалятся) либо, если она создавалась миграциями, выполните `dotnet ef database update`.

Секрет не хранится в Git. Если схема уже создана `db/schema.sql`, миграции можно пропустить; для чистой базы: `dotnet ef database update`.

Формат строки подключения с плейсхолдером пароля — в примере [backend/appsettings.Development.json.example](backend/appsettings.Development.json.example). Скопируйте его в `backend/appsettings.Development.json` и подставьте свой пароль вместо `{PUT_YOUR_PASSWORD_HERE}` — реальный `appsettings.Development.json` добавлен в `.gitignore` и в Git не попадает. Приоритетный способ — User Secrets; `appsettings.Development.json` — альтернатива, если User Secrets недоступны.

### 3. Backend — http://localhost:5000

```bash
cd backend
dotnet restore
dotnet run
```

Проверка: `http://localhost:5000/swagger`, `http://localhost:5000/health`, `http://localhost:5000/db-health`.

### 4. Frontend — http://localhost:5173

```bash
cd frontend
npm install
cp .env.example .env   # обязательно перед npm run dev
npm run dev
```

В `.env.example` задано `VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000`; mock включается только значением `true`. После изменения `.env` перезапустите `npm run dev`. В Network запросы идут на порт 5000.

GitHub Codespaces в браузере: оставьте в `.env` пустое значение `VITE_API_BASE_URL=`, тогда запросы `/api` пойдут через proxy Vite.

### Порты

| Узел | Адрес |
|---|---|
| Vue | http://localhost:5173 |
| ASP.NET Core | http://localhost:5000 |
| PostgreSQL | localhost:5432 |

### Учебные учётные записи (только учебный контур)

| Логин | Роль | Пароль |
|---|---|---|
| `hr.ivanova` | Кадровый специалист (создаёт, назначает) | `Passw0rd!` |
| `planner.petrov` | Ответственный за планирование (меняет статус своих) | `Passw0rd!` |
| `manager.sidorova` | Руководитель (просмотр) | `Passw0rd!` |

Пароли в PostgreSQL хранятся как BCrypt-хэш, не этот текст.

### Проверочный сценарий

1. Войти `hr.ivanova` → создать заявку на `/new` → зафиксировать id из Network (POST 201).
2. В таблице выбрать Planner → «Назначить» (PATCH 200).
3. Выйти, войти `planner.petrov` → «Сменить статус» → InProgress (PATCH 200).
4. psql: `SELECT id, number, status_id, assignee_user_id FROM vacation_requests WHERE id = <id>;` — тот же id.
5. Перезапустить backend (`Ctrl+C`, `dotnet run`) — запись на месте.

Полный чек-лист: [docs/acceptance-check.md](docs/acceptance-check.md). Проверка перед защитой: [docs/predefense-check.md](docs/predefense-check.md).

### Известные ограничения

- Список заявок показывается всем ролям без фильтра «только свои» (по ТЗ ЛР1 «по ТЗ»; фильтр — курсовая).
- Рекомендации по явочной численности (ФТ-12) реализуются в курсовой.
- HTTPS и продакшен-хостинг не настраивались: учебный локальный стенд.

## Лабораторные работы

- **Лабораторная работа 1** — анализ требований, выбор темы и разработка технического задания.
- **Лабораторная работа 2** — разработка архитектуры системы, модели данных, ER-диаграммы и контракта API.
- **Лабораторная работа 3** — создание клиентского приложения на Vue 3 с использованием JavaScript. Разработка трёх экранов: списка заявок, создания заявки и входа в систему.
- **Лабораторная работа 4** — декомпозиция интерфейса на компоненты и настройка маршрутизации с помощью Vue Router.
- **Лабораторная работа 5** - создание формы и списка в памяти
- **Лабораторная работа 11** — вход и права: cookie-аутентификация, BCrypt-хэши, 401/403, безопасный вывод Vue.
- **Лабораторная работа 12** — сквозная сборка Vue + ASP.NET Core + PostgreSQL, один id в UI / Network / SQL.
- **Лабораторная работа 13** — предзащита: стенд по README, карточки дефектов, демо на 7 минут, курсовая записка.

## Документация лабораторной работы № 2

- [Архитектура системы](docs/architecture.md)
- [Модель данных и ER-диаграмма](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Отчёт по ЛР2](docs/reports/lab-02.md)

## Лабораторная работа № 3. Клиентское приложение

В рамках лабораторной работы разработан каркас клиентского приложения для системы планирования графика отпусков и расчёта явочной численности.

Клиентская часть создаётся с использованием Vue 3 и JavaScript. Для запуска приложения используется Vite.

### Реализуемые экраны

1. **Список заявок** — отображение заявок в таблице с номером, темой, идентификатором участка предприятия и статусом.
2. **Создание заявки** — форма с полями `title`, `siteId` и `description`.
3. **Вход в систему** — форма с полями логина и пароля.

Переключение между экранами осуществляется с помощью Vue 3 без перезагрузки страницы. Для отображения заявок используется директива `v-for`.

На данном этапе используются тестовые данные. Подключение серверной части ASP.NET Core и базы данных PostgreSQL не требуется.

### Структура клиентского приложения

```text
frontend/
├── package.json
├── package-lock.json
├── index.html
├── vite.config.js
├── public/
└── src/
    ├── main.js
    ├── App.vue
    └── assets/
```

### Запуск приложения

Для запуска необходим установленный Node.js версии LTS.

Выполните команды из корневой папки репозитория:

```bash
cd frontend
npm install
npm run dev
```

Откройте адрес в браузере:

`http://localhost:5173`

Для остановки сервера разработки нажмите `Ctrl + C` в терминале.

## Контроль версий

Для сохранения результатов лабораторной работы используется Git.

Проверка состояния репозитория:

```bash
git status
git check-ignore frontend/node_modules
```

Добавление файлов и создание коммита выполняются из корневой папки репозитория:

```bash
git add README.md .gitignore frontend
git commit -m "ЛР3: каркас Vue и три экрана"
git push
```

Каталог `node_modules` должен быть исключён из Git с помощью файла `.gitignore`.

## Дальнейшее развитие проекта

В следующих лабораторных работах планируется подключение серверного API на ASP.NET Core, интеграция с PostgreSQL, развитие функциональности планирования отпусков и расчёта явочной численности сотрудников транспортного предприятия.

## Лабораторная работа № 4. Компоненты и маршруты Vue

В рамках ЛР4 существующий интерфейс ЛР3 разделён на переиспользуемые компоненты и страницы. Внешний вид и предметная область проекта сохранены.

### Маршруты

| URL | Страница |
|---|---|
| `/` | Список заявок |
| `/new` | Создание заявки |
| `/login` | Вход в систему |

### Структура

```text
frontend/src/
├── main.js
├── App.vue
├── router.js
├── ticketsStore.js
├── assets/main.css
├── components/
│   ├── AppHeader.vue
│   └── TicketTable.vue
└── pages/
    ├── TicketList.vue
    ├── TicketNew.vue
    └── Login.vue
```

`AppHeader.vue` размещён в `App.vue` вне `RouterView`, поэтому боковая навигация остаётся на месте при переходе между страницами. `TicketTable.vue` получает массив заявок через обязательный prop `items`. Общий реактивный массив и функцию создания заявки предоставляет `ticketsStore.js`; отдельное хранилище Pinia не используется. Данные остаются демонстрационными и существуют только пока открыто приложение.

### Запуск и проверка

Из корневой папки репозитория выполните:

```bash
cd frontend
npm install
npm run dev
```

Проверьте страницы `/`, `/new` и `/login`. Также проверьте открытие `/new` прямым переходом по URL, создание заявки и её появление в общем списке.

### Контроль версий

```bash
git add README.md frontend docs
git commit -m "ЛР4: компоненты и маршруты Vue"
git push
```

Отчёт: [docs/reports/lab-04.md](docs/reports/lab-04.md).

## Лабораторная работа № 5. Форма и список в памяти

В ЛР5 форма создания заявки связана с единым реактивным массивом в `frontend/src/ticketsStore.js`. В хранилище определены `items`, `nextId` и `addItem`. Поля формы связаны через `v-model`, для `siteId` используется `v-model.number`, а отправка формы выполняется с `@submit.prevent`.

### Правила проверки

- `title`: от 5 до 80 символов после удаления пробелов по краям;
- `siteId`: целое число больше нуля;
- `description`: от 10 до 500 символов после удаления пробелов по краям.

Новая заявка получает статус `New` и временный номер вида `TMP-3`. После успешной отправки форма очищается, приложение возвращается к списку заявок.

**Ограничение:** сервер и база данных пока не подключены. Новые заявки хранятся только в памяти браузера и исчезают после F5; две исходные демонстрационные заявки загружаются снова.

### Запуск

```bash
cd frontend
npm install
npm run dev
```

### Проверка и коммит ЛР5

Проверьте успешное создание заявки, отказ для темы `abc`, числовой тип `siteId`, отправку через Enter и исчезновение новой заявки после F5. Подробности находятся в [отчёте по ЛР5](docs/reports/lab-05.md).

```bash
git add frontend docs README.md
git commit -m "ЛР5: форма и список в памяти"
git status
git push
```
## Лабораторная работа № 6. Клиент API и mock

В ЛР6 клиентская часть была подготовлена к работе с API. В `frontend/src/api/tickets.js` находятся функции `getTickets()` и `createTicket(body)`, а `frontend/src/api/mockTickets.js` имитирует ответы сервера. Режим mock управляется переменной `VITE_USE_MOCK`; адрес backend задаётся через `VITE_API_BASE_URL`.

Для локального запуска frontend:

```bash
cd frontend
npm install
npm run dev
```

Пример переменных окружения находится в `frontend/.env.example`. Локальный `frontend/.env` не добавляется в Git.

## Лабораторная работа № 7. Каркас ASP.NET Core Web API

В ЛР7 в корень репозитория добавлен отдельный проект `backend` на ASP.NET Core. Клиентская часть `frontend` сохранена без изменений. Backend предназначен для последующего подключения Vue-клиента; в рамках ЛР7 реализованы только служебные маршруты и инфраструктурный каркас.

### Состав backend

- `GET http://localhost:5000/health` — короткая проверка доступности процесса (`liveness`), возвращает HTTP 200 и `ok`;
- `GET http://localhost:5000/info` — возвращает имя приложения, среду выполнения и учебную версию;
- `http://localhost:5000/swagger` — интерактивная документация API в среде Development;
- `Controllers/` — заготовка контроллера ресурса заявок для следующей лабораторной;
- `Services/` — интерфейс и реализация служебного сервиса, зарегистрированные через Dependency Injection;
- `Models/` — модель ответа служебного маршрута;
- `Data/` — место для будущего слоя доступа к данным.

### Запуск backend

Требуется установленный .NET SDK 8.0 или новее. Команды выполняются из корня репозитория:

```bash
cd backend
dotnet restore
dotnet run
```

При запуске профиль HTTP Development поднимает приложение по адресу `http://localhost:5000`. Затем откройте:

- Swagger: `http://localhost:5000/swagger`;
- проверка доступности: `http://localhost:5000/health`;
- информация о приложении: `http://localhost:5000/info`.

Для остановки сервера нажмите `Ctrl + C`.

### Ограничения ЛР7

`/health` проверяет только то, что процесс запущен и отвечает (`liveness`). Успешный ответ `/health` не подтверждает создание, чтение или сохранение заявок и не заменяет проверку API через Swagger.

В текущей лабораторной работе маршруты создания и чтения заявок не реализуются. Полноценная работа с заявками относится к ЛР8. Данные демонстрационного frontend mock находятся в памяти браузера и сбрасываются после перезагрузки страницы. Постоянное хранение на backend и в PostgreSQL пока не реализовано.

Сервис регистрируется в контейнере DI в `Program.cs` и передаётся обработчику через внедрение зависимостей. Контроллеры не создают сервисы вручную через `new`.

### Контроль версий ЛР7

Из корня репозитория:

```bash
git add README.md .gitignore backend docs
git commit -m "ЛР7: каркас ASP.NET Core Web API"
git status
```

Каталоги `bin` и `obj`, локальные сертификаты, пароли и пользовательские настройки IDE не должны попадать в Git.

## Лабораторная работа № 8. REST API заявок на планирование отпусков

В ЛР8 реализован REST API основной сущности проекта — заявки на планирование отпусков. Данные хранятся в памяти backend и очищаются после его перезапуска. PostgreSQL в рамках этой работы не подключается.

### Маршруты

| Метод | Путь | Назначение |
|---|---|---|
| POST | `/api/vacation-requests` | Создать заявку |
| GET | `/api/vacation-requests` | Получить список заявок |
| GET | `/api/vacation-requests/{id}` | Получить одну заявку |
| PATCH | `/api/vacation-requests/{id}/assignee` | Назначить ответственного |
| PATCH | `/api/vacation-requests/{id}/status` | Изменить статус |

Коды ответов: `201` при создании, `200` при успешном чтении и изменении, `400` при некорректных данных, `404` если заявка не найдена, `409` если заявка переводится в `InProgress` без ответственного, `500` при непредвиденной ошибке. Клиенту не передаются stack trace и внутренние сведения сервера.

### Запуск backend

```bash
cd backend
dotnet restore
dotnet run
```

Swagger: `http://localhost:5000/swagger`.

### Проверка через Postman

Импортируйте коллекцию `docs/api-collection/vacation-requests.postman_collection.json`. Переменная `baseUrl` по умолчанию установлена в `http://localhost:5000`. Выполняйте запросы последовательно: первый POST сохраняет `requestId`, который используется следующими запросами.

### Ограничения

Хранилище реализовано в памяти процесса. После перезапуска backend заявки исчезают. Существование участка и пользователя в справочниках и роль ответственного пока не проверяются: соответствующие справочники и авторизация ещё не подключены.

Отчёт: [docs/reports/lab-08.md](docs/reports/lab-08.md).



## Лабораторная работа № 9. PostgreSQL и SQL

В ЛР9 подготовлена отдельная SQL-схема для предметной области проекта. Она включает пять таблиц:

- `roles` — справочник ролей;
- `statuses` — справочник статусов;
- `sites` — справочник участков предприятия;
- `users` — пользователи системы;
- `vacation_requests` — заявки на планирование отпусков.

В `db/schema.sql` находятся таблицы, первичные и внешние ключи, ограничения `CHECK` (длина темы и описания) и индексы. В `db/seed.sql` находятся учебные записи с четырьмя допустимыми статусами. В `db/queries.sql` находятся запросы с фильтрацией, сортировкой, `JOIN` и `GROUP BY`, а также пример проверки ограничения статуса.

### Запуск в GitHub Codespaces

ЛР9 выполняется отдельно от backend. Подключать Entity Framework Core и менять REST API ЛР8 не требуется.

Установите PostgreSQL в Codespaces (если он ещё не установлен):

```bash
sudo apt update
sudo apt install -y postgresql postgresql-contrib
sudo service postgresql start
```

Создайте отдельную учебную базу:

```bash
sudo -u postgres createdb course_vacation_planning
```

Выполните SQL-файлы из корня репозитория:

```bash
sudo -u postgres psql -d course_vacation_planning -f db/schema.sql
sudo -u postgres psql -d course_vacation_planning -f db/seed.sql
sudo -u postgres psql -d course_vacation_planning -f db/queries.sql
```

Проверить таблицы можно командой:

```bash
sudo -u postgres psql -d course_vacation_planning -c "\dt"
```

Проверить сохранность данных:

```bash
sudo service postgresql restart
sudo -u postgres psql -d course_vacation_planning -c "SELECT status_id, COUNT(*) FROM vacation_requests GROUP BY status_id ORDER BY status_id;"
```

Ожидается по одной заявке для каждого статуса: `Cancelled`, `Closed`, `InProgress`, `New`.

### Проверка внешнего ключа

В конце `db/queries.sql` есть закомментированная вставка с `status_id = 99`. PostgreSQL должен отклонить её с нарушением внешнего ключа.

### Пересоздание учебной схемы

`db/schema.sql` сначала удаляет только таблицы `vacation_requests`, `users`, `sites`, `roles` и `statuses`, а затем создаёт их заново. Запускайте этот файл только в отдельной учебной базе `course_vacation_planning`: все данные в этих таблицах будут удалены и созданы заново при повторном выполнении.

### Отчёт

Отчёт по ЛР9: [docs/reports/lab-09.md](docs/reports/lab-09.md).


## Лабораторная работа № 10. Интеграция ASP.NET Core с PostgreSQL через EF Core

В ЛР10 серверная часть интегрирована с PostgreSQL с помощью Entity Framework Core 8. Заявки сохраняются в базе данных и остаются доступными после перезапуска backend.

### Реализация

- `ApplicationDataContext` — контекст базы данных.
- `SiteEntity`, `UserEntity`, `VacationRequestEntity` — сущности EF Core.
- `backend/Migrations/` — миграция `InitialCreate` и снимок модели.
- `Npgsql` — провайдер PostgreSQL.
- Строка подключения хранится в User Secrets.

### REST API

| Метод | Путь | Назначение |
|---|---|---|
| GET | `/api/vacation-requests` | Получить список заявок |
| GET | `/api/vacation-requests/{id}` | Получить заявку по ID |
| POST | `/api/vacation-requests` | Создать заявку |
| PATCH | `/api/vacation-requests/{id}/assignee` | Назначить ответственного |
| PATCH | `/api/vacation-requests/{id}/status` | Изменить статус |

При переводе заявки в `InProgress` без ответственного API возвращает HTTP `409 Conflict`.

### Запуск backend

Из корня репозитория:

```bash
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://127.0.0.1:5080 dotnet run --no-launch-profile --project backend/backend.csproj
```

Swagger: `http://localhost:5080/swagger`.

Проверка подключения к базе данных: `/db-health`.

### Проверка

Проверены получение списка заявок, создание заявки, назначение ответственного и изменение статуса. После перезапуска backend созданная заявка сохранилась в PostgreSQL. Также проверено ограничение, запрещающее перевод заявки в `InProgress` без ответственного.

### Документация

- [Отчёт по ЛР10](docs/reports/lab-10.md)
- [SQL-схема базы данных](db/schema.sql)
- [Начальные данные](db/seed.sql)
- [SQL-запросы](db/queries.sql)

## Лабораторная работа № 11. Вход и права

В ЛР11 реализованы вход и разграничение прав. Выбор схемы аутентификации — **cookie** (зафиксирован здесь, шаг A методички): ASP.NET Core cookie-аутентификация с зашифрованной cookie `vp_session` (HttpOnly, SameSite=Lax, 8 часов) через Data Protection; отдельная таблица сессий не используется.

### Что добавлено

- `POST /api/auth/login` — вход по логину и паролю, проверка BCrypt-хэша; `POST /api/auth/logout`; `GET /api/auth/me` (без входа 401).
- `GET /api/users` — справочник пользователей (только вошедшим).
- Все маршруты заявок защищены: без cookie — **401**, вошедший без нужной роли — **403**, смена статуса — только назначенному исполнителю (ФТ-10).
- Пароли: `BCrypt.Net-Next` (соль, cost 12). В `db/seed.sql` — настоящие BCrypt-хэши учебного пароля; открытых паролей, Base64 и самописных хэшей в таблице нет.
- Frontend: реальный вход на `/login`, состояние входа `frontend/src/authStore.js`, все запросы с `credentials: 'include'`, обработка 401/403 в UI.
- Безопасный вывод: описание заявки выводится интерполяцией `{{ ticket.description }}`, `v-html` не используется — `<script>alert(1)</script>` виден текстом, alert не выполняется.

Матрица ролей: [docs/role-matrix.md](docs/role-matrix.md). Отчёт: [docs/reports/lab-11.md](docs/reports/lab-11.md).

```bash
git add README.md backend db frontend docs
git commit -m "ЛР11: вход, права, BCrypt, безопасный вывод"
```

## Лабораторная работа № 12. Сквозная сборка

В ЛР12 стенд собран целиком: Vue 5173 + ASP.NET Core 5000 + PostgreSQL. Один и тот же id виден на экране, в Network и в SQL-запросе; три критерия ТЗ проходят через UI без ручных правок в базе.

Изменения:

- `frontend/.env` — рабочий режим `VITE_USE_MOCK=false` (mock сохранён как учебный режим ЛР6);
- `frontend/src/api/tickets.js` — путь исправлен на `/api/vacation-requests` (дефект D-01);
- `backend/Program.cs` — CORS для конкретного origin `http://localhost:5173` с `AllowCredentials` (дефект D-03), `*` не используется;
- `frontend/src/components/TicketTable.vue` — назначение ответственного и смена статуса из списка;
- README переписан как поставка: развёртывание по шагам выше.

Признаки CORS-проблемы (не 500): запрос виден в Network, Swagger работает, в консоли браузера — сообщение CORS.

Чек-лист приёмки: [docs/acceptance-check.md](docs/acceptance-check.md). Дефекты сборки: [docs/known-defects.md](docs/known-defects.md). Отчёт: [docs/reports/lab-12.md](docs/reports/lab-12.md).

```bash
git add README.md backend frontend docs
git commit -m "ЛР12: сквозная сборка Vue+API+PostgreSQL"
```

## Лабораторная работа № 13. Предзащита

В ЛР13 новых больших функций нет: стенд разворачивается по README, найденные дефекты устранены по приоритету и зафиксированы карточками D-01…D-05 с повторной проверкой, подготовлены чек-лист предзащиты, курсовая записка и план демо на 7 минут.

Документы:

- [Чек-лист предзащиты](docs/predefense-check.md) — артефакт → доказательство → факт, повтор трёх критериев по одному новому id;
- [Курсовая записка (Markdown)](docs/kursovaya-zapiska.md) — оформление по правилам кафедры выполняется в DOCX на её основе;
- [Дефекты](docs/known-defects.md), [Отчёт по ЛР13](docs/reports/lab-13.md).

Приоритет дефектов (сверху вниз): запуск по README → три критерия → сохранность → коды ответов → 401/403 → документация → косметика.

```bash
git add README.md docs
git commit -m "ЛР13: предзащита, дефекты закрыты, записка"
```
