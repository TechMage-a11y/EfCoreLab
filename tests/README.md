# Каркасы тестов

Проекты в этой папке ссылаются на `src/EfCoreLab.Data`, поэтому **до выполнения шага 6.5 они не собираются**: в шаблоне нет `src/`. Это ожидаемо.

Порядок работы:

1. Создайте проекты `src/` по шагу 6.5 README.
2. Добавьте тестовые проекты в своё решение:

```powershell
dotnet sln add tests/EfCoreLab.Tests.Unit tests/EfCoreLab.Tests.Integration
```

3. Восстановите пакеты и запустите тесты:

```powershell
dotnet restore
dotnet test tests/EfCoreLab.Tests.Unit
dotnet test tests/EfCoreLab.Tests.Integration   # нужен Docker
```

Интеграционные тесты поднимают `postgres:16-alpine` через Testcontainers; локальный контейнер из `docker-compose.yml` для них не нужен.

Каркасные тесты опираются на seed-данные из раздела 10 README: записи `StudentId/CourseId` = `1/1` и `2/2`. Если вы изменили seed, поправьте тесты.
