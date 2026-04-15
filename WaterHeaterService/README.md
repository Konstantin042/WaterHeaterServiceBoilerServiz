# Система за управление на сервизно обслужване на бойлери
## "Ох баня, ох кеф"

### Описание на проекта

Това е уеб-базирана система за управление на сервизно обслужване на бойлери, разработена с ASP.NET Core MVC. Системата поддържа три типа потребители: администратори, техници и клиенти, всеки със специфични права и функционалности.

### Архитектура

Проектът следва трислойна архитектура:
- **Data Layer** - модели на данни и Entity Framework Core DbContext
- **Service Layer** - бизнес логика и услуги
- **Presentation Layer** - контролери и изгледи (MVC)

### Технологии

- **Backend**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0
- **Authentication**: ASP.NET Core Identity
- **Database**: Microsoft SQL Server (LocalDB)
- **Frontend**: HTML5, CSS3, Razor Views
- **Validation**: jQuery Validation

### Изисквания

- .NET 8.0 SDK или по-нова версия
- Visual Studio 2022 или по-нова версия (препоръчително)
- SQL Server Express LocalDB (инсталиран с Visual Studio)

### Инструкции за инсталация

1. **Разархивирайте проекта** в избрана от вас директория

2. **Отворете проекта в Visual Studio**:
   - Стартирайте Visual Studio
   - Изберете "Open a project or solution"
   - Навигирайте до папката `WaterHeaterService` и изберете `WaterHeaterService.csproj`

3. **Възстановете NuGet пакетите**:
   - В Visual Studio: Tools → NuGet Package Manager → Package Manager Console
   - Изпълнете командата: `dotnet restore`

4. **Създайте базата данни**:
   - В Package Manager Console изпълнете:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   
   Или чрез CLI:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Стартирайте приложението**:
   - Натиснете F5 или изберете Debug → Start Debugging
   - Приложението ще се отвори в браузъра по подразбиране

### Потребителски акаунти

При първоначално стартиране се създава администраторски акаунт:
- **Email**: admin@ohbanyakef.bg
- **Парола**: Admin123!

### Функционалности по роли

#### Клиент (Customer)
- Регистрация и вход в системата
- Създаване на заявки за сервизно обслужване
- Преглед на собствените заявки
- Филтриране на заявки по статус
- Редактиране на заявки (заглавие, описание, адрес, изображение)
- Изтриване на заявки (само със статус "Изчакваща")
- Прикачване на изображения към заявки

#### Техник (Tech)
- Преглед на назначените задачи
- Филтриране на задачи по модел на уреда
- Промяна на статус на заявките

#### Администратор (Administrator)
- Управление на всички заявки
- Назначаване на техници на заявки
- Филтриране на заявки по клиент
- Изтриване на всяка заявка
- CRUD операции с потребители
- Промяна на роли на потребители

### Структура на проекта

```
WaterHeaterService/
├── Controllers/           # MVC контролери
│   ├── AccountController.cs
│   ├── HomeController.cs
│   ├── ServiceRequestController.cs
│   └── UserController.cs
├── Data/                  # Data Layer
│   ├── Models/           # Entity модели
│   │   ├── ApplicationUser.cs
│   │   └── ServiceRequest.cs
│   └── ApplicationDbContext.cs
├── Models/               # View Models и Input Models
│   ├── InputModels/
│   └── ViewModels/
├── Services/             # Service Layer
│   ├── Interfaces/
│   └── Implementations/
├── Views/                # Presentation Layer
│   ├── Account/
│   ├── Home/
│   ├── ServiceRequest/
│   ├── Shared/
│   └── User/
├── wwwroot/             # Статични файлове
│   ├── css/
│   └── images/
├── appsettings.json     # Конфигурация
└── Program.cs          # Точка на вход
```

### База данни

Системата използва следните таблици:
- **AspNetUsers** - потребители
- **AspNetRoles** - роли
- **AspNetUserRoles** - връзка потребители-роли
- **ServiceRequests** - заявки за сервизно обслужване

### Валидации

Всички формуляри имат валидация:
- Задължителни полета
- Валиден имейл формат
- Минимална дължина на паролата (6 символа)
- Потвърждение на паролата
- Валиден телефонен номер
- Дата за посещение не може да бъде в миналото

### Статуси на заявки

- **Изчакваща** (Pending) - начален статус
- **Очаква посещение** (AwaitingVisit) - назначен техник
- **В прогрес** (InProgress) - текуща работа
- **Приключена** (Completed) - завършена заявка

### Бележки за разработчика

- Проектът използва Dependency Injection за управление на зависимостите
- Всички услуги са регистрирани в Program.cs
- Изображенията се съхраняват в `wwwroot/images/service-requests/`
- CSS стиловете са във външен файл за лесна поддръжка
- Кодът е коментиран за по-лесно разбиране

### Лиценз

Този проект е създаден за образователни цели.

### Контакти

За въпроси и проблеми, моля свържете се с разработчика.
