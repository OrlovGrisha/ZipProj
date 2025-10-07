# ZIP Project

Приложение создал Орлов Григорий

Telegram: @Grisha_Orlov

Mail: giorlov03@yandex.ru

GitHub: https://github.com/OrlovGrisha

## Запуск сервера

Сервер находится в папке ZipProjects в zip-архиве.

### Предварительные требования
- Docker и Docker Compose
- .NET 9.0 SDK (для разработки)

### Запуск через Docker Compose

Перед запуском через docker контейнер проверьте, что в файле `appsettings.json` проекта `Api` указана следующая строка подключения: 

`"DefaultConnection": "Host=db;Port=5432;Database=ZipDB;Username=postgres;Password=1234"`

Если Вы собираетесь запустить приложение без docker, то следует изменить `Host=db` на `Host=localhost`:

`"DefaultConnection": "Host=localhost;Port=5432;Database=ZipDB;Username=postgres;Password=1234"`

1. Первый запуск
`docker-compose up --build`

2. Последующие запуски
`docker-compose up`

3. Отключение сервера
`docker-compose down`

### Endpoints

**GET** `/File/files`

Возвращает список всех доступных файлов.

**POST** `/Files/archive`

Создает архив из указанных файлов и возвращает id задачи. Принимает `string[]` параметр

Пример:
```
http://localhost:5216/File/archive
Content-Type: application/json

["document1.pdf", "image.jpg", "data.txt"]
```

**GET** `/File/status/{id}`

Проверяет статус создания архива. `id` параметр представляет собой `Guid`

**GET** `/File/download/{id}`

Скачивает готовый архив по его идентификатору. `id` параметр представляет собой `Guid`

### Тестовые данные

Данные для архивирования находятся в папке `Data`, расположенной в проекте `InMemory`. Для добавления своих данных следует их поместить туда же, затем нажать на них правой кнопкой мыши, выбрать тип `Content` и `Copy if newer`. После этого следует пересобрать контейнер, и файлы будут доступны для архивирования.

### Порты по умолчанию

Server: 8080

PostgreSQL: 5432

## Запуск консольной утилит

Для использования консольной утилиты не забудьте запустить сервер. Если сервер запущен НЕ через docker контейнер, то следует поменять порт в следующей строке:

`_httpClient.BaseAddress = new Uri("http://localhost:8080");`

Расположение строки: `ArchiveClient\Services\ArchiveService.cs` в методе `ArchiveService`

Утилита находится в папке `ArchiveClient` в zip-архиве.

Запустите консольное приложение через IDE, либо через терминал:

`dotnet run`

Пример: 

```
PS C:\Users\Grigoriy.DESKTOP-N3RCPAE\RiderProjects\ArchiveClient> cd ArchiveClient
PS C:\Users\Grigoriy.DESKTOP-N3RCPAE\RiderProjects\ArchiveClient\ArchiveClient> dotnet run

Client was started.
Press <Enter> to exit...
-h to see commands

```

Чтобы просмотреть список доступных команд используете `-h`:
```
> -h

Description:

Usage:
  ArchiveClient [command] [options]

Options:
  --version       Show version information
  -?, -h, --help  Show help and usage information

Commands:
  list                    Get a list of available files.
  create-archive <files>  Create archive from files
  status <id>             Check archive status
  download <id>           Download archive
  auto-archive <files>    Create, wait and download archive automatically

```

### Команда `list`

Возвращает список доступных файлов на сервере

```
> list
article1.pdf Mendeleev.txt Orlov_CV.pdf philosophy.pdf puppy.jpg
```

### Команда `create-archive <files>`

Создает архив на основе выбранных файлов. Требуется указать названия файлов в качестве параметра:

```
> create-archive article1.pdf 
Create archive task is started, id: "0dc1de89-7038-43f9-8423-6aaee3e8a0dc"

> create-archive article1.pdf Mendeleev.txt
Create archive task is started, id: "0f681dc0-e19a-403e-b0cb-1952aa7c5afe"
```

### Команда `status <id>`

Проверяет статус готовности архива. Требуется указать `id` задачи в качестве параметра:

```
> status 0f681dc0-e19a-403e-b0cb-1952aa7c5afe
Archive has been created.
```

### Команда `download <id>`

Скачивает готовый архив. Требуется указать `id` задачи в качестве параметра:

```
> download 0f681dc0-e19a-403e-b0cb-1952aa7c5afe 
Archive downloaded to directory Archives
```

### Команда `auto-archive <files>`

Автоматически выполняет создание архива, проверку статуса готовности и скачивание. Требуется указать `id` задачи в качестве параметра:

```
> auto-archive Mendeleev.txt Orlov_CV.pdf
Waiting for archive to be ready...
Current status 3aa28eb9-b8a4-43f3-96e2-5f348765b060: Completed
Downloading archive 3aa28eb9-b8a4-43f3-96e2-5f348765b060
Archive 3aa28eb9-b8a4-43f3-96e2-5f348765b060 downloaded successfully to directory Archives!
```

Также имеется возможность регулирования частоты проверки статуса готовности. Для этого используйте флаг `-d` или `--delay`, который устанавливает значение времени между проверками в миллисекундах:

```> 
> auto-archive philosophy.pdf puppy.jpg -d 100
Waiting for archive to be ready...
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: InProgress
Current status 325dae94-bb5d-4b67-8634-7ddc573b91a1: Completed
Downloading archive 325dae94-bb5d-4b67-8634-7ddc573b91a1
Archive 325dae94-bb5d-4b67-8634-7ddc573b91a1 downloaded successfully to directory Archives!
```

### Куда скачиваются архивы?

В папку `Archives` проекта `ArchiveClient`