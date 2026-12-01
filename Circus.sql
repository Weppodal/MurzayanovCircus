--USE [master]
--GO
--IF EXISTS (SELECT name FROM sys.databases WHERE name = N'Circus')
--BEGIN
--ALTER DATABASE [Circus] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--DROP DATABASE [Circus];
--END
--GO
--CREATE DATABASE [Circus]
--CONTAINMENT = NONE
--ON  PRIMARY
--( NAME = N'Circus', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\Circus.mdf' ,
--SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
--LOG ON
--( NAME = N'Circus_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.MSSQLSERVER\MSSQL\DATA\Circus_log.ldf' ,
--SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
--WITH CATALOG_COLLATION = DATABASE_DEFAULT
--GO
USE [Circus];
GO
-- 1. Создание логинов и пользователей
--CREATE LOGIN [CircusActor] WITH PASSWORD = 'Ac1451r', CHECK_POLICY = OFF;
--CREATE LOGIN [CircusManager] WITH PASSWORD = 'Man1925g', CHECK_POLICY = OFF;
--CREATE LOGIN [CircusOwner] WITH PASSWORD = 'B12200s', CHECK_POLICY = OFF;
--GO
--CREATE USER [CircusActor] FOR LOGIN [CircusActor];
--CREATE USER [CircusManager] FOR LOGIN [CircusManager];
--CREATE USER [CircusOwner] FOR LOGIN [CircusOwner];
--GO
--CREATE ROLE [Actor];
--CREATE ROLE [Manager];
--CREATE ROLE [Owner];
--GO
--ALTER ROLE [db_datareader] ADD MEMBER [Manager];
--ALTER ROLE [db_datawriter] ADD MEMBER [Manager];
--ALTER ROLE [db_owner] ADD MEMBER [Owner];
--ALTER ROLE [Actor] ADD MEMBER [CircusActor];
--ALTER ROLE [Manager] ADD MEMBER [CircusManager];
--ALTER ROLE [Owner] ADD MEMBER [CircusOwner];
--GO
-- 2. Создание таблиц
CREATE TABLE Travels
(
ID Int primary key not null,
ArrivalDate date not null,
DepartureDate date not null,
Address varchar(50) not null
)
CREATE TABLE EventType
(
ID int primary key not null,
Name varchar(50) not null unique default 'Выступление'
)
CREATE TABLE Events
(
ID int primary key not null,
EventTypeID int foreign key references EventType(ID) not null,
PlaceID int foreign key references Travels(ID) not null,
StartTime datetime not null,
Duration int not null
)
CREATE TABLE Roles
(
ID int primary key not null,
Name varchar(50) not null unique
)
CREATE TABLE Staff
(
ID int primary key not null,
Surname varchar(50) not null,
Name varchar(50) not null,
Patronymic varchar(50),
Phone char(11) MASKED WITH (FUNCTION = 'partial(1, "********", 2)')
        CONSTRAINT CK_Phone CHECK (Phone LIKE '7[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]') NOT NULL,
RoleID int foreign key references Roles(ID) not null,
Login nvarchar(50) not null unique,
Password nvarchar(20) not null,
IsActive bit not null default 1    -- Статус: 1 - работает, 0 - уволен
)
CREATE TABLE AnimalsType
(
ID int primary key not null,
Name varchar(50) not null unique
)
CREATE TABLE Animals
(
ID int primary key not null,
AnimalTypeID int foreign key references AnimalsType(ID) not null,
Name varchar(50) unique,
IsActive bit not null default 1
)
CREATE TABLE EquipmentType
(
ID int primary key not null,
Name varchar(50) not null unique default 'Реквизит'
)
CREATE TABLE Equipment
(
ID int primary key not null,
EquipmentTypeID int foreign key references EquipmentType(ID) not null,
Name varchar(50) not null,
IsActive bit not null default 1
)
CREATE TABLE Rates
(
ID int primary key not null,
Name varchar(50) not null unique,
Discount decimal(3,2) CHECK (Discount BETWEEN 0 and 1) not null
)
CREATE TABLE Tickets
(
ID int primary key not null,
EventID int foreign key references Events(ID) not null,
RateID int foreign key references Rates(ID) not null,
Row int not null CHECK(Row > 0),
Seat int not null CHECK(Seat > 0),
Cost decimal(6,2) CHECK(Cost > 0) not null
)
CREATE TABLE Activities
(
ID int primary key not null,
EventID int foreign key references Events(ID) not null,
ActorID int foreign key references Staff(ID),
AnimalID int foreign key references Animals(ID),
EquipmentID int foreign key references Equipment(ID)
)
GO
-- 3. Заполнение базовых справочников
INSERT INTO Rates (ID, Name, Discount) VALUES
(1, 'Детский', 0.30), (2, 'Подростковый', 0.15), (3, 'Взрослый', 0.00);
INSERT INTO EventType (ID, Name) VALUES
(1, 'Репетиция'), (2, 'Выступление');
INSERT INTO Roles (ID, Name) VALUES
(1, 'Артист'), (2, 'Менеджер');
INSERT INTO AnimalsType (ID, Name) VALUES
(1, 'Индийский слон'), (2, 'Африканский лев'), (3, 'Бенгальский тигр'), (4, 'Бурый медведь'), (5, 'Шимпанзе');
INSERT INTO EquipmentType (ID, Name) VALUES
(1, 'Реквизит'), (2, 'Световая пушка'), (3, 'Акустическая система'), (4, 'Дым-машина');
INSERT INTO Travels (ID, ArrivalDate, DepartureDate, Address) VALUES
(1, '2024-05-01', '2024-05-10', 'Москва, ул. Цветной бульвар, 13'),
(2, '2024-05-15', '2024-05-25', 'Санкт-Петербург, наб. Фонтанки, 3'),
(3, '2024-06-01', '2024-06-10', 'Екатеринбург, ул. 8 Марта, 43'),
(4, '2024-06-15', '2024-06-25', 'Казань, ул. Площадь Тысячелетия, 2'),
(5, '2024-07-01', '2024-07-10', 'Нижний Новгород, ул. Коммунистическая, 38'),
(6, '2024-07-15', '2024-07-25', 'Ростов-на-Дону, пр. Буденновский, 45'),
(7, '2024-08-01', '2024-08-10', 'Сочи, ул. Депутатская, 8'),
(8, '2024-08-15', '2024-08-25', 'Краснодар, ул. Рашпилевская, 147'),
(9, '2024-09-01', '2024-09-10', 'Самара, ул. Молодогвардейская, 209'),
(10, '2024-09-15', '2024-09-25', 'Уфа, ул. Коммунистическая, 67'),
(11, '2024-10-01', '2024-10-10', 'Пермь, ул. Петропавловская, 42'),
(12, '2024-10-15', '2024-10-25', 'Воронеж, ул. 20-летия Октября, 121'),
(13, '2024-11-01', '2024-11-10', 'Саратов, ул. Чапаева, 61'),
(14, '2024-11-15', '2024-11-25', 'Тюмень, ул. Первомайская, 15'),
(15, '2024-12-01', '2024-12-10', 'Омск, ул. Маркса, 25'),
(16, '2024-12-15', '2024-12-25', 'Новосибирск, ул. Орджоникидзе, 30'),
(17, '2025-01-05', '2025-01-15', 'Красноярск, пр. Мира, 129'),
(18, '2025-01-20', '2025-01-30', 'Иркутск, ул. Дзержинского, 56'),
(19, '2025-02-05', '2025-02-15', 'Хабаровск, ул. Краснореченская, 102'),
(20, '2025-02-20', '2025-03-01', 'Владивосток, ул. Светланская, 103');
INSERT INTO Staff (ID, Surname, Name, Patronymic, Phone, RoleID, Login, Password, IsActive) VALUES
(1, 'Запашный', 'Эдгард', 'Вальтерович', '79031234567', 1, 'eZapashny', 'TigerKing76!', 1),
(2, 'Никулин', 'Максим', 'Юрьевич', '79162345678', 2, 'mNikulin', 'CircusBoss_24', 1),
(3, 'Петрова', 'Анна', 'Сергеевна', '79854567890', 1, 'aPetrova', 'AnnyStar92#', 1),
(4, 'Кузнецов', 'Олег', 'Николаевич', '79056789012', 1, 'oKuznetsov', 'Oleg_Trapeze88', 1),
(5, 'Васильева', 'Елена', 'Игоревна', '79318901234', 1, 'eVasilieva', 'LenaVasil_55$', 1),
(6, 'Михайлов', 'Юрий', 'Семенович', '79990123456', 1, 'yMikhailov', 'YuraMikh1980', 1),
(7, 'Федоров', 'Роман', 'Олегович', '79332345678', 1, 'rFedorov', 'Romka_Juggler7', 0),
(8, 'Волков', 'Денис', 'Максимович', '79554567890', 1, 'dVolkov', 'WolfDen_99!', 0),
(9, 'Семенов', 'Антон', 'Валерьевич', '79776789012', 2, 'aSemenov', 'AntSem_Admin1', 1),
(10, 'Егоров', 'Павел', 'Дмитриевич', '79887890123', 2, 'pEgorov', 'PavelEgorov#2', 1),
(11, 'Козлов', 'Илья', 'Сергеевич', '79998901234', 2, 'iKozlov', 'IlyaKoz_2024', 1),
(12, 'Степанов', 'Максим', 'Андреевич', '79019012345', 2, 'mStepanov', 'MaxStep_777', 1),
(13, 'Павлов', 'Сергей', 'Петрович', '79020123456', 2, 'sPavlov', 'SergPavlov@85', 1);
INSERT INTO Animals (ID, AnimalTypeID, Name, IsActive) VALUES
(1, 1, 'Раджа', 1), (2, 2, 'Симба', 1), (3, 3, 'Шерхан', 1), (4, 4, 'Потапыч', 1), (5, 5, 'Чарли', 1),
(6, 1, 'Лакшми', 1), (7, 2, 'Муфаса', 1), (8, 3, 'Акела', 1), (9, 4, 'Балу', 0), (10, 5, 'Чичи', 0),
(11, 2, 'Цезарь', 1), (12, 3, 'Тигр', 1), (13, 1, 'Слоник', 1), (14, 4, 'Бернард', 1), (15, 5, 'Анфиса', 1),
(16, 2, 'Клеопатра', 0), (17, 3, 'Зара', 0), (18, 4, 'Гризли', 0), (19, 5, 'Лола', 0), (20, 1, 'Джамбо', 0);
INSERT INTO Equipment (ID, EquipmentTypeID, Name, IsActive) VALUES
(1, 1, 'Трапеция', 1), (2, 1, 'Кольцо для прыжков', 1), (3, 2, 'Прожектор LED-500', 1), (4, 3, 'Сабвуфер JBL', 1),
(5, 4, 'Генератор тумана', 1), (6, 1, 'Жонглерские булавы', 1), (7, 2, 'Лазерная установка', 0), (8, 3, 'Микшерный пульт', 0),
(9, 4, 'Крио-пушка', 1), (10, 1, 'Батут профессиональный', 1), (11, 2, 'Стробоскоп', 1), (12, 3, 'Радиомикрофон', 1),
(13, 4, 'Конфетти-машина', 1), (14, 1, 'Канат стальной', 1), (15, 2, 'Ультрафиолет', 1), (16, 3, 'Монитор звуковой', 1),
(17, 4, 'Огнемет сценический', 0), (18, 1, 'Велосипед цирковой', 0), (19, 2, 'Диско-шар', 0), (20, 3, 'Акустический кабель', 0);
GO
-- 4. Генерация перемешанных Событий
DECLARE @j INT = 1;
DECLARE @RandomDays INT;
DECLARE @RandomHours INT;
WHILE @j <= 20
BEGIN
SET @RandomDays = ABS(CHECKSUM(NEWID())) % 90;
SET @RandomHours = 13 + (ABS(CHECKSUM(NEWID())) % 7);
INSERT INTO Events (ID, EventTypeID, PlaceID, StartTime, Duration)
VALUES (
@j,
CASE WHEN @j % 4 = 0 THEN 1 ELSE 2 END,
(ABS(CHECKSUM(NEWID())) % 20) + 1,
DATEADD(hour, @RandomHours, CAST(DATEADD(day, @RandomDays, '2024-05-01') AS DATETIME)),
CASE WHEN @j % 5 = 0 THEN 180 ELSE 120 END
);
SET @j = @j + 1;
END
GO
-- 5. Автогенерация пачки Билетов на каждое событие (по 4 билета)
DECLARE @eventId INT = 1;
DECLARE @ticketId INT = 1;
DECLARE @row INT;
WHILE @eventId <= 20
BEGIN
SET @row = 1;
WHILE @row <= 4
BEGIN
INSERT INTO Tickets (ID, EventID, RateID, Row, Seat, Cost) -- Добавлен EventID
VALUES (@ticketId, @eventId, (ABS(CHECKSUM(NEWID())) % 3) + 1, @row, ABS(CHECKSUM(NEWID())) % 15 + 1, 800.00 + (@row * 200));
SET @ticketId = @ticketId + 1;
SET @row = @row + 1;
END
SET @eventId = @eventId + 1;
END
GO
-- 6. Наполнение таблицы связей Activities (Реальное "Многие-ко-многим")
INSERT INTO Activities (ID, EventID, ActorID, AnimalID, EquipmentID) VALUES
-- Событие 1 (Слоновое гранд-шоу, номера идут один за другим)
(1,  1, 1,    1,    NULL),  -- Эдгард Запашный и слон Раджа
(2,  1, 3,    NULL, 2),     -- Анна Петрова и кольцо для прыжков
(3,  1, 4,    6,    1),     -- Олег Кузнецов, слон Лакшми и трапеция
(4,  1, 5,    NULL, 6),     -- Елена Васильева жонглирует булавами
(5,  1, 6,    13,   3),     -- Юрий Михайлов, слоник под прожектором
(6,  1, 7,    20,   4),     -- Роман Федоров, слон Джамбо и акустика

-- Событие 2 (Хищники: львы и тигры)
(7,  2, 4,    2,    NULL),  -- Олег Кузнецов и лев Симба
(8,  2, 5,    7,    1),     -- Елена Васильева, лев Муфаса и трапеция
(9,  2, 6,    11,   7),     -- Юрий Михайлов, лев Цезарь и лазерная установка
(10, 2, 1,    16,   17),    -- Эдгард Запашный, львица Клеопатра и огнемет
(11, 2, 8,    3,    14),    -- Денис Волков с тигром Шерхан на канате
(12, 2, NULL, 8,    11),    -- Тигр Акела под стробоскопом
-- Событие 3 (Медвежий бенефис + спецэффекты)
(13, 3, 6,    4,    NULL),  -- Юрий Михайлов и медведь Потапыч
(14, 3, 7,    9,    6),     -- Роман Федоров, медведь Балу и булавы
(15, 3, NULL, NULL, 10),    -- Профессиональный батут на арене
(16, 3, 3,    14,   18),    -- Анна Петрова, медведь Бернард и цирковой велосипед
(17, 3, 8,    18,   5),     -- Денис Волков, медведь Гризли в тумане
(18, 3, 4,    NULL, 13),    -- Олег Кузнецов включает конфетти-машину
-- Событие 4 (Обезьяньи трюки)
(19, 4, 8,    5,    NULL),  -- Денис Волков с шимпанзе Чарли
(20, 4, 1,    10,   14),    -- Эдгард Запашный с шимпанзе Чичи
(21, 4, 3,    15,   19),    -- Анна Петрова, шимпанзе Анфиса под диско-шаром
(22, 4, 5,    19,   10),    -- Елена Васильева, шимпанзе Лола на батуте
-- Событие 5 (Экстрим, тигры и спецэффекты)
(23, 5, 3,    12,   NULL),  -- Анна Петрова с тигром
(24, 5, NULL, 17,   9),     -- Тигр Зара и крио-пушка
(25, 5, 6,    NULL, 15),    -- Юрий Михайлов работает с ультрафиолетом
(26, 5, 7,    NULL, 12),    -- Роман Федоров с радиомикрофоном
(27, 5, 8,    NULL, 2),     -- Денис Волков с кольцом для прыжков
-- Событие 6 (Концертный номер и иллюзия)
(28, 6, 4,    NULL, 3),     -- Олег Кузнецов под прожектором
(29, 6, NULL, 11,   NULL),   -- Лев Цезарь
(30, 6, 1,    NULL, 8),     -- Эдгард Запашный за микшерным пультом
(31, 6, 5,    NULL, 16),    -- Елена Васильева и звуковой монитор
-- Событие 7 (Слоны, дубль 2)
(32, 7, 5,    1,    4),
(33, 7, 6,    6,    20),    -- Акустический кабель
(34, 7, 7,    13,   1),
(35, 7, 8,    20,   2),
-- Событие 8
(36, 8, 7,    14,   7),
(37, 8, 1,    4,    10),
(38, 8, 3,    9,    18),
-- Событие 9
(39, 9, 8,    2,    8),
(40, 9, 4,    7,    11),
(41, 9, 5,    11,   3),
-- Событие 10
(42, 10, 1,   15,   9),
(43, 10, 3,   5,    13),
(44, 10, 6,   10,   5),
(45, 10, 7,   19,   19),
-- Событие 11
(46, 11, 3,   1,    1),
(47, 11, 4,   6,    6),
(48, 11, 5,   13,   2),
-- Событие 12
(49, 12, 4,   2,    2),
(50, 12, 5,   7,    7),
(51, 12, 6,   11,   15),
(52, 12, 1,   16,   17),
-- Событие 13
(53, 13, 5,   3,    3),
(54, 13, 6,   8,    8),
(55, 13, 7,   12,   12),
-- Событие 14
(56, 14, 6,   4,    4),
(57, 14, 7,   9,    9),
(58, 14, 8,   14,   14),
(59, 14, 3,   18,   18),
-- Событие 15
(60, 15, 7,   5,    5),
(61, 15, 8,   10,   10),
(62, 15, 1,   15,   13),
-- Событие 16
(63, 16, 8,   6,    6),
(64, 16, 1,   1,    1),
(65, 16, 3,   13,   3),
(66, 16, 4,   20,   11),
-- Событие 17
(67, 17, 1,   7,    7),
(68, 17, 3,   2,    2),
(69, 17, 5,   11,   16),
(70, 17, 6,   16,   4),
-- Событие 18
(71, 18, 3,   8,    8),
(72, 18, 4,   3,    14),
(73, 18, 7,   12,   7),
(74, 18, 8,   17,   15),
-- Событие 19
(75, 19, 4,   9,    9),
(76, 19, 5,   4,    5),
(77, 19, 6,   14,   10),
(78, 19, 1,   18,   17),
-- Событие 20
(79, 20, 5,   10,   10),
(80, 20, 6,   5,    13),
(81, 20, 7,   15,   12),
(82, 20, 8,   19,   19);
GO