# Приёмочные проверки стенда
 
Проект: ИИ-система планирования графика отпусков и расчёта явочной численности (ОАО «РЖД»).
Стенд: Vue `http://localhost:5173` · ASP.NET Core `http://localhost:5000` · PostgreSQL 16 (порт 5432).
 
Обязательный сценарий ЛР12: принимающий входит → создаёт объект через UI → назначает исполнителя → исполнитель входит вторым пользователем → ставит InProgress → один id виден в UI, Network и SQL → после рестарта API запись остаётся.
 
## Как выполнять
 
Каждый пункт отмечайте фактом (значение id, код ответа, скрин или текст ответа). Записывайте один и тот же id во всех трёх доказательствах.
 
## Чек-лист
 
№ | Проверка | Ожидание | Факт
---|---|---|---
1 | `npm run dev` с `VITE_USE_MOCK=false` | запросы из UI идут на `localhost:5000` (Network) | ок: mock отключён, запросы `/api/...` проходят через прокси Vite на backend 
2 | Вход `hr.ivanova` / `Passw0rd!` через `/login` | 200, cookie `vp_session`, ФИО и роль в сайдбаре | ок: вход выполнен, ФИО и роль отображаются в шапке
3 | Создание заявки через UI (`/new`) | POST → 201, в Response есть `id` и `number`; заявка в списке со статусом «Новая» | ок: создана заявка `id = 6`, `number = VR-00006`, статус New 
4 | Тот же id в PostgreSQL | `SELECT id, number, title, status, assignee_user_id FROM vacation_requests WHERE id = <id>;` возвращает ту же строку | ок: `6 \| VR-00006 \| Проверка XSS и прав \| InProgress \| 2` 
5 | Назначение исполнителя (выпадающий список в таблице) | PATCH → 200, `assignee_user_id` заполнен у того же id | ок: исполнитель Петров назначен, у `id = 6` `assignee_user_id = 2`
6 | Выход, вход `planner.petrov` вторым пользователем | 200, роль «Ответственный за планирование» | ок: вход `planner.petrov` выполнен, `id = 2`, роль Planner
7 | Перевод той же заявки в InProgress | PATCH → 200, статус той же записи = InProgress | ок: у `id = 6` статус InProgress; проверка запросом `PATCH …/2/status` → HTTP 200, в БД `InProgress`
8 | POST без входа (Swagger, чистое окно) | 401 | ок: `POST /api/vacation-requests` без входа → HTTP 401
9 | Чужая запись: `planner.petrov` → статус не его заявки | 403 | ок: `planner.petrov` → `PATCH …/5/status` (заявка назначена другому исполнителю) → HTTP 403
10 | Перезапуск `dotnet run` (Ctrl+C → снова) | GET по тому же id возвращает ту же запись | ок: после перезапуска API заявка `id = 6` осталась в списке и в БД
11 | Описание со `<script>alert(1)</script>` | текст на экране, alert не выполняется | ок: в таблице виден текст `<script>alert(1)</script>`, окно alert не появилось
12 | Столбец `password_hash` | BCrypt `$2b$12$…`, не `Passw0rd!` | ок: у `hr.ivanova`, `planner.petrov`, `manager.sidorova`, `planner.kuznetsova` хэш начинается с `$2b$12$`
 
## Запись одного id
 
После шага 3 зафиксируйте:
 
- id = 6 · number = VR-00006
 
Доказательства совпадают, если:
 
- UI: строка таблицы с этим number;
- Network: POST 201 с этим id в Response;
- SQL: `WHERE id = <id>` возвращает ту же строку.
 
## SQL-запрос для доказательства
 
```sql
SELECT id, number, title, status, assignee_user_id
FROM vacation_requests
WHERE id = 6;
```
 
## Известная проблема CORS
 
Если запрос виден в Network, Swagger работает, но приложение не получает ответ, а в консоли браузера — сообщение CORS, значит, backend запущен без политики `frontend` (см. `backend/Program.cs`, `UseCors`). Это не ошибка 500