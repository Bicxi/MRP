# Media Ratings Platform (MRP): Intermediate Submission

REST server in C# (HttpListener) with PostgreSQL in Docker

GitHub: https://github.com/Bicxi/MRP

## Requirements
- .NET SDK (net11.0)
- Docker Desktop (must be running)

## How to start

1. Start the database:
1. 
   Run this in the project root (MRP)

       docker compose up -d

   On the first start Docker runs init.sql and creates the tables (users, media, sessions)
   Database: `localhost:5432`, db `mrp`, user `postgres`, password `mysecretpassword`

2. Start the server (from MRP):

       dotnet run --project FHTW.Swen1.MRP

   The server runs on http://localhost:8080

3. Run the tests:

       dotnet test

Stop the database with `docker compose stop`
Reset the database (deletes all data and runs init.sql again) with `docker compose down -v` and then `docker compose up -d`

## Testing the endpoints

**Postman:** open Postman, click *Import* and select the folder `postman/collections/MRP - Intermediate Submission`
The variable `baseUrl` is `http://localhost:8080`
The login request saves the token automatically

## Endpoints (intermediate submission)

| Method | Path | Description |
|---|---|---|
| GET | /version | Server version |
| POST | /api/users/register | Register a user |
| POST | /api/users/login | Login, returns a token |
| GET | /api/users/{id}/profile | Get a user |
| DELETE | /api/users/{id}/profile | Delete your own user |
| POST | /api/media | Create a media entry |
| GET | /api/media | Get all media entries |
| GET | /api/media/{id} | Get one media entry |
| PUT | /api/media/{id} | Update your own media entry |
| DELETE | /api/media/{id} | Delete your own media entry |

Protected endpoints need the header `Authorization: Bearer <token>`