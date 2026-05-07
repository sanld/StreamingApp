# 🎬 CineStream - Hướng dẫn Setup Hoàn Chỉnh

Tài liệu này hướng dẫn cách setup **API** và **Web MVC** của CineStream.

---

## 📦 Cấu trúc Project

```
StreamingApp/
│
├── src/
│   │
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
│   │   ├── Mappings/
│   │   │   └── MappingProfile.cs
│   │   └── StreamingApp.Application.csproj
│   │
│   ├── StreamingApp.Infrastructure/
│   │   ├── Data/
│   │   │   └── ApplicationDbContext.cs
│   │   ├── Repositories/
│   │   │   └── MovieRepository.cs
│   │   ├── Migrations/
│   │   │   └── InitialCreate.cs
│   │   └── StreamingApp.Infrastructure.csproj
│   │
│   ├── StreamingApp.API/           ← REST API (.NET 9)
│   │   ├── Controllers/
│   │   │   └── MoviesController.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── StreamingApp.API.csproj
│   │
│   └── StreamingApp.Web/           ← Web MVC (.NET 9)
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
│       ├── appsettings.json
│       └── StreamingApp.Web.csproj
│
├── docker-compose.yml
└── README.md
```

---

## 🚀 Setup Bước-Bước

### **BƯỚC 1: Chuẩn bị**

**Yêu cầu:**
- .NET 9 SDK: https://dotnet.microsoft.com/download
- Visual Studio 2022 hoặc VS Code
- Docker Desktop: https://www.docker.com/products/docker-desktop
- Git

**Kiểm tra cài đặt:**
```bash
dotnet --version          # Phải >= 9.0.0
docker --version          # Phải >= 24.0
```

---

### **BƯỚC 2: Clone/Tạo Project**

Nếu từ scratch:
```bash
# Tạo solution
dotnet new globaljson --roll-forward latestFeature --sdk-version 9.0.0

# Tạo các projects
dotnet new classlib -n StreamingApp.Domain
dotnet new classlib -n StreamingApp.Application
dotnet new classlib -n StreamingApp.Infrastructure
dotnet new web -n StreamingApp.API
dotnet new web -n StreamingApp.Web

# Tạo solution
dotnet new sln -n StreamingApp
dotnet sln StreamingApp.sln add src/StreamingApp.Domain/StreamingApp.Domain.csproj
dotnet sln StreamingApp.sln add src/StreamingApp.Application/StreamingApp.Application.csproj
dotnet sln StreamingApp.sln add src/StreamingApp.Infrastructure/StreamingApp.Infrastructure.csproj
dotnet sln StreamingApp.sln add src/StreamingApp.API/StreamingApp.API.csproj
dotnet sln StreamingApp.sln add src/StreamingApp.Web/StreamingApp.Web.csproj
```

Hoặc copy các file đã chuẩn bị.

---

### **BƯỚC 3: Khởi động Database**

```bash
# Đảm bảo bạn ở thư mục gốc (nơi docker-compose.yml)
docker-compose up -d

# Kiểm tra SQL Server chạy
docker ps

# Xem logs
docker logs streaming-app-mssql
```

**Kết nối cơ sở dữ liệu:**
- Server: localhost,1433
- Database: StreamingAppDb
- User: sa
- Password: Your@SecurePassword123

---

### **BƯỚC 4: Restore Dependencies**

```bash
# Từ thư mục gốc
dotnet restore
```

---

### **BƯỚC 5: Chạy Database Migrations**

```bash
# Đi tới API project
cd src/StreamingApp.API

# Chạy migration (tự động tạo bảng Movies)
dotnet ef database update --project ../StreamingApp.Infrastructure

# Kiểm tra database
# Mở SQL Server Management Studio hoặc Azure Data Studio
# Server: localhost,1433
# Database: StreamingAppDb
# Bảng Movies đã được tạo
```

---

### **BƯỚC 6: Chạy API**

**Terminal 1:**
```bash
cd src/StreamingApp.API
dotnet run
```

API sẽ chạy tại:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger**: http://localhost:5000/swagger

---

### **BƯỚC 7: Chạy Web MVC**

**Terminal 2 (mới):**
```bash
cd src/StreamingApp.Web
dotnet run
```

Web sẽ chạy tại:
- **HTTP**: http://localhost:5002
- **HTTPS**: https://localhost:5003

---

## 🌐 Truy cập Ứng dụng

### API (REST)
```
http://localhost:5000/swagger
http://localhost:5000/api/movies
```

### Web MVC
```
http://localhost:5002
http://localhost:5002/Movies
```

---

## 🎬 Sử dụng Web MVC

### 1️⃣ **Thêm Phim**
- Click **➕ Thêm phim** trên navbar
- Điền thông tin:
  - **Tiêu đề**: VD: "Avatar 2"
  - **Thể loại**: VD: "Sci-Fi, Action"
  - **Đạo diễn**: VD: "James Cameron"
  - **Năm**: VD: 2022
  - **Diễn viên**: VD: "Sam Worthington, Zoe Saldana"
  - **Thời lượng**: VD: 191 (phút)
  - **URL Poster**: https://example.com/poster.jpg
  - **🎥 URL Video**: ⬇️ **CÓ 3 CÁCH:**

#### **Cách 1: Video từ Máy Tính (Local File)**
```
file:///C:/Videos/avatar2.mp4
file:///D:/Movies/movie.mkv
```

#### **Cách 2: Video từ Server Khác (Same Machine, Different Port)**
```
http://localhost:3000/videos/avatar.mp4
http://192.168.1.100:8080/stream.mp4
```

#### **Cách 3: Video Online (Internet)**
```
https://example.com/videos/avatar2.mp4
https://cdn.streaming.com/movie.mp4
```

### 2️⃣ **Xem Danh Sách Phim**
- Trang chủ hiển thị grid các phim
- Mỗi phim là một card với:
  - 🖼️ Poster
  - 🎬 Tiêu đề
  - 📅 Năm
  - 🎭 Thể loại
  - 3 nút: Xem chi tiết, Sửa, Xóa

### 3️⃣ **Xem Chi Tiết & Video**
- Click **Xem chi tiết** trên card
- Xem đầy đủ thông tin
- Scroll xuống để xem **Video Player**
- Click ▶️ Play để xem phim

### 4️⃣ **Tìm Kiếm Phim**
- Nhập từ khóa vào search bar
- Hỗ trợ tìm: tiêu đề, thể loại, mô tả

### 5️⃣ **Chỉnh Sửa Phim**
- Click **Sửa** trên card
- Cập nhật thông tin
- Click **💾 Lưu thay đổi**

### 6️⃣ **Xóa Phim**
- Click **Xóa** trên card
- Xác nhận xóa
- Phim sẽ bị xóa vĩnh viễn

---

## 🎨 Tùy Chỉnh Giao Diện

Tất cả styling nằm trong `wwwroot/css/site.css`:

### Thay đổi Màu Sắc:
```css
:root {
    --primary-dark: #0a0e27;      /* Màu nền chính */
    --secondary-dark: #1a1f3a;    /* Màu nền phụ */
    --accent-gold: #d4af37;       /* Màu vàng sang trọng */
    --accent-red: #e63946;        /* Màu đỏ nhấn */
    --text-light: #f1f1f1;        /* Chữ sáng */
}
```

### Thay đổi Font:
```css
body {
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}
```

---

## 🐳 Docker Commands

```bash
# Khởi động
docker-compose up -d

# Dừng
docker-compose down

# Xem logs
docker-compose logs -f mssql

# Restart
docker-compose restart

# Xóa volume (xóa database)
docker-compose down -v
```

---

## 🔍 Troubleshooting

### ❌ Lỗi: "Cannot open database 'StreamingAppDb'"
```bash
# Chạy migration lại
cd src/StreamingApp.API
dotnet ef database update --project ../StreamingApp.Infrastructure
```

### ❌ Lỗi: "Port 5000 is already in use"
```bash
# Chạy API ở port khác
dotnet run --urls=http://localhost:5010
```

### ❌ Video không phát
1. Kiểm tra URL có đúng không
2. Nếu local file: đường dẫn file phải tồn tại
3. Nếu online: URL phải public

### ❌ Lỗi SQL Server connection
```bash
# Kiểm tra SQL Server chạy
docker ps

# Restart
docker-compose down
docker-compose up -d

# Chờ 30 giây SQL Server khởi động
```

---

## 📊 API Endpoints (REST)

### Danh sách phim
```
GET /api/movies?pageNumber=1&pageSize=10
```

### Tìm kiếm
```
GET /api/movies/search?keyword=avatar&pageNumber=1&pageSize=10
```

### Chi tiết
```
GET /api/movies/{id}
```

### Tạo
```
POST /api/movies
Content-Type: application/json

{
  "title": "Avatar",
  "description": "...",
  "releaseYear": 2022,
  "videoUrl": "file:///C:/Videos/avatar.mp4"
}
```

### Cập nhật
```
PUT /api/movies/{id}
Content-Type: application/json

{
  "id": "{id}",
  "title": "Avatar (Updated)",
  ...
}
```

### Xóa
```
DELETE /api/movies/{id}
```

---

## 🔐 Production Checklist

- [ ] Thay đổi mật khẩu SQL Server
- [ ] Thêm HTTPS certificate
- [ ] Setup Authentication (JWT)
- [ ] Setup Authorization (Roles)
- [ ] Enable CORS properly
- [ ] Setup logging to file/cloud
- [ ] Validate file uploads
- [ ] Rate limiting
- [ ] Database backups
- [ ] Monitoring & alerts

---

## 📞 Hỗ Trợ

**Tệp tài liệu:**
- `README.md` - Tổng quan
- `README_WEB.md` - Hướng dẫn Web MVC
- `ARCHITECTURE.md` - Chi tiết kiến trúc
- File `.cs` - Mã nguồn chi tiết

**Video URL Examples:**
```
Local:   file:///C:/Videos/movie.mp4
Server:  http://localhost:3000/videos/movie.mp4
Online:  https://cdn.example.com/movie.mp4
```

---

## 🎉 Chúc mừng!

Bạn đã setup thành công CineStream! 

**Các bước tiếp theo:**
1. Thêm vài bộ phim vào hệ thống
2. Customize giao diện theo ý thích
3. Thêm features như: Rating, Comments, Watchlist
4. Deploy lên server

---

**Happy Coding! 🚀🎬**
