# 📚 Quick Reference - CineStream File Summary

## 🎯 Đối tượng: Developers

---

## 📂 **Folder Structure (Để implement)**

```
StreamingApp/
│
├── src/
│   ├── StreamingApp.Domain/
│   │   ├── StreamingApp.Domain.csproj
│   │   ├── Entities/
│   │   │   └── Movie.cs                    ← 49 lines
│   │   └── Interfaces/
│   │       └── IMovieRepository.cs         ← 13 lines
│   │
│   ├── StreamingApp.Application/
│   │   ├── StreamingApp.Application.csproj
│   │   ├── DTOs/
│   │   │   └── MovieDtos.cs                ← 69 lines
│   │   ├── Services/
│   │   │   └── MovieService.cs             ← 105 lines
│   │   ├── Validators/
│   │   │   └── MovieValidators.cs          ← 46 lines
│   │   └── Mappings/
│   │       └── MappingProfile.cs           ← 10 lines
│   │
│   ├── StreamingApp.Infrastructure/
│   │   ├── StreamingApp.Infrastructure.csproj
│   │   ├── Data/
│   │   │   └── ApplicationDbContext.cs     ← 69 lines
│   │   ├── Repositories/
│   │   │   └── MovieRepository.cs          ← 70 lines
│   │   └── Migrations/
│   │       └── InitialCreate.cs            ← 46 lines
│   │
│   ├── StreamingApp.API/
│   │   ├── StreamingApp.API.csproj
│   │   ├── Controllers/
│   │   │   └── MoviesController.cs         ← 145 lines (REST API)
│   │   ├── Program.cs                      ← 36 lines
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│   │
│   └── StreamingApp.Web/
│       ├── StreamingApp.Web.csproj
│       ├── Controllers/
│       │   └── MoviesController.cs         ← 165 lines (MVC)
│       ├── Views/
│       │   ├── Movies/
│       │   │   ├── Index.cshtml            ← 72 lines
│       │   │   ├── Details.cshtml          ← 89 lines
│       │   │   ├── Create.cshtml           ← 108 lines
│       │   │   ├── Edit.cshtml             ← 105 lines
│       │   │   └── Delete.cshtml           ← 57 lines
│       │   └── Shared/
│       │       └── _Layout.cshtml          ← 44 lines
│       ├── wwwroot/
│       │   ├── css/
│       │   │   └── site.css                ← 650+ lines
│       │   ├── js/
│       │   │   └── site.js                 ← 240+ lines
│       │   └── lib/
│       │       └── (Bootstrap, jQuery)
│       ├── Program.cs                      ← 42 lines
│       ├── appsettings.json
│       └── appsettings.Development.json
│
├── docker-compose.yml                      ← SQL Server container
├── StreamingApp.sln                        ← Solution file
│
└── Documentation/
    ├── README.md                           ← API overview
    ├── README_WEB.md                       ← Web MVC guide
    ├── SETUP_GUIDE.md                      ← Full setup instructions ⭐
    ├── ARCHITECTURE.md                     ← Clean Architecture details
    ├── VIDEO_STREAMING_GUIDE.md            ← Video hosting guide
    └── 00_INDEX.md                         ← This file index
```

---

## 🚀 **Quick Start (5 steps)**

```bash
# 1. Start Database
docker-compose up -d

# 2. Restore packages
dotnet restore

# 3. Apply migrations
cd src/StreamingApp.API
dotnet ef database update --project ../StreamingApp.Infrastructure

# 4. Run API (Terminal 1)
dotnet run
# → http://localhost:5000/swagger

# 5. Run Web (Terminal 2)
cd ../StreamingApp.Web
dotnet run
# → http://localhost:5002
```

---

## 📋 **File Reference by Purpose**

### **Entity & Data Model**
| File | Purpose | Key Classes |
|------|---------|------------|
| Movie.cs | Domain entity | Movie (11 properties) |
| MovieDtos.cs | Request/Response | CreateMovieDto, UpdateMovieDto, MovieDto, PaginatedMovieDto |
| ApplicationDbContext.cs | EF Core DbContext | DbSet<Movie>, OnModelCreating() |

### **Business Logic**
| File | Purpose | Key Methods |
|------|---------|------------|
| IMovieRepository.cs | Repository contract | GetByIdAsync(), GetAllAsync(), SearchAsync(), AddAsync(), UpdateAsync(), DeleteAsync() |
| MovieRepository.cs | Implementation | All above + SQL queries |
| MovieService.cs | Business logic | GetMovieByIdAsync(), GetAllMoviesAsync(), SearchMoviesAsync(), CreateMovieAsync(), UpdateMovieAsync(), DeleteMovieAsync() |
| MovieValidators.cs | Input validation | CreateMovieDtoValidator, UpdateMovieDtoValidator |

### **Web Layer (MVC)**
| File | Purpose | Key Actions |
|------|---------|------------|
| MoviesControllerMVC.cs | HTTP endpoints | Index(), Details(), Create(), Edit(), Delete() |
| Index.cshtml | Movies list UI | Grid, search, pagination |
| Details.cshtml | Movie page | Video player, metadata |
| Create.cshtml | Add form | Form fields + video URL guide |
| Edit.cshtml | Edit form | Pre-filled form |
| Delete.cshtml | Confirm delete | Warning message |

### **API Layer (REST)**
| File | Purpose | Endpoints |
|------|---------|-----------|
| MoviesController.cs (API) | REST endpoints | GET/POST/PUT/DELETE /api/movies |

### **Configuration & Setup**
| File | Purpose | Contains |
|------|---------|----------|
| Program.cs | DI + Middleware | Services, logging, routes |
| ProgramMVC.cs | MVC DI + Middleware | Session, validation, routes |
| appsettings.json | Database connection | Connection string, logging |
| docker-compose.yml | SQL Server setup | Container config, credentials |

### **Styling & Frontend**
| File | Purpose | Size |
|------|---------|------|
| site.css | Cinema-themed styles | 650+ lines, dark mode |
| site.js | JavaScript utilities | 240+ lines, validation, helpers |
| _Layout.cshtml | Master layout | Navbar, alerts, scripts |

---

## 🎯 **Which File to Edit for...**

### Adding a New Movie Field
1. **Movie.cs** - Add property
2. **MovieDtos.cs** - Add DTO properties
3. **ApplicationDbContext.cs** - Update modelBuilder
4. **Create new Migration** - Run `dotnet ef migrations add ...`

### Changing Movie Validation
→ **MovieValidators.cs** - Update validation rules

### Modifying API Response
→ **MovieService.cs** - Change return logic
→ **MoviesController.cs** (API) - Add response formatting

### Changing Web UI
→ **site.css** - Colors, layout
→ **Index.cshtml** - Grid structure
→ **Details.cshtml** - Video player, metadata display

### Adding New API Endpoint
→ **MoviesController.cs** (API) - Add new action + HTTP method

### Enabling/Disabling Features
→ **Program.cs** or **ProgramMVC.cs** - Add/remove services in DI

---

## 🔑 **Key Components to Know**

### Entity → DTO Flow
```
Movie (Entity)
    ↓ [AutoMapper]
MovieDto (Response)
    ↓ [JSON Serialization]
JSON Response → Client
```

### Request → Service → Repository Flow
```
HTTP Request
    ↓
Controller.Action()
    ↓
IMovieService (interface)
    ↓
MovieService (implementation)
    ↓
IMovieRepository (interface)
    ↓
MovieRepository (implementation)
    ↓
ApplicationDbContext
    ↓
SQL Server
```

---

## 📊 **File Statistics**

| Layer | File Count | Total Lines | Purpose |
|-------|-----------|-------------|---------|
| **Domain** | 2 | 62 | Entities, interfaces |
| **Application** | 4 | 230 | DTOs, services, validators |
| **Infrastructure** | 3 | 185 | Database access |
| **API** | 1 | 145 | REST endpoints |
| **Web (MVC)** | 6 | 475 | Controllers, views |
| **CSS/JS** | 2 | 890 | Styling, frontend logic |
| **Config** | 3 | 100 | Setup, database |
| **Documentation** | 5 | 2000+ | Guides, setup |
| **TOTAL** | **27** | **4082** | Full application |

---

## 🔧 **NuGet Packages Required**

```xml
<!-- Entity Framework Core -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />

<!-- Mapping & Validation -->
<PackageReference Include="AutoMapper" Version="13.0.1" />
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="13.0.0" />
<PackageReference Include="FluentValidation" Version="11.9.0" />
<PackageReference Include="FluentValidation.AspNetCore" Version="11.3.0" />

<!-- Documentation -->
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.6" />

<!-- Logging -->
<PackageReference Include="Serilog" Version="3.1.1" />
<PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
```

---

## 🎬 **Database Schema**

```sql
-- Movies Table (Auto-created by EF Core Migration)
CREATE TABLE Movies (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(2000),
    Director NVARCHAR(255),
    ReleaseYear INT,
    Rating DECIMAL(3,1),
    Genre NVARCHAR(255),
    Actors NVARCHAR(1000),
    DurationMinutes INT,
    PosterUrl NVARCHAR(500),
    VideoUrl NVARCHAR(500),           -- ← Your video URL here
    Status NVARCHAR(50) DEFAULT 'Active',
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2
);

-- Indexes
CREATE INDEX IX_Movies_Title ON Movies(Title);
CREATE INDEX IX_Movies_Genre ON Movies(Genre);
CREATE INDEX IX_Movies_Status ON Movies(Status);
```

---

## 🔌 **API Endpoints (Complete List)**

```http
# Get all movies with pagination
GET /api/movies?pageNumber=1&pageSize=10

# Search movies
GET /api/movies/search?keyword=avatar&pageNumber=1&pageSize=10

# Get movie by ID
GET /api/movies/{id}

# Create new movie
POST /api/movies
Content-Type: application/json
{
  "title": "Avengers",
  "description": "...",
  "videoUrl": "file:///C:/Videos/movie.mp4"
}

# Update movie
PUT /api/movies/{id}
Content-Type: application/json
{
  "id": "{id}",
  "title": "Updated Title",
  ...
}

# Delete movie
DELETE /api/movies/{id}
```

---

## 🎨 **MVC Routes**

```
GET  /Movies                    → Index (list)
GET  /Movies/Details/{id}       → Details (single)
GET  /Movies/Create             → Create form
POST /Movies/Create             → Create submit
GET  /Movies/Edit/{id}          → Edit form
POST /Movies/Edit/{id}          → Edit submit
GET  /Movies/Delete/{id}        → Delete confirm
POST /Movies/Delete/{id}        → Delete submit
```

---

## 🛠️ **Development Workflow**

### Adding a Feature

1. **Update Model**
   ```bash
   # Edit Movie.cs
   # Add new property
   ```

2. **Update DTOs**
   ```bash
   # Edit MovieDtos.cs
   # Add to CreateMovieDto, UpdateMovieDto, MovieDto
   ```

3. **Validation**
   ```bash
   # Edit MovieValidators.cs
   # Add RuleFor(...) for new property
   ```

4. **Database**
   ```bash
   cd src/StreamingApp.API
   dotnet ef migrations add AddNewField --project ../StreamingApp.Infrastructure
   dotnet ef database update
   ```

5. **Service Logic**
   ```bash
   # Edit MovieService.cs if needed
   ```

6. **UI Update**
   ```bash
   # Edit Views (Create.cshtml, Edit.cshtml, Details.cshtml)
   ```

7. **Test**
   ```bash
   # Swagger: http://localhost:5000/swagger
   # Web: http://localhost:5002
   ```

---

## 📈 **Scaling from Here**

### Tier 1: Small Features
- [ ] Add rating system
- [ ] Add comments
- [ ] Add watchlist
- [ ] Add user accounts

### Tier 2: Medium Features
- [ ] Add authentication (JWT)
- [ ] Add authorization (roles)
- [ ] Add full-text search
- [ ] Add caching (Redis)

### Tier 3: Enterprise
- [ ] Distributed caching
- [ ] Message queues (RabbitMQ)
- [ ] Microservices architecture
- [ ] Kubernetes deployment

---

## 📚 **Documentation Files**

| File | Read When | Length |
|------|-----------|--------|
| **00_INDEX.md** | Starting point | 5 min |
| **SETUP_GUIDE.md** | Installing | 10 min |
| **README.md** | Understanding API | 5 min |
| **README_WEB.md** | Using Web UI | 8 min |
| **ARCHITECTURE.md** | Learning structure + extending | 15 min |
| **VIDEO_STREAMING_GUIDE.md** | Setting up video hosting | 20 min |

**Total:** ~63 minutes to read everything

---

## 🎓 **Learning Path**

### Week 1: Understand
- [ ] Read 00_INDEX.md
- [ ] Read SETUP_GUIDE.md
- [ ] Read ARCHITECTURE.md
- [ ] Explore the code structure

### Week 2: Hands-On
- [ ] Setup project locally
- [ ] Run API & Web
- [ ] Add 5 test movies
- [ ] Try CRUD operations

### Week 3: Customize
- [ ] Change colors in site.css
- [ ] Add a new field to Movie
- [ ] Update UI for new field
- [ ] Test everything

### Week 4+: Extend
- [ ] Add new features (rating, comments)
- [ ] Add authentication
- [ ] Deploy to cloud

---

**Everything you need is here! 🚀**
