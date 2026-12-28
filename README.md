# ISS Location

Shows where the International Space Station is right now, and the path of its last orbit, on a live map.

![Live map with the ISS and its last orbit](docs/iss-map.png)

- **Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core
- **Database:** PostgreSQL
- **Frontend:** Angular 22, Leaflet, Geoapify maps

## How it works

```
ISS API --> Worker (every 10 s) --> PostgreSQL --> REST API --> Angular map
```

The position comes from [Where the ISS at](https://wheretheiss.at/w/developer). If a reading fails or is too old, the error is stored and the worker tries again 10 seconds later.

The browser only talks to our API. Saving each reading is what makes it possible to draw the path.

| Project | Contents |
|---|---|
| `backend/Core` | Entities, interfaces and the tracking service. No external packages |
| `backend/Infrastructure` | EF Core, repositories and the client of the ISS API |
| `backend/API` | Controllers, DTOs and the background worker |
| `backend/Tests` | Unit tests (xUnit) |
| `frontend` | Angular application |

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/iss/current` | Last known position |
| GET | `/api/iss/track?minutes=90` | Path of the last minutes (1 to 1440) |
| GET | `/api/iss/status` | Whether the data is live, and the last error |
| GET | `/api/map/config` | Map settings for the frontend |

## Run it

You need the .NET 10 SDK, Node.js 22.22.3 or later in the 22.x line (or 24.15+), and Docker.

1. Copy `.env.example` to `.env`, set a password, and start the database:

   ```
   docker compose up -d
   ```

2. Save the connection string with the same password:

   ```
   dotnet user-secrets set "ConnectionStrings:IssDb" "Host=localhost;Port=5434;Database=iss_location;Username=iss;Password=YOUR_PASSWORD" --project backend/API
   ```

3. Optional: add a [Geoapify](https://www.geoapify.com/) key. Without it, the map uses OpenStreetMap.

   ```
   dotnet user-secrets set "Geoapify:ApiKey" "YOUR_KEY" --project backend/API
   ```

4. Start the API. It applies the database migrations. Swagger is at http://localhost:5184/swagger

   ```
   dotnet run --project backend/API
   ```

5. In another terminal, start the frontend and open http://localhost:4200

   ```
   cd frontend
   npm install
   npm start
   ```

## Tests

```
dotnet test backend/ISSLocation.sln
cd frontend && npm test
```
