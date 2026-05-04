# Film katalógus — felhasználói útmutató

## Áttekintés

A rendszer négy futtatható komponensből és egy MongoDB példányból áll:

| Komponens | Leírás | Alapértelmezett URL (docker compose) |
|-----------|--------|--------------------------------------|
| **frontend** | Angular 21 UI — film lista (lapozás), film részletek, új értékelés | http://localhost:4200 |
| **movie-service** | Filmek REST API (CRUD, keresés, lapozás) | http://localhost:5001 |
| **review-service** | Értékelések REST API (CRUD, `movieId` szerinti lista) | http://localhost:5002 |
| **mcp-server** | MCP szerver (HTTP: `/mcp` — kliensnek; böngésző: http://localhost:5003/) | http://localhost:5003 |
| **mongo** | MongoDB 8 | localhost:27017 |

## Indítás Dockerrel

A repó gyökerében:

```bash
docker compose up --build
```

Várj meg minden szolgáltatás indulását, majd nyisd meg a böngészőben: http://localhost:4200

### Demo filmek (36 db)

Az első induláskor, ha a **movies** gyűjtemény **üres**, a **movie-service** automatikusan feltölt **36** klasszikus / ismert filmet (lásd `services/movie-service/Data/MovieSeed.cs`). Ha már van adat a MongoDB-ben (pl. korábbi smoke teszt), a seed **nem** fut újra.

Teljesen friss adatbázishoz: `docker compose down -v` (törli a volume-ot), majd `docker compose up --build`. A seed kikapcsolható: `SeedMovies__Enabled=false` környezeti változó a movie-service konténeren.

## Frontend funkciók

1. **Filmek listája** (`/movies`)
   - Lapozás: *Előző* / *Következő*.
   - Keresés: cím részstring (kis- és nagybetűt nem különbözteti meg a backend).
2. **Film részletei** (`/movies/{id}`)
   - Megjelenik a leírás és metaadatok.
   - **Értékelések** listája.
   - **Új értékelés** űrlap: név, 1–5 csillag, szöveg, *Küldés*.

> Ha a lista üres, először hozz létre filmeket a **movie-service** API-val (lásd `services/movie-service/movie-service.http`), vagy futtasd a `scripts/smoke-test.sh` scriptet.

## REST API gyors teszt

A `.http` fájlok a VS Code / JetBrains HTTP klienssel futtathatók:

- `services/movie-service/movie-service.http`
- `services/review-service/review-service.http`

Példa (curl): film létrehozása

```bash
curl -s -X POST http://localhost:5001/movies \
  -H 'Content-Type: application/json' \
  -d '{"title":"Mátrix","year":1999,"genre":"Sci-Fi","director":"Wachowski","description":"…","posterUrl":null}'
```

## MCP szerver

### HTTP (docker / integráció)

- Böngészőben nyisd: **http://localhost:5003** — rövid leírás és linkek (a gyökér `/` nem hiba).
- MCP kliensnek a végpont: **`http://localhost:5003/mcp`** (stateless HTTP transport). **Ne** várd, hogy a böngésző „oldalként” betöltse — ez protokoll, nem HTML.
- További magyarázat böngészőben: http://localhost:5003/mcp/info

A compose stackben a szerver a **movie-service** és **review-service** belső címeit használja (`MovieService__BaseUrl`, `ReviewService__BaseUrl`).

### stdio (pl. Cursor helyi gépen)

Ha a szervert lokálisan futtatod:

```bash
cd services/mcp-server
dotnet run -- --stdio
```

Állítsd az `appsettings.Development.json` (vagy környezeti változók) szerint a `MovieService:BaseUrl` és `ReviewService:BaseUrl` értékeket (pl. `http://localhost:5001` és `http://localhost:5002`).

### Elérhető toolok

| Tool | Leírás |
|------|--------|
| `search_movies` | Filmek listája opcionális címkereséssel és lapozással |
| `get_movie_details` | Egy film ObjectId alapján |
| `list_reviews` | Összes értékelés adott `movieId`-hoz |
| `add_review` | Új értékelés létrehozása |

### Cursor MCP példa (`mcp.json`)

A Cursor MCP konfigurációjában például stdio-val:

```json
{
  "mcpServers": {
    "movie-catalog": {
      "command": "dotnet",
      "args": ["run", "--project", "/ABSOLUTE/PATH/TO/tibi/services/mcp-server", "--", "--stdio"],
      "env": {
        "MovieService__BaseUrl": "http://localhost:5001",
        "ReviewService__BaseUrl": "http://localhost:5002"
      }
    }
  }
}
```

HTTP MCP kliens esetén a kliens dokumentációja szerint add meg a `http://localhost:5003/mcp` címet.

## Smoke teszt (API)

Compose futása mellett:

```bash
chmod +x scripts/smoke-test.sh
./scripts/smoke-test.sh
```

A script létrehoz egy filmet, lapozással keres, értékelést küld, majd kilistázza az értékeléseket. Az MCP tool hívását a fenti klienskonfiggal érdemes kipróbálni (`search_movies`).

## CI és image-ek

A `main` ágra push után a GitHub Actions felépíti és feltölti a négy image-et a **ghcr.io** registry-be (`tibi-movie-service`, `tibi-review-service`, `tibi-mcp-server`, `tibi-frontend`). A pontos név: `ghcr.io/<github-felhasználó-nagybetűk-nélkül>/<image>:latest`.

## Hibaelhárítás

- **Üres film lista**: hozz létre adatot a movie API-n keresztül.
- **CORS hiba**: a backend a `localhost:4200` és a compose-beli `frontend:80` felé engedélyezett; más origin esetén bővítsd a `Program.cs` CORS beállítást.
- **MongoDB kapcsolat**: ellenőrizd a `MongoDb__ConnectionString` / `MongoDb__DatabaseName` környezeti változókat a compose fájlban.
