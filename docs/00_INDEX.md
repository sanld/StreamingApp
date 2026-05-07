# 📁 CineStream - Complete File Structure & Description

## 📋 Danh sách tất cả Files (34 Files)

---

## 🎯 **START HERE** - Bắt đầu từ đây

1. **`SETUP_GUIDE.md`** ⭐ **ĐỌCTRƯỚC** - Hướng dẫn setup từ A-Z
2. **`README.md`** - Tổng quan API project
3. **`README_WEB.md`** - Hướng dẫn Web MVC
4. **`ARCHITECTURE.md`** - Chi tiết kiến trúc Clean Architecture

---

## 📁 **BACKEND - API (REST)**

### Program & Configuration
- **`Program.cs`** - Entry point, DI setup cho API
- **`appsettings.json`** - Config database connection cho API

### Domain Layer
- **`Movie.cs`** - Entity phim (Entities folder)
- **`IMovieRepository.cs`** - Repository interface (Interfaces folder)

### Application Layer
- **`MovieDtos.cs`** - Request/Response DTOs
  - `CreateMovieDto` - DTO tạo phim
  - `UpdateMovieDto` - DTO cập nhật phim
  - `MovieDto` - DTO response
  - `PaginatedMovieDto` - DTO pagination
- **`MovieService.cs`** - Business logic service
- **`MovieValidators.cs`** - Input validation (FluentValidation)
- **`MappingProfile.cs`** - AutoMapper configuration

### Infrastructure Layer
- **`ApplicationDbContext.cs`** - Entity Framework DbContext
- **`MovieRepository.cs`** - Data access implementation
- **`InitialCreate.cs`** - Database migration

### API Controller
- **`MoviesController.cs`** - REST API endpoints
  - `GET /api/movies` - Danh sách phim
  - `GET /api/movies/search` - Tìm kiếm
  - `GET /api/movies/{id}` - Chi tiết phim
  - `POST /api/movies` - Tạo phim
  - `PUT /api/movies/{id}` - Cập nhật
  - `DELETE /api/movies/{id}` - Xóa

---

## 🌐 **FRONTEND - Web MVC**

### Program & Configuration
- **`ProgramMVC.cs`** - Entry point, DI setup cho MVC
- **`appsettingsMVC.json`** - Config database connection cho MVC

### MVC Controller
- **`MoviesControllerMVC.cs`** - MVC controller (Controllers folder)
  - `Index()` - Danh sách + tìm kiếm
  - `Details(id)` - Chi tiết phim
  - `Create()` / `Create(dto)` - Thêm phim
  - `Edit(id)` / `Edit(id, dto)` - Chỉnh sửa
  - `Delete(id)` / `DeleteConfirmed(id)` - Xóa

### Views (Razor Pages)
- **`Layout.cshtml`** - Master layout (Shared folder)
- **`Index.cshtml`** - Danh sách phim
- **`Details.cshtml`** - Chi tiết phim + video player
- **`Create.cshtml`** - Form thêm phim
- **`Edit.cshtml`** - Form chỉnh sửa phim
- **`Delete.cshtml`** - Xác nhận xóa

### Styling & JavaScript
- **`site.css`** - Toàn bộ CSS (cinema-themed)
- **`site.js`** - JavaScript utilities

---

## 🐳 **INFRASTRUCTURE**

- **`docker-compose.yml`** - SQL Server 2022 container setup

---

## 📚 **DOCUMENTATION**

- **`README.md`** - API documentation
- **`README_WEB.md`** - Web MVC documentation (10KB)
- **`ARCHITECTURE.md`** - Clean Architecture explanation + hướng dẫn thêm features
- **`SETUP_GUIDE.md`** - Complete setup guide từ A-Z ⭐
- **`StreamingApp.postman_collection.json`** - Postman API collection

---

## 🗂️ **PROJECT STRUCTURE** (Để implement)

```
StreamingApp/
├── src/
│   ├── StreamingApp.Domain/
│   │   ├── Entities/
│   │   │   └── Movie.cs
│   │   └── Interfaces/
│   │       └── IMovieRepository.cs
│   │
│   ├── StreamingApp.Application/
│   │   ├── DTOs/
│   │   │   └── MovieDtos.cs
│   │   ├── Services/
│   │   │   └── MovieService.cs
│   │   ├── Validators/
│   │   │   └── MovieValidators.cs
│   │   └── Mappings/
│   │       └── MappingProfile.cs
│   │
│   ├── StreamingApp.Infrastructure/
│   │   ├── Data/
│   │   │   └── ApplicationDbContext.cs
│   │   ├── Repositories/
│   │   │   └── MovieRepository.cs
│   │   └── Migrations/
│   │       └── InitialCreate.cs
│   │
│   ├── StreamingApp.API/
│   │   ├── Controllers/
│   │   │   └── MoviesController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   └── StreamingApp.Web/
│       ├── Controllers/
│       │   └── MoviesController.cs
│       ├── Views/
│       │   ├── Movies/
│       │   │   ├── Index.cshtml
│       │   │   ├── Details.cshtml
│       │   │   ├── Create.cshtml
│       │   │   ├── Edit.cshtml
│       │   │   └── Delete.cshtml
│       │   └── Shared/
│       │       └── _Layout.cshtml
│       ├── wwwroot/
│       │   ├── css/
│       │   │   └── site.css
│       │   └── js/
│       │       └── site.js
│       ├── Program.cs
│       └── appsettings.json
│
├── docker-compose.yml
└── Documentation files
```

---

## 🎬 **FILE CONTENTS** - Chi tiết từng file

### 1. **Movie.cs** (56 lines)
```csharp
// Domain entity
public class Movie {
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Director { get; set; }
    public int? ReleaseYear { get; set; }
    public decimal? Rating { get; set; }
    public string Genre { get; set; }
    public string Actors { get; set; }
    public int? DurationMinutes { get; set; }
    public string PosterUrl { get; set; }
    public string VideoUrl { get; set; }  // ← QUAN TRỌNG
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

### 2. **MovieDtos.cs** (69 lines)
```csharp
public class CreateMovieDto { /* 10 fields */ }
public class UpdateMovieDto { /* 11 fields */ }
public class MovieDto { /* 12 fields */ }
public class PaginatedMovieDto { /* pagination data */ }
```

### 3. **site.css** (650+ lines)
```css
/* Cinema-themed styling */
- Dark background (#0a0e27)
- Gold accents (#d4af37)
- Grid layout
- Hover animations
- Responsive design
```

### 4. **Index.cshtml** (70+ lines)
```html
<!-- Movies grid, Search bar, Pagination -->
```

### 5. **Create.cshtml** (100+ lines)
```html
<!-- Form với instructions cho Video URL -->
<!-- 3 cách nhập: Local, Server, Online -->
```

---

## ✨ **KEY FEATURES**

### API (REST)
- ✅ CRUD operations
- ✅ Pagination
- ✅ Search/Filter
- ✅ Input validation (FluentValidation)
- ✅ Swagger documentation
- ✅ Async/Await
- ✅ Error handling

### Web MVC
- ✅ Responsive design
- ✅ Cinema-themed UI
- ✅ Grid layout (12 columns)
- ✅ Video player
- ✅ Form validation
- ✅ Dark theme
- ✅ Smooth animations

---

## 🎥 **Video URL Support**

### Cách 1: Local File (Máy tính)
```
file:///C:/Videos/movie.mp4
file:///D:/Films/avatar.mp4
```

### Cách 2: Server cục bộ (Port khác)
```
http://localhost:3000/videos/movie.mp4
http://192.168.1.100:8080/stream.mp4
```

### Cách 3: Online (Internet)
```
https://example.com/movie.mp4
https://cdn.streaming.com/video.mp4
```

---

## 🚀 **QUICK START**

```bash
# 1. Start Database
docker-compose up -d

# 2. Restore
dotnet restore

# 3. Migrate
cd src/StreamingApp.API
dotnet ef database update --project ../StreamingApp.Infrastructure

# 4. Run API (Terminal 1)
dotnet run
# http://localhost:5000/swagger

# 5. Run Web (Terminal 2)
cd src/StreamingApp.Web
dotnet run
# http://localhost:5002
```

---

## 📊 **FILE COUNT & SIZES**

| Layer | Files | Size |
|-------|-------|------|
| Domain | 2 | 1.2 KB |
| Application | 4 | 8.9 KB |
| Infrastructure | 3 | 6.8 KB |
| API | 1 | 4.2 KB |
| **MVC** | **6** | **35.5 KB** |
| Config | 4 | 2.3 KB |
| **Docs** | **4** | **45+ KB** |
| **Total** | **24** | **~104 KB** |

---

## 🔧 **TECHNOLOGIES USED**

- **.NET 9** - Framework
- **C# 13** - Language
- **Entity Framework Core 9** - ORM
- **SQL Server 2022** - Database
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Bootstrap 5** - CSS framework
- **Razor Pages** - MVC views
- **Docker** - Containerization

---

## 📖 **FILE READING ORDER**

1. **SETUP_GUIDE.md** - Setup từ 0
2. **README.md** - API overview
3. **README_WEB.md** - Web overview
4. **ARCHITECTURE.md** - Code structure
5. **Movie.cs** - Main entity
6. **MovieService.cs** - Business logic
7. **MoviesControllerMVC.cs** - Web logic
8. **site.css** - Styling
9. **Index.cshtml** - UI
10. Các file còn lại - Chi tiết

---

## ✅ **CHECKLIST - Trước khi chạy**

- [ ] .NET 9 SDK installed
- [ ] Docker installed
- [ ] All files copied to correct locations
- [ ] docker-compose.yml in root folder
- [ ] appsettings.json connection string correct
- [ ] `dotnet restore` chạy thành công
- [ ] Database migration chạy thành công
- [ ] API chạy ở port 5000
- [ ] Web chạy ở port 5002

---

## 🎯 **NEXT STEPS**

1. Setup theo SETUP_GUIDE.md
2. Test API với Postman (postman_collection.json)
3. Test Web MVC ở localhost:5002
4. Thêm vài phim để test
5. Customize theme/colors ở site.css
6. Thêm features mới (xem ARCHITECTURE.md)

---

## 📞 **SUPPORT**

- Check SETUP_GUIDE.md for common issues
- Read ARCHITECTURE.md for how to extend
- Postman collection for API testing

---

**All files ready to use! Enjoy! 🎬🍿**
