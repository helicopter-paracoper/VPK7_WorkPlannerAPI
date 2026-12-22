# Work Planner Room

Оценка продолжительности отделки одной комнаты для мастера и заказчика. Площадь потолка, площадь стен без проёмов и площадь пола вводятся независимо. Время зависит от операции и материала.

## Маршруты

Базовый путь — /api/v1/workplan. Обмен в JSON.

| Метод | Путь | Назначение |
|---|---|---|
| GET | /norms | Все 10 сочетаний |
| GET | /norms/{surface} | Выборка по ceiling, walls или floor. 404 для неизвестной поверхности |
| POST | /calculate | Время по каждой поверхности и итоги комнаты |

Укажите от одной до трёх поверхностей в полях ceiling, walls, floor. Площадь area от 0,01 до 10 000 м², workType и material обязательны для выбранной поверхности. Допустимые значения возвращает справочник. bufferPercent — целое число 0–50, по умолчанию 0. includeCost включает ориентировочные ставки по работе, для обоев ставка отсутствует. Умножьте площадь на минуты за м² и округлите вверх по каждой строке. Резерв времени округляется вверх один раз на всю комнату. Один день равен 480 минутам.

## Пример POST /api/v1/workplan/calculate

```json
{
  "walls": {
    "area": 36,
    "workType": "wallpapering",
    "material": "nonwoven"
  }
}
```

Ожидаемый ответ 200

```json
{
  "items": [
    {
      "surface": "walls",
      "area": 36,
      "workType": "wallpapering",
      "material": "nonwoven",
      "minutesPerM2": 20,
      "minutes": 720,
      "laborCost": null
    }
  ],
  "baseMinutes": 720,
  "bufferMinutes": 0,
  "totalMinutes": 720,
  "totalHours": 12,
  "workingDays": 2,
  "estimatedLaborCost": null,
  "priceAvailable": null
}
```

При неверном диапазоне сервер возвращает 400 и объект с полем errors. Неизвестная норма в POST даёт 400 с полем message. Ошибка поиска отдельной записи GET даёт 404.

## Интеграция

GET /api/v1/room/norms объединяет два справочника. POST /api/v1/room/calculate принимает [пример запроса](examples/room.json) и возвращает [план и закупку](examples/expected-room.json). Сначала формируются строки времени, затем площади группируются по материалу и округляются покупки. Сервис вызывает Material Calculator через GET /api/v1/materials/norms и POST /api/v1/materials/calculate.

При отказе второго API общие маршруты возвращают 503. Базовые маршруты доступны отдельно. По умолчанию includeEstimate равен false. При true заданный EstimateUrl используется для POST /api/v1/Estimate/calculate. Сопоставления EstimateIds задаются отдельно от локальных кодов. При неполной смете totalRub равен null. Поля includeCost базовых методов используют местные учебные цены.

## Устройство и запуск

C#, ASP.NET Core Web API, .NET 10, Swashbuckle.AspNetCore 6.6.2. Контроллеры в Controllers, вычисления в Services, модели в Models и Contracts. Справочники в памяти, база данных не требуется. Встроенная форма находится в wwwroot.

1. Установите .NET 10 SDK и откройте терминал в папке с .csproj. Выполните команды ниже.

```text
dotnet restore
dotnet build
dotnet run --urls http://localhost:5042
```

2. Откройте http://localhost:5042/swagger и вызовите базовый POST через Try it out. Спецификация доступна по /swagger/v1/swagger.json.
3. Для общей формы запустите второй API на порту 5041 и откройте корневой адрес первого сервера. Для тестов импортируйте в Postman файл postman/WorkPlanner.postman_collection.json и задайте baseUrl без пути.
4. Для Amvera подключите репозиторий с Dockerfile и amvera.yml в корне. Внутренний порт 8080. Задайте PeerUrl адресом второго API, FrontendOrigin адресом сайта Netlify и EstimateUrl адресом смет или оставьте его пустым. Используйте полные HTTPS-адреса без путей и завершающего слеша. После перезапуска проверьте /swagger и /api/v1/room/norms.
