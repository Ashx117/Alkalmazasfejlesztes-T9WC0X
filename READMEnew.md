# Film katalógus (négyes osztályzat)

Monorepo: **Angular 21** frontend, két **ASP.NET 10** microservice (**movie-service**, **review-service**), **MCP szerver**, **MongoDB 8**.

## Gyors indítás

```bash
docker compose up --build
```

- Frontend: http://localhost:4200  
- Movie API: http://localhost:5001  
- Review API: http://localhost:5002  
- MCP szerver (böngésző: infó): http://localhost:5003 — MCP kliens URL: `http://localhost:5003/mcp`  

Részletes útmutató: [docs/user-guide.md](docs/user-guide.md).

## Lokális fejlesztés (Docker nélkül)

1. Indíts MongoDB 8-at (pl. `docker run -p 27017:27017 mongo:8`).
2. `services/movie-service` és `services/review-service` — `dotnet run`, connection string az `appsettings.Development.json`-ban.
3. `services/mcp-server` — állítsd a `MovieService:BaseUrl` és `ReviewService:BaseUrl` értékeket.
4. `frontend` — `npm install` majd `npm start`.

## CI

GitHub Actions: build, teszt, `main` ágon Docker image push **ghcr.io**-ra (lásd `.github/workflows/ci.yml`).
