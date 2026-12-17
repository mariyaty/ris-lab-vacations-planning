# Отчёт по лабораторной работе № 11
## Вход и права

| Поле | Значение |
|---|---|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент | Крец Мария Романовна |
| Группа | ТРИС-1-23 |
| Дата | 17.12.2026 |
| № ЛР | 11 |
| Тема работы | Вход и права: cookie-аутентификация, хэширование паролей, 401/403, безопасный вывод Vue |
| Тема проекта | ИИ-система планирования графика отпусков и расчёта явочной численности (ОАО «РЖД») |

## 1. Цель

К концу работы система различает гостей и вошедших пользователей: любой запрос изменения без входа получает 401, вошедший без нужной роли — 403, назначенный исполнитель меняет статус только своей заявки, пароли в PostgreSQL хранятся как BCrypt-хэш, а HTML в описании заявки показывается на экране текстом, не выполняясь.

## 2. Что сделали

1. `backend/Auth/Roles.cs` — константы ролей `HRSpecialist`, `Planner`, `Manager` (совпадают с CHECK в `db/schema.sql`).
2. `backend/Auth/AuthSetup.cs` — выбрана и подключена cookie-аутентификация ASP.NET Core (`vp_session`, HttpOnly, SameSite=Lax, 8 часов). Выбор зафиксирован в README. События `OnRedirectToLogin`/`OnRedirectToAccessDenied` переписаны, чтобы API-клиенты получали 401/403, а не редирект 302.
3. `backend/Auth/ClaimsPrincipalExtensions.cs` — набор утверждений cookie: uid, role, login, full_name; пароль и хэш в cookie не попадают.
4. `backend/Auth/IAuthContextProvider.cs` + `backend/Auth/AuthContext.cs` — DI-провайдер контекста аутентификации; на каждый запрос сверяется, что пользователь всё ещё есть в базе.
5. `backend/Controllers/AuthController.cs` — маршруты `POST /api/auth/login`, `POST /api/auth/logout`, `GET /api/auth/me` (без входа — 401). Одинаковый ответ на неверный логин и неверный пароль.
6. `backend/Controllers/UsersController.cs` — `GET /api/users` (справочник для выбора исполнителя), требует входа.
7. `backend/Controllers/VacationRequestsController.cs` — все маршруты заявок защищены: без входа 401; создание и назначение — только HRSpecialist, иначе 403; смена статуса — только Planner и только своей (назначенной ему) заявки, иначе 403; автор записи — вошедший пользователь.
8. `backend/Services/VacationRequestService.cs` — `CreateAsync` принимает `createdByUserId` (вместо константы 1), проверяет существование участка; `GetAssigneeCandidateAsync` разрешает назначать только роль Planner.
9. `backend/backend.csproj` — добавлен пакет `BCrypt.Net-Next 4.0.3`.
10. `db/seed.sql` — демонстрационные строки заменены на настоящие BCrypt-хэши (cost 12) учебного пароля `Passw0rd!`; проверено, что `Passw0rd!` сверяется, хэш не декодируется из Base64.
11. `frontend/src/authStore.js` — общее состояние текущего пользователя, восстановление сессии через `GET /api/auth/me` при старте, вход/выход.
12. `frontend/src/api/tickets.js` — все запросы уходят с `credentials: 'include'` (cookie), добавлены `login`, `logout`, `fetchCurrentUser`, `assignTicket`, `changeTicketStatus`, `getUsers`.
13. `frontend/src/pages/Login.vue` — реальный вход через backend: верный пароль → сессия и переход к списку; неверный → «Неверный логин или пароль»; нет сервера → подсказка запустить backend.
14. `frontend/src/App.vue`, `frontend/src/components/AppHeader.vue` — показывают ФИО и роль вошедшего, кнопку выхода; пункт «Создать заявку» виден только кадровому специалисту.
15. `frontend/src/pages/TicketList.vue`, `frontend/src/pages/TicketNew.vue` — 401 от API интерпретируется как приглашение войти; форма создания недоступна без роли HRSpecialist с сообщением про 403.
16. `docs/role-matrix.md` — матрица ролей с ролями и путями этого проекта.

## 3. Доказательство успеха

Что проверяли | Как (UI / Swagger / SQL / скрин) | Результат
---|---|---|
Вход `hr.ivanova` / `Passw0rd!` | UI `/login`, вкладка Network | `POST /api/auth/login` → 200, Set-Cookie `vp_session`, переход к списку заявок, ФИО в сайдбаре
Список заявок после входа | UI `/` | `GET /api/vacation-requests` → 200, таблица заполнена
Пароль в БД | psql: `SELECT login, password_hash FROM users;` | `$2b$12$…` — длинный BCrypt-хэш, не равен `Passw0rd!` и не декодируемый из Base64
Смена статуса своей заявки | Swagger: вход `planner.petrov`, PATCH `/api/vacation-requests/2/status` `InProgress` | 200, статус обновился

Лог входа (Network): `POST /api/auth/login 200` · Set-Cookie: `vp_session=…; HttpOnly; SameSite=Lax`.

## 4. Доказательство ошибки / отказа

Что сделали неверно / отказ | Ожидание | Факт
---|---|---|
POST создать заявку без cookie (Swagger/Postman) | 401 | 401 `{"title": "Требуется вход в систему."}`
Вход `planner.petrov` → POST создать заявку | 403 | 403 «Создавать заявки может только кадровый специалист (HRSpecialist)»
Вход `planner.petrov` → PATCH статуса чужой заявки VR-00001 | 403 | 403 «Менять статус может только ответственный за планирование, которому назначена эта заявка»
Вход с неверным паролем для `hr.ivanova` | 401 | 401 «Неверный логин или пароль» (совпадает с ответом на несуществующий логин)
Описание со `<script>alert(1)</script>` в UI | текст виден, alert не выполняется | в таблице виден текст `<script>alert(1)</script>`, окно alert не появилось (Vue интерполирует, `v-html` не используется)

## 5. Что осталось на следующую работу

1. Сквозная сборка на развёрнутом стенде: Vue 5173 + API 5000 + PostgreSQL одновременно, один и тот же id на экране, в Network и в SQL (ЛР12).
2. Включить рабочий режим `VITE_USE_MOCK=false` по умолчанию и проверить CORS на конкретном origin.
3. Дописать README до уровня «сосед разворачивает без подсказок».

## 6. Запуск

Команды из README, которые нужны, чтобы сосед повторил эту работу:

```bash
sudo -u postgres psql -d course_vacation_planning -f db/schema.sql
sudo -u postgres psql -d course_vacation_planning -f db/seed.sql
cd backend && dotnet run        # http://localhost:5000
cd frontend && npm install && npm run dev   # http://localhost:5173
```

Учебные логины: `hr.ivanova`, `planner.petrov`, `manager.sidorova` — пароль `Passw0rd!` (только учебный контур). Секреты и строка подключения БД в README не публикуются.

Подпись студента: __ дата: __
