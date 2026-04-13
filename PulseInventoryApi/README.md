# PulseInventoryApi

## Локальный запуск (без секретов в репозитории)

### Вариант 1: запуск одной командой (Docker + миграции + Swagger)

Из корня репозитория:

```powershell
.\run-dev.ps1
```

1) Задай секреты через user-secrets (Development):

```powershell
cd .\PulseInventoryApi
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=PulseInventoryDb;Username=postgres;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Key" "YOUR_LONG_RANDOM_KEY"

# (опционально) seed Admin пользователя
dotnet user-secrets set "SeedUsers:Admin:UserName" "admin"
dotnet user-secrets set "SeedUsers:Admin:Email" "admin@example.com"
dotnet user-secrets set "SeedUsers:Admin:FullName" "Admin"
dotnet user-secrets set "SeedUsers:Admin:Password" "Admin_123!"

# (опционально) seed Manager пользователя
dotnet user-secrets set "SeedUsers:Manager:UserName" "manager"
dotnet user-secrets set "SeedUsers:Manager:Email" "manager@example.com"
dotnet user-secrets set "SeedUsers:Manager:FullName" "Manager"
dotnet user-secrets set "SeedUsers:Manager:Password" "Manager_123!"

# (опционально) seed Accountant пользователя
dotnet user-secrets set "SeedUsers:Accountant:UserName" "accountant"
dotnet user-secrets set "SeedUsers:Accountant:Email" "accountant@example.com"
dotnet user-secrets set "SeedUsers:Accountant:FullName" "Accountant"
dotnet user-secrets set "SeedUsers:Accountant:Password" "Accountant_123!"
```

2) Применить миграции и запустить API:

```powershell
dotnet ef database update
dotnet run
```

## Роли

- При старте создаются роли `Admin`, `Manager`, `Accountant` (`RoleSeederHostedService`).
- Если заполнены настройки `SeedUsers:*`, создаются пользователи и им назначаются роли (`DefaultUsersSeederHostedService`).

## Настройка AI-помощника

AI-чат теперь работает через **OpenAI API** и ожидает ключ в конфигурации backend.

Рекомендуемый способ для локальной разработки:

```powershell
cd .\PulseInventoryApi
dotnet user-secrets set "OpenAI:ApiKey" "ВАШ_OPENAI_API_KEY"
```

Дополнительно можно настроить параметры модели:

```powershell
dotnet user-secrets set "OpenAI:Model" "gpt-4o-mini"
dotnet user-secrets set "OpenAI:Endpoint" "https://api.openai.com/v1/chat/completions"
dotnet user-secrets set "OpenAI:TimeoutSeconds" "30"
```

Также поддерживаются переменные окружения `OpenAI__ApiKey`, `OpenAI__Model`, `OpenAI__Endpoint` и другие поля секции `OpenAI`.
