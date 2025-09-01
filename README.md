# To-do API

Простое API для управления списком задач на базе **ASP.NET Core 8,
Minimal API**.\
В качестве базы данных используется **SQLite**, интегрированный через **Entity Framework
Core**.\
В целях демонстрации добавлен frontend, целиком сгенерированный нейросетью.

## Структура проекта

Основные файлы и папки:

-   **Program.cs** — точка входа, конфигурация приложения и маршрутов.
-   **Data/TodoDbContext.cs** — контекст базы данных (Entity Framework
    Core).
-   **Models/TodoTask.cs** — модель задачи.
-   **Repositories/** — слой работы с данными (`ITodoRepository`,
    `TodoEfRepository`).
-   **Services/** — бизнес-логика (`ITodoService`, `TodoService`).
-   **Endpoints/TodoEndpoints.cs** — конечные точки типа CRUD для работы с задачами.
-   **Middleware/** — промежуточные обработчики для логирования и
    обработки ошибок.

## Примеры API

### Получить все задачи

    GET /todo

### Получить задачу по ID

    GET /todo/{id}

### Создать новую задачу

    POST /todo

Тело запроса:

``` json
{
  "title": "Заняться спортом",
  "isCompleted": false
}
```

### Обновить задачу

    PUT /todo/{id}

Тело запроса:

``` json
{
  "title": "Обновлённая задача",
  "isCompleted": true
}
```

### Удалить задачу

    DELETE /todo/{id}
