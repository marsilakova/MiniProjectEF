# MiniProjectEF
# Social Network — Mini Project (Entity Framework Core)

Ett konsolbaserat C#-program byggt med **.NET**, **Entity Framework Core** och **SQL Server** för att demonstrera databashantering (Code First), relationer och fullständiga CRUD-operationer.

## 📋 Funktioner (Full CRUD)

Applikationen innehåller en interaktiv konsolmeny med följande funktioner:
- **Read:** Visa alla användare tillsammans med deras profiler, inlägg och grupptillhörigheter (`.Include()`).
- **Create (1:1):** Skapa en ny användare och tillhörande användarprofil.
- **Create (1:N):** Publicera ett nytt inlägg kopplat till en befintlig användare.
- **Create (N:M):** Lägga till en användare i en eller flera grupper.
- **Update:** Uppdatera staden i en användares profil.
- **Delete:** Ta bort en användare (med kaskadradering av profil och inlägg).

## 🗄️ Databasstruktur & Relationer
### ER-Diagram (Tabellstruktur)
![ER-Diagram](diagram.png)
```mermaid
erDiagram
    Users ||--|| UserProfiles : "1:1 (har profil)"
    Users ||--o{ Posts : "1:N (skapar inlägg)"
    Users }o--o{ Groups : "N:M (via UserGroups)"

    Users {
        int Id PK
        string Username
        string Email
    }

    UserProfiles {
        int Id PK
        string Bio
        string City
        int UserId FK
    }

    Posts {
        int Id PK
        string Title
        string Content
        datetime CreatedAt
        int UserId FK
    }

    Groups {
        int Id PK
        string Name
        string Description
    }
    Likes {
        int Id PK
        datetime CreatedAt
        int UserId FK
        int PostId FK
    }

    Subscriptions {
        int Id PK
        datetime SubscribedAt
        int FollowerId FK
        int FollowedUserId FK
    }
```


Databasen (`Lexicon1`) är skapad med **Code First**, **DataAnnotations**, **Fluent API** samt **Data Seeding** (förifyllda testdata) och består av följande tabeller:

1. **Users & UserProfiles (`1:1` — One-to-One)**
   - Varje användare har en unik profil med stad (`City`) och beskrivning (`Bio`).
2. **Users & Posts (`1:N` — One-to-Many)**
   - En användare kan skapa flera inlägg (`Title`, `Content`, `CreatedAt`).
3. **Users & Groups (`N:M` — Many-to-Many)**
   - Flera användare kan vara medlemmar i flera grupper via kopplingstabellen `UserGroups`.

## 🛠️ Tekniker & Paket

- **C# / .NET** (Console Application)
- **Entity Framework Core** (`Microsoft.EntityFrameworkCore`)
- **SQL Server Provider** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **EF Core Tools & Design** (`Add-Migration`, `Update-Database`)

## 🚀 Kom igång (Installation)

1. Klona repositoriet:
   ```bash
   git clone https://github.com
   ```
2. Kontrollera anslutningssträngen (`Connection String`) i `AppDbContext.cs` så att den matchar din lokala SQL Server-instans.
3. Öppna **Package Manager Console** i Visual Studio och kör:
   ```powershell
   Update-Database
   ```
4. Starta applikationen med **`F5`** i Visual Studio.
