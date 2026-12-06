# FinTrack - Система за управление на лични финанси

* **Факултетен номер:** 2401261009>
* **Име на студента:** Стефан Бакалов
* **Име на проекта:** FinTrack

## Описание на проекта

FinTrack е уеб приложение за управление на личното финансово състояние. То обединява банкови сметки, инвестиции, физически активи, пасиви (задължения) и транзакции в едно общо табло (dashboard), което изчислява нетната стойност (Net Worth) в реално време. Приложението разполага с AI финансов съветник (Gemini API) и актуализация на цените на акции и криптовалути на живо.

## Използвани технологии

* **Бекенд (Backend):** C# / .NET 9, ASP.NET Core MVC
* **База данни:** PostgreSQL, Entity Framework Core
* **Фронтенд (Frontend):** HTML, CSS, JavaScript, Bootstrap 5, Select2
* **Външни API интерфейси:** Google Gemini, CoinGecko, Finnhub, ExchangeRate-API

## Инсталация и стартиране

1. **Предварителни изисквания:** .NET 9 SDK, PostgreSQL, Git.
2. **Настройка на базата данни:** Създайте база данни и потребител в PostgreSQL:
```sql
CREATE ROLE fintrack_app LOGIN PASSWORD 'P@ssword1111';
CREATE DATABASE fintrack OWNER fintrack_app;

```
