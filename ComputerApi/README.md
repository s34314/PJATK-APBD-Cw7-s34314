# ComputerApi — APBD 2026 Ćwiczenia 7

REST Web API do zarządzania komputerami i komponentami. ASP.NET Core 8 + EF Core Code First + SQL Server.

## Struktura projektu

```
ComputerApi/
├── Controllers/
│   └── PCsController.cs       # Warstwa API / prezentacji
├── Services/
│   ├── IPCService.cs
│   └── PCService.cs           # Warstwa logiki biznesowej
├── Repositories/
│   ├── IPCRepository.cs
│   └── PCRepository.cs        # Dostęp do danych
├── DTOs/
│   └── PCDtos.cs              # DTO przychodzące i wychodzące
├── Models/
│   ├── PC.cs
│   ├── Component.cs
│   ├── PCComponent.cs
│   ├── ComponentManufacturer.cs
│   └── ComponentType.cs       # Encje EF Core
├── Data/
│   └── AppDbContext.cs        # DbContext + konfiguracja + seed
├── Migrations/
│   ├── 20260508000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
├── Program.cs
├── appsettings.json
└── ComputerApi.csproj
```

## Uruchomienie

### 1. Wymagania
- .NET SDK 8.0
- SQL Server (lub LocalDB)

### 2. Konfiguracja bazy danych
W `appsettings.json` dostosuj connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ComputerApiDb;Trusted_Connection=True;"
  }
}
```

### 3. Migracje i seed
```bash
dotnet ef database update
```
Lub (jeśli migracja już istnieje w repo):
```bash
dotnet ef migrations add InitialCreate   # pomijamy — już istnieje
dotnet ef database update
```

### 4. Uruchomienie
```bash
dotnet run
```
API dostępne pod `https://localhost:5001` lub `http://localhost:5000`.  
Swagger UI: `https://localhost:5001/swagger`

---

## Endpointy

| Metoda | Ścieżka                  | Opis                              | Status sukcesu |
|--------|--------------------------|-----------------------------------|----------------|
| GET    | `/api/pcs`               | Lista wszystkich komputerów       | 200 OK         |
| GET    | `/api/pcs/{id}/components` | Komputer z listą komponentów    | 200 OK / 404   |
| POST   | `/api/pcs`               | Dodaj nowy komputer               | 201 Created    |
| PUT    | `/api/pcs/{id}`          | Edytuj dane komputera             | 200 OK / 404   |
| DELETE | `/api/pcs/{id}`          | Usuń komputer                     | 204 No Content / 404 |

### GET /api/pcs
```json
[
  { "id": 1, "name": "Gaming Beast X", "weight": 12.5, "warranty": 36, "createdAt": "2026-05-08T09:00:00", "stock": 5 },
  { "id": 2, "name": "Office Mini Pro", "weight": 4.2, "warranty": 24, "createdAt": "2026-04-15T13:30:00", "stock": 12 }
]
```

### GET /api/pcs/1/components
```json
{
  "id": 1, "name": "Gaming Beast X", "weight": 12.5, "warranty": 36,
  "createdAt": "2026-05-08T09:00:00", "stock": 5,
  "components": [
    {
      "amount": 1,
      "component": {
        "code": "CPU0000001", "name": "Ryzen 7 7800X3D",
        "description": "8-core gaming processor",
        "manufacturer": { "id": 1, "abbreviation": "AMD", "fullName": "Advanced Micro Devices", "foundationDate": "1969-05-01T00:00:00" },
        "type": { "id": 1, "abbreviation": "CPU", "name": "Processor" }
      }
    }
  ]
}
```

### POST /api/pcs — Request Body
```json
{ "name": "Gaming Beast X", "weight": 12.5, "warranty": 36, "createdAt": "2026-05-08T09:00:00", "stock": 5 }
```

### PUT /api/pcs/{id} — Request Body
```json
{ "name": "Gaming Beast X", "weight": 12.5, "warranty": 36, "createdAt": "2026-05-08T09:00:00", "stock": 5 }
```

---

## Architektura

Projekt stosuje podział na warstwy:

- **Controllers** — warstwa API/prezentacji, obsługuje żądania HTTP i zwraca właściwe statusy HTTP
- **Services** — warstwa logiki biznesowej, mapowanie DTO ↔ Model
- **Repositories** — dostęp do bazy danych przez EF Core
- **DTOs** — oddzielne klasy dla danych wejściowych i wyjściowych (nie wystawiane są encje EF Core)
- **Models** — encje EF Core
- **Data** — AppDbContext z konfiguracją relacji i seed data

Wszystkie operacje z bazą danych są **asynchroniczne** (async/await).
