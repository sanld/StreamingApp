# 📁 Hướng dẫn Cấu trúc Dự án

## Clean Architecture Layers

### 1️⃣ Domain Layer (StreamingApp.Domain)
**Tác dụng:** Chứa business logic cốt lõi
- **Entities:** Movie.cs - Đại diện cho phim
- **Interfaces:** IMovieRepository - Contract cho data access

✅ **Không phụ thuộc vào:** UI, Database, Frameworks

---

### 2️⃣ Application Layer (StreamingApp.Application)
**Tác dụng:** Orchestrate domain logic, use cases
- **DTOs:** CreateMovieDto, UpdateMovieDto - Transfer objects
- **Services:** MovieService - Business logic orchestration
- **Validators:** Validate input từ client
- **Mappings:** AutoMapper profiles cho DTO ↔ Entity

✅ **Phụ thuộc vào:** Domain layer

---

### 3️⃣ Infrastructure Layer (StreamingApp.Infrastructure)
**Tác dụng:** Implement data access, external services
- **Data/DbContext:** ApplicationDbContext - EF Core context
- **Repositories:** MovieRepository - Data access implementation
- **Migrations:** Database schema changes

✅ **Phụ thuộc vào:** Domain, Application layers

---

### 4️⃣ API Layer (StreamingApp.API)
**Tác dụng:** HTTP endpoints, dependency injection
- **Controllers:** MoviesController - HTTP endpoints
- **Program.cs:** Configuration, DI setup, middleware
- **appsettings.json:** Configuration values

✅ **Phụ thuộc vào:** Tất cả các layers

---

## 🔄 Request Flow

```
Client Request
    ↓
[API Controller] MoviesController.cs
    ↓ (Call)
[Application Service] MovieService.cs
    ↓ (Call)
[Domain Interface] IMovieRepository
    ↓ (Implement)
[Infrastructure] MovieRepository.cs
    ↓
[Database] SQL Server (ApplicationDbContext)
    ↓
[Entity] Movie
    ↓ (Map to DTO)
[Response] MovieDto
    ↓
Client Response
```

---

## 📦 File Organization

```
src/
├── StreamingApp.Domain/
│   ├── Entities/
│   │   └── Movie.cs                    # Business entity
│   └── Interfaces/
│       └── IMovieRepository.cs         # Contract
│
├── StreamingApp.Application/
│   ├── DTOs/
│   │   └── MovieDtos.cs               # Transfer objects
│   ├── Services/
│   │   └── MovieService.cs            # Use cases
│   ├── Validators/
│   │   └── MovieValidators.cs         # Validation rules
│   └── Mappings/
│       └── MappingProfile.cs          # Mapping configs
│
├── StreamingApp.Infrastructure/
│   ├── Data/
│   │   └── ApplicationDbContext.cs    # EF Core context
│   ├── Repositories/
│   │   └── MovieRepository.cs         # Data access
│   └── Migrations/
│       └── InitialCreate.cs           # DB migrations
│
└── StreamingApp.API/
    ├── Controllers/
    │   └── MoviesController.cs        # HTTP endpoints
    ├── Program.cs                     # Entry point
    └── appsettings.json              # Config
```

---

## 🛠️ Thêm Entity Mới (Ví dụ: Genre)

### Bước 1: Tạo Domain Entity
**File:** `Domain/Entities/Genre.cs`
```csharp
namespace StreamingApp.Domain.Entities;

public class Genre
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### Bước 2: Tạo Repository Interface
**File:** `Domain/Interfaces/IGenreRepository.cs`
```csharp
using StreamingApp.Domain.Entities;

namespace StreamingApp.Domain.Interfaces;

public interface IGenreRepository
{
    Task<Genre?> GetByIdAsync(Guid id);
    Task<IEnumerable<Genre>> GetAllAsync();
    Task<Genre> AddAsync(Genre genre);
    Task<Genre> UpdateAsync(Genre genre);
    Task<bool> DeleteAsync(Guid id);
}
```

### Bước 3: Tạo DTOs
**File:** `Application/DTOs/GenreDtos.cs`
```csharp
namespace StreamingApp.Application.DTOs;

public class CreateGenreDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}

public class GenreDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### Bước 4: Update DbContext
**File:** `Infrastructure/Data/ApplicationDbContext.cs`
```csharp
public DbSet<Genre> Genres { get; set; } = null!;

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // ... existing code ...
    
    modelBuilder.Entity<Genre>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
        entity.Property(e => e.Description)
            .HasMaxLength(500);
    });
}
```

### Bước 5: Implement Repository
**File:** `Infrastructure/Repositories/GenreRepository.cs`
```csharp
using Microsoft.EntityFrameworkCore;
using StreamingApp.Domain.Entities;
using StreamingApp.Domain.Interfaces;

namespace StreamingApp.Infrastructure.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly ApplicationDbContext _context;

    public GenreRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Genre?> GetByIdAsync(Guid id)
    {
        return await _context.Genres.FindAsync(id);
    }

    public async Task<IEnumerable<Genre>> GetAllAsync()
    {
        return await _context.Genres.OrderBy(g => g.Name).ToListAsync();
    }

    public async Task<Genre> AddAsync(Genre genre)
    {
        genre.Id = Guid.NewGuid();
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return genre;
    }

    public async Task<Genre> UpdateAsync(Genre genre)
    {
        _context.Genres.Update(genre);
        await _context.SaveChangesAsync();
        return genre;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var genre = await _context.Genres.FindAsync(id);
        if (genre == null) return false;
        
        _context.Genres.Remove(genre);
        await _context.SaveChangesAsync();
        return true;
    }
}
```

### Bước 6: Tạo Service
**File:** `Application/Services/GenreService.cs`
```csharp
using AutoMapper;
using StreamingApp.Application.DTOs;
using StreamingApp.Domain.Entities;
using StreamingApp.Domain.Interfaces;

namespace StreamingApp.Application.Services;

public interface IGenreService
{
    Task<GenreDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<GenreDto>> GetAllAsync();
    Task<GenreDto> CreateAsync(CreateGenreDto createDto);
    Task<GenreDto> UpdateAsync(Guid id, CreateGenreDto updateDto);
    Task<bool> DeleteAsync(Guid id);
}

public class GenreService : IGenreService
{
    private readonly IGenreRepository _repository;
    private readonly IMapper _mapper;

    public GenreService(IGenreRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GenreDto?> GetByIdAsync(Guid id)
    {
        var genre = await _repository.GetByIdAsync(id);
        return _mapper.Map<GenreDto>(genre);
    }

    public async Task<IEnumerable<GenreDto>> GetAllAsync()
    {
        var genres = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<GenreDto>>(genres);
    }

    public async Task<GenreDto> CreateAsync(CreateGenreDto createDto)
    {
        var genre = _mapper.Map<Genre>(createDto);
        var created = await _repository.AddAsync(genre);
        return _mapper.Map<GenreDto>(created);
    }

    public async Task<GenreDto> UpdateAsync(Guid id, CreateGenreDto updateDto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) throw new Exception("Genre not found");
        
        var updated = _mapper.Map(updateDto, existing);
        var result = await _repository.UpdateAsync(updated);
        return _mapper.Map<GenreDto>(result);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }
}
```

### Bước 7: Tạo Controller
**File:** `API/Controllers/GenresController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using StreamingApp.Application.DTOs;
using StreamingApp.Application.Services;

namespace StreamingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController : ControllerBase
{
    private readonly IGenreService _genreService;

    public GenresController(IGenreService genreService)
    {
        _genreService = genreService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GenreDto>>> GetAll()
    {
        var genres = await _genreService.GetAllAsync();
        return Ok(genres);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GenreDto>> GetById(Guid id)
    {
        var genre = await _genreService.GetByIdAsync(id);
        if (genre == null)
            return NotFound();
        return Ok(genre);
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> Create([FromBody] CreateGenreDto createDto)
    {
        var genre = await _genreService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = genre.Id }, genre);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GenreDto>> Update(Guid id, [FromBody] CreateGenreDto updateDto)
    {
        var genre = await _genreService.UpdateAsync(id, updateDto);
        return Ok(genre);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _genreService.DeleteAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }
}
```

### Bước 8: Đăng ký DI trong Program.cs
```csharp
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IGenreService, GenreService>();
```

### Bước 9: Update AutoMapper
```csharp
public MappingProfile()
{
    // ... existing mappings ...
    CreateMap<Genre, GenreDto>().ReverseMap();
    CreateMap<CreateGenreDto, Genre>();
}
```

### Bước 10: Tạo Migration
```bash
cd src/StreamingApp.API
dotnet ef migrations add AddGenreEntity --project ../StreamingApp.Infrastructure
dotnet ef database update --project ../StreamingApp.Infrastructure
```

---

## 💡 Best Practices

✅ **Do's:**
- Luôn sử dụng async/await
- Validate input ở Application layer
- Giữ Controllers nhỏ và đơn giản
- Sử dụng DTOs cho request/response
- Log errors và important operations
- Tách business logic ra Service

❌ **Don'ts:**
- Không đặt database logic trong Controllers
- Không expose Domain entities trực tiếp
- Không hardcode configuration values
- Không bỏ qua error handling
- Không tạo circular dependencies

---

## 🔍 Debugging Tips

### 1. Xem SQL queries
```csharp
// Program.cs
.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
           .LogTo(Console.WriteLine) // Log SQL
);
```

### 2. Kiểm tra DI container
```csharp
// Program.cs - trước app.Build()
var sp = builder.Services.BuildServiceProvider();
var movieService = sp.GetRequiredService<IMovieService>();
```

### 3. Unit test example
```csharp
[Fact]
public async Task GetMovieById_ShouldReturnMovie()
{
    // Arrange
    var movieId = Guid.NewGuid();
    var movie = new Movie { Id = movieId, Title = "Test" };
    _mockRepository.Setup(r => r.GetByIdAsync(movieId))
        .ReturnsAsync(movie);

    // Act
    var result = await _movieService.GetMovieByIdAsync(movieId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Test", result.Title);
}
```

---

**🚀 Bạn đã có một Clean Architecture hoàn chỉnh!**
