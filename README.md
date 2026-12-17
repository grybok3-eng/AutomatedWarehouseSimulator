# Automated Warehouse Simulator (SCADA)

Навчальний проєкт з дисципліни **«Прикладне програмування автоматизованих систем керування»** (Варіант 8 — Автоматизований складський комплекс).

**Стек технологій:** .NET 9, ASP.NET Core MVC, C#, MQTT (MQTTnet / Mosquitto), Entity Framework Core (SQLite), ASP.NET Core Identity, Telegram Bot API.

---

## Лабораторні роботи (ЛР 3 – ЛР 13)

| Робота | Тема | Версія коду |
|---|---|---|
| ЛР 3 | Розроблення класів і об'єктів для опису об'єкта керування | [commit `8178fa5`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/8178fa5) |
| ЛР 4 | Організація обміну даними через MQTT | [commit `395afda`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/395afda) |
| ЛР 5 | Створення та використання бібліотеки класів (`WarehouseScada.Core`) | [`lab5`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab5) |
| ЛР 6 | Розробка мнемосхеми технологічного процесу (ASP.NET Core MVC) | [`lab6`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab6) |
| ЛР 7 | Створення компонентів таймера і календаря | [`lab7`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab7) |
| ЛР 8 | Збереження показань датчиків у базі даних (EF Core) та аварійні пороги | [`lab8`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab8) |
| ЛР 8.1 | Заміна синхронного коду на асинхронний (`async`/`await`) | [`lab8.1`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab8.1) |
| ЛР 9 | Аутентифікація та авторизація (`FallbackPolicy`, CSRF) | [`lab9`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab9) |
| ЛР 10 | Автентифікація оператора (політика паролів, Lockout, журнал входів) | [`lab10`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab10) |
| ЛР 11 | Рольове розмежування доступу (`Admin`, `Technician`, `Operator`) | [`lab11`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab11) |
| ЛР 12 | Додавання виконавчих пристроїв (гістерезис, retained MQTT) | [`lab12`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab12) |
| ЛР 13 | Серверний `AlarmMonitor` та сповіщення (Telegram / Log) | [`lab13`](https://github.com/grybok3-eng/AutomatedWarehouseSimulator/tree/lab13) |

---

## Скріншоти виконання

### ЛР 3 — Симуляція складського комплексу
![ЛР 3 — Симуляція](screenshots/lab3_sim.png)

### ЛР 4 — Обмін телеметрією через MQTT
![ЛР 4 — MQTT](screenshots/lab4_mqtt.png)

### ЛР 5 — Бібліотека класів `WarehouseScada.Core`
![ЛР 5 — Верифікація](screenshots/lab5_verify.png)

### ЛР 6 — Мнемосхема технологічного процесу
![ЛР 6 — Мнемосхема](screenshots/lab6_mnemonic.png)

### ЛР 7 — Компоненти годинника та календаря
![ЛР 7 — Годинник і календар](screenshots/lab7_clock_calendar.png)

### ЛР 8 — Збереження показань у БД та аварійне підсвічування
![ЛР 8 — Аварія на мнемосхемі](screenshots/lab8_alarm.png)
![ЛР 8 — Історія показань](screenshots/lab8_history.png)
![ЛР 8 — База даних SensorSamples](screenshots/lab8_db.png)

### ЛР 9 — Аутентифікація та авторизація
![ЛР 9 — Перенаправлення на Login](screenshots/lab9_redirect.png)
![ЛР 9 — Публічна сторінка Privacy](screenshots/lab9_privacy.png)
![ЛР 9 — Меню після входу](screenshots/lab9_menu.png)

### ЛР 10 — Політика паролів, блокування та журнал входів
![ЛР 10 — Валідація слабкого пароля](screenshots/lab10_weak_pwd.png)
![ЛР 10 — Сторінка Lockout](screenshots/lab10_lockout.png)
![ЛР 10 — Журнал входів](screenshots/lab10_journal.png)
![ЛР 10 — Історія з автором збереження](screenshots/lab10_history.png)
![ЛР 10 — Перевірка БД](screenshots/lab10_db.png)

### ЛР 11 — Рольове розмежування доступу (RBAC)
![ЛР 11 — Керування ролями](screenshots/lab11_users.png)
![ЛР 11 — Налаштування порогів](screenshots/lab11_settings.png)
![ЛР 11 — Access Denied](screenshots/lab11_denied.png)
![ЛР 11 — Ролі в БД](screenshots/lab11_db.png)

### ЛР 12 — Виконавчі пристрої та гістерезис
![ЛР 12 — Симулятор](screenshots/lab12_sim.png)
![ЛР 12 — Мнемосхема з виконавчими механізмами](screenshots/lab12_actuators.png)

### ЛР 13 — Моніторинг аварій та сповіщення (Telegram / Log)
![ЛР 13 — Сторінка сповіщень](screenshots/lab13_notifications.png)
![ЛР 13 — Логи сповіщень](screenshots/lab13_log.png)
