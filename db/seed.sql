-- Учебные данные. Все учётные записи и сведения вымышлены.
-- ЛР11: password_hash содержит настоящие BCrypt-хэши (cost 12) учебного
-- пароля Passw0rd!. Хэш не равен паролю и не декодируется из Base64.
-- Логины и учебные пароли разрешено держать в README (учебный контур).

INSERT INTO sites (id, name) VALUES
    (1, 'Участок связи'),
    (2, 'Локомотивное депо')
ON CONFLICT (id) DO UPDATE SET name = EXCLUDED.name;

INSERT INTO roles (id, code, name) VALUES
    (1, 'HRSpecialist', 'Кадровый специалист'),
    (2, 'Planner', 'Ответственный за планирование'),
    (3, 'Manager', 'Руководитель')
ON CONFLICT (id) DO UPDATE SET code = EXCLUDED.code, name = EXCLUDED.name;

INSERT INTO statuses (id, code, name) VALUES
    (1, 'New', 'Новая'),
    (2, 'InProgress', 'В работе'),
    (3, 'Closed', 'Завершена'),
    (4, 'Cancelled', 'Отменена')
ON CONFLICT (id) DO UPDATE SET code = EXCLUDED.code, name = EXCLUDED.name;

INSERT INTO users (id, full_name, login, password_hash, role_id) VALUES
    (1, 'Иванова Анна Сергеевна', 'hr.ivanova',
     '$2b$12$tpocou/sCwd/i/bXzInws.xriHrQrWYpb1JxcBSviXz3IIWTeFOAi', 1),
    (2, 'Петров Алексей Дмитриевич', 'planner.petrov',
     '$2b$12$JkCfW9I7uxJL6PECtaeFpuG3CU9vzaBI2DXWGSETCjPP8gc0FjKIa', 2),
    (3, 'Сидорова Елена Павловна', 'manager.sidorova',
     '$2b$12$eIgDUcWShqMi657uiekDCuGNQzfRg3YQO6JyDyulDNu4yJ0ISwlQy', 3)
ON CONFLICT (id) DO UPDATE SET
    full_name = EXCLUDED.full_name,
    login = EXCLUDED.login,
    password_hash = EXCLUDED.password_hash,
    role_id = EXCLUDED.role_id;

INSERT INTO vacation_requests
    (id, number, title, description, site_id, status_id,
     created_at, created_by_user_id, assignee_user_id)
VALUES
    (1, 'VR-00001', 'График отпусков участка связи',
     'Подготовить проект графика отпусков работников участка связи.',
     1, 1, CURRENT_TIMESTAMP - INTERVAL '4 days', 1, NULL),
    (2, 'VR-00002', 'План отпусков локомотивного депо',
     'Согласовать периоды отпусков сотрудников локомотивного депо.',
     2, 2, CURRENT_TIMESTAMP - INTERVAL '3 days', 1, 2),
    (3, 'VR-00003', 'Корректировка графика отпусков',
     'Проверить и внести согласованные изменения в график отпусков.',
     1, 3, CURRENT_TIMESTAMP - INTERVAL '2 days', 1, 2),
    (4, 'VR-00004', 'Перенос периода отпуска',
     'Рассмотреть запрос на перенос ранее запланированного периода отпуска.',
     2, 4, CURRENT_TIMESTAMP - INTERVAL '1 day', 1, NULL)
ON CONFLICT (id) DO UPDATE SET
    number = EXCLUDED.number,
    title = EXCLUDED.title,
    description = EXCLUDED.description,
    site_id = EXCLUDED.site_id,
    status_id = EXCLUDED.status_id,
    created_at = EXCLUDED.created_at,
    created_by_user_id = EXCLUDED.created_by_user_id,
    assignee_user_id = EXCLUDED.assignee_user_id;

-- Синхронизация счётчиков IDENTITY после вставки явных идентификаторов.
SELECT setval(pg_get_serial_sequence('roles', 'id'),
              (SELECT MAX(id) FROM roles), true);
SELECT setval(pg_get_serial_sequence('statuses', 'id'),
              (SELECT MAX(id) FROM statuses), true);
SELECT setval(pg_get_serial_sequence('sites', 'id'),
              GREATEST((SELECT COALESCE(MAX(id), 1) FROM sites), 1), true);
SELECT setval(pg_get_serial_sequence('users', 'id'),
              GREATEST((SELECT COALESCE(MAX(id), 1) FROM users), 1), true);
SELECT setval(pg_get_serial_sequence('vacation_requests', 'id'),
              GREATEST((SELECT COALESCE(MAX(id), 1) FROM vacation_requests), 1), true);
