USE TechnoSystemDB;
GO

INSERT INTO Role (Name) VALUES 
('Администратор'),
('Менеджер'),
('Авторизированный клиент');
GO

INSERT INTO [User] (FullName, RoleId, Login, Password, Email, Phone) VALUES
('Соколов Андрей Иванович', 1, 'admin@techsys.ru', 'a1b2c3', 'admin@techsys.ru', '+7 (999) 123-45-67'),
('Ковалева Елена Петровна', 2, 'manager@techsys.ru', 'd4e5f6', 'manager@techsys.ru', '+7 (999) 234-56-78'),
('Белов Денис Сергеевич', 3, 'd.belov@mail.ru', 'g7h8i9', 'd.belov@mail.ru', '+7 (999) 345-67-89'),
('Григорьева Анастасия Викторовна', 3, 'a.grigorieva@yandex.ru', 'j0k1l2', 'a.grigorieva@yandex.ru', '+7 (999) 456-78-90');
GO

INSERT INTO RequestStatus (Name) VALUES
('Новая'),
('В обработке'),
('Подтверждена'),
('Отклонена'),
('Завершена');
GO

INSERT INTO Service (Name, Category, Description) VALUES
('Хостинг приложений', 'Cloud', 'Размещение и поддержка веб-приложений'),
('Виртуальные серверы', 'Infrastructure', 'Выделенные VPS и контейнеры'),
('Резервное копирование', 'Backup', 'Автоматическое бэкапирование данных'),
('CRM система', 'Business', 'Управление взаимоотношениями с клиентами'),
('BI аналитика', 'Analytics', 'Бизнес-аналитика и отчётность'),
('Защита данных', 'Security', 'Шифрование и защита информации');
GO

INSERT INTO Tarif (Name, ServiceId, MonthCount, Date, Price, BasePrice, UserLimit, FreeLicense, Image, Description, IsActive) VALUES
('Базовый Cloud', 1, 12, '2024-06-01', 12000, 15000, 10, 45, 'cloud_basic.png', 'Базовый облачный хостинг для небольших проектов', 1),
('Корпоративный CRM', 4, 6, '2024-07-01', 45000, 50000, 50, 15, 'crm_corp.png', 'Полный CRM для корпоративных клиентов', 1),
('Бизнес-аналитика Pro', 5, 12, '2024-08-01', 78000, 90000, 25, 8, 'bi_tools.png', 'Продвинутые инструменты бизнес-аналитики', 1),
('Стартап-пакет VPS', 2, 3, '2024-09-01', 25000, 30000, 5, 20, 'vps_startup.png', 'Виртуальные серверы для стартапов', 1),
('Enterprise Security', 6, 12, '2024-10-01', 120000, 150000, 100, 3, 'security_ent.png', 'Комплексная защита данных для предприятий', 1);
GO

INSERT INTO Request (TarifId, UserId, Date, RequestStatusId, LicenseCount, FullPrice, Comment) VALUES
(1, 3, '2024-05-10', 3, 5, 60000, 'Срочное подключение'),
(2, 4, '2024-05-12', 1, 10, 450000, 'Тестовый период'),
(3, 3, '2024-05-15', 2, 3, 234000, 'Дополнительные опции');
GO

INSERT INTO PaymentWay (Name) VALUES
('Банковская карта'),
('Безналичный расчет'),
('Электронный кошелек'),
('Банковский перевод');
GO

INSERT INTO PaymentStatus (Name) VALUES
('Ожидание'),
('Оплачено'),
('Отменено'),
('Возвращено');
GO

INSERT INTO Payment (UserId, Date, Price, PaymentWayId, PaymentStatusId, RequestId, TransactionNumber) VALUES
(3, '2024-05-05', 60000, 1, 2, 1, 'TXN-20240505-001'),
(4, '2024-05-08', 450000, 2, 1, 2, 'TXN-20240508-002');
GO