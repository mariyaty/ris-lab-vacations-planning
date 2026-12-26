-- ЛР9. Обязательные SQL-запросы.

-- 1. Фильтр по статусу и сортировка по дате создания (сначала новые).
SELECT vr.number, vr.title, st.name AS status, vr.created_at
FROM vacation_requests AS vr
JOIN statuses AS st ON st.id = vr.status_id
WHERE st.code = 'New'
ORDER BY vr.created_at DESC;

-- 2. JOIN: названия участка и статуса из справочников.
SELECT vr.number, vr.title, s.name AS site_name, st.name AS status
FROM vacation_requests AS vr
JOIN sites AS s ON s.id = vr.site_id
JOIN statuses AS st ON st.id = vr.status_id
ORDER BY vr.created_at DESC;

-- 3. GROUP BY: количество заявок по каждому статусу.
SELECT st.name AS status, COUNT(vr.id) AS request_count
FROM statuses AS st
LEFT JOIN vacation_requests AS vr ON vr.status_id = st.id
GROUP BY st.id, st.name
ORDER BY st.id;

-- 4. Автор (с ролью) и назначенный ответственный.
SELECT vr.number, creator.full_name AS created_by, r.name AS creator_role,
       assignee.full_name AS assignee, st.name AS status
FROM vacation_requests AS vr
JOIN users AS creator ON creator.id = vr.created_by_user_id
JOIN roles AS r ON r.id = creator.role_id
JOIN statuses AS st ON st.id = vr.status_id
LEFT JOIN users AS assignee ON assignee.id = vr.assignee_user_id
ORDER BY vr.created_at DESC;

-- 5. Проверка внешнего ключа.
-- Раскомментируйте и выполните отдельно: PostgreSQL должен отклонить
-- вставку, потому что статуса с id = 99 нет в справочнике.
--
-- INSERT INTO vacation_requests
--     (number, title, description, site_id, status_id, created_by_user_id)
-- VALUES
--     ('VR-INVALID', 'Тест неверного статуса',
--      'Проверка внешнего ключа на справочник статусов.', 1, 99, 1);
