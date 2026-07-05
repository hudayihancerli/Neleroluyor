using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NelerOluyor.Models;
using NelerOluyor.Models.Entities;
using NelerOluyor.Shared.DTOs;
using NLog;
using NLog.Web;

NLog.LogManager.Setup().LoadConfigurationFromAppSettings();
var logger = NLog.LogManager.GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    // NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // 1. Configure EF Core (PostgreSQL)
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                           ?? "Host=127.0.0.1;Port=5432;Database=neleroluyor;Username=postgres;Password=464646";
                           
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    // 2. Configure JSON Localization Store (Singleton)
    builder.Services.AddSingleton<TranslationStore>();
    builder.Services.AddScoped<JsonLocalizer>();

    // 3. Configure CORS (allow frontend)
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        });
    });

    // 4. Configure Authentication & Authorization (JWT)
    var tokenSection = builder.Configuration.GetSection("Token");
    var jwtKey = tokenSection["SecurityKey"] ?? "VerySecretAndLongKeyNelerOluyor123456789";
    var jwtIssuer = tokenSection["Issuer"] ?? "NelerOluyor";
    var jwtAudience = tokenSection["Audience"] ?? "NelerOluyor";
    var jwtExp = int.TryParse(tokenSection["ExpirationMinute"], out var exp) ? exp : 240;

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
        });
builder.Services.AddAuthorization();

// 5. Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Email Service Registration
builder.Services.Configure<NelerOluyor.Backend.Services.SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<NelerOluyor.Backend.Services.IEmailService, NelerOluyor.Backend.Services.EmailService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// 5. Localization Middleware
app.Use(async (context, next) =>
{
    var langHeader = context.Request.Headers.AcceptLanguage.ToString();
    var langCode = langHeader.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
    
    var localizer = context.RequestServices.GetRequiredService<JsonLocalizer>();
    localizer.SetLanguage(langCode);
    
    await next();
});

// ── ENDPOINTS ──

app.MapGet("/", (JsonLocalizer loc) => ResponseHelper.Ok<object>(null, loc["WelcomeMessage"]));

// Auth API
var authGroup = app.MapGroup("/api/auth");

authGroup.MapGet("/generate-username", () => 
{
    var random = new Random();
    return ResponseHelper.Ok($"user_{random.Next(10000, 99999)}", "Username generated.");
});

authGroup.MapPost("/forgot-password", async (ForgotPasswordRequest req, AppDbContext db, NelerOluyor.Backend.Services.IEmailService emailService, JsonLocalizer loc) =>
{
    var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
    if (user == null)
    {
        // Güvenlik gereği her halükarda başarılı dön.
        return ResponseHelper.Ok<object>(null, "Kod gönderildi.");
    }
    
    // Rastgele 6 haneli kod
    var code = new Random().Next(100000, 999999).ToString();
    if (user.Detail != null)
    {
        user.Detail.ResetCode = code;
        user.Detail.ResetCodeExpires = DateTime.UtcNow.AddHours(2);
        await db.SaveChangesAsync();
    }
    
    // Mail gönder
    await emailService.SendPasswordResetEmailAsync(user.Email, user.Username, code);
    
    return ResponseHelper.Ok<object>(null, "Kod gönderildi.");
});

authGroup.MapPost("/reset-password", async (VerifyResetCodeRequest req, AppDbContext db, JsonLocalizer loc) =>
{
    var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Email == req.Email);
    if (user == null || user.Detail?.ResetCode != req.Code || user.Detail?.ResetCodeExpires < DateTime.UtcNow)
    {
        return ResponseHelper.Error(loc["InvalidCode"] ?? "Geçersiz veya süresi dolmuş kod.", 400);
    }
    
    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
    if (user.Detail != null)
    {
        user.Detail.ResetCode = null;
        user.Detail.ResetCodeExpires = null;
    }
    await db.SaveChangesAsync();
    
    return ResponseHelper.Ok<object>(null, "Şifre güncellendi.");
});

authGroup.MapPost("/register", async (RegisterRequest req, AppDbContext db, JsonLocalizer loc) =>
{
    if (await db.Users.AnyAsync(u => u.Username == req.Username))
        return ResponseHelper.Error(loc["UsernameTaken"], 400);
        
    var user = new User
    {
        Id = Guid.NewGuid(),
        Username = req.Username,
        Email = req.Email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
        CreatedAt = DateTime.UtcNow,
        Detail = new UserDetail 
        {
            Id = Guid.NewGuid(),
            AvatarUrl = req.Username.Substring(0, 1).ToUpper()
        }
    };
    db.Users.Add(user);
    await db.SaveChangesAsync();
    
    // In tr.json we might need a key for "RegisterSuccess", but for now hardcoded default or using localizer.
    return ResponseHelper.Ok<object>(null, "Kayıt başarılı.");
});

authGroup.MapPost("/login", async (LoginRequest req, AppDbContext db, JsonLocalizer loc) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.UsernameOrEmail || u.Email == req.UsernameOrEmail);
    if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
    {
        var isEmail = req.UsernameOrEmail.Contains('@');
        var errorMsg = isEmail ? loc["InvalidEmailOrPassword"] : loc["InvalidUsernameOrPassword"];
        return ResponseHelper.Error(errorMsg, 401);
    }
        
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username)
    };
    
    var token = new JwtSecurityToken(
        issuer: jwtIssuer,
        audience: jwtIssuer,
        claims: claims,
        expires: DateTime.UtcNow.AddDays(7),
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), SecurityAlgorithms.HmacSha256)
    );
    
    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
    var authRes = new AuthResponse { Token = tokenString, Username = user.Username };
    
    return ResponseHelper.Ok(authRes, "Giriş başarılı.");
});

// Comments API
var commentsGroup = app.MapGroup("/api/comments");

commentsGroup.MapGet("/", async (string url, string? sort, int? page, int? pageSize, ClaimsPrincipal? userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    Guid? userId = null;
    var nameId = userClaims?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(nameId, out var parsed)) userId = parsed;

    var query = db.Comments
        .Include(c => c.User)
        .Where(c => c.Url == url);
        
    if (sort == "popular")
        query = query.OrderByDescending(c => c.Upvotes - c.Downvotes); // Keep Upvotes/Downvotes fields in DB for sorting if we want, or just sort by CreatedAt. Actually let's just sort by CreatedAt for now to avoid complex queries.
    else
        query = query.OrderByDescending(c => c.CreatedAt);

    int pageNumber = page ?? 1;
    int size = pageSize ?? 10;
    
    // Fetch comments and reactions in one go
    var commentsRaw = await query
        .Skip((pageNumber - 1) * size)
        .Take(size)
        .Select(c => new
        {
            c.Id,
            c.Url,
            c.Content,
            Username = c.User.Username,
            c.CreatedAt,
            Reactions = db.Reactions.Where(r => r.CommentId == c.Id).ToList()
        })
        .ToListAsync();

    var comments = commentsRaw.Select(c => new CommentDto
    {
        Id = c.Id,
        Url = c.Url,
        Content = c.Content,
        Username = c.Username,
        CreatedAt = c.CreatedAt,
        Reactions = c.Reactions
            .GroupBy(r => r.Emoji)
            .Select(g => new ReactionDto
            {
                Emoji = g.Key,
                Count = g.Count(),
                DidIReact = userId.HasValue && g.Any(r => r.UserId == userId.Value)
            })
            .OrderByDescending(r => r.Count)
            .ToList()
    }).ToList();
        
    return ResponseHelper.Ok(comments, "Yorumlar getirildi.");
});

commentsGroup.MapGet("/discover", async (AppDbContext db) =>
{
    var topUrls = await db.Comments
        .GroupBy(c => c.Url)
        .Select(g => new DiscoverDto
        {
            Url = g.Key,
            CommentCount = g.Count(),
            TotalUpvotes = g.Sum(c => c.Upvotes)
        })
        .OrderByDescending(x => x.TotalUpvotes + x.CommentCount)
        .Take(10)
        .ToListAsync();
        
    return ResponseHelper.Ok(topUrls, "Keşfet verileri getirildi.");
});

commentsGroup.MapPost("/", [Authorize] async (CreateCommentRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var userIdStr = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!Guid.TryParse(userIdStr, out var userId)) 
        return ResponseHelper.Error(loc["UserNotFound"] ?? "Unauthorized", 401);
    
    var comment = new Comment
    {
        Id = Guid.NewGuid(),
        Url = req.Url,
        Content = req.Content,
        UserId = userId,
        CreatedAt = DateTime.UtcNow
    };
    
    db.Comments.Add(comment);

    // Detect @mentions
    var mentionedUsernames = System.Text.RegularExpressions.Regex.Matches(req.Content, @"@([a-zA-Z0-9_.]+)")
        .Select(m => m.Groups[1].Value)
        .Distinct()
        .ToList();
        
    if (mentionedUsernames.Any())
    {
        var mentionedUsers = await db.Users.Where(u => mentionedUsernames.Contains(u.Username)).ToListAsync();
        var currentUsername = userClaims.FindFirst(ClaimTypes.Name)?.Value ?? "Birisi";
        
        foreach (var u in mentionedUsers)
        {
            if (u.Id != userId) // Don't notify yourself
            {
                db.Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = u.Id,
                    Type = "Mention",
                    Message = $"{currentUsername} sizi bir yorumda etiketledi.",
                    Url = req.Url
                });
            }
        }
    }

    await db.SaveChangesAsync();
    
    return ResponseHelper.Ok<object>(null, "Yorum eklendi.", 201);
});

commentsGroup.MapPost("/{id:guid}/vote", [Authorize] async (Guid id, VoteRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var comment = await db.Comments.FindAsync(id);
    if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
    
    var existing = await db.Reactions.FirstOrDefaultAsync(r => r.CommentId == id && r.UserId == userId);
    if (existing != null)
    {
        if (existing.Emoji == req.Emoji)
        {
            // Toggle off
            db.Reactions.Remove(existing);
        }
        else
        {
            // Change emoji
            existing.Emoji = req.Emoji;
        }
    }
    else
    {
        db.Reactions.Add(new Reaction
        {
            Id = Guid.NewGuid(),
            CommentId = id,
            UserId = userId,
            Emoji = req.Emoji
        });
    }
    
    await db.SaveChangesAsync();
    return ResponseHelper.Ok<object>(null, "Oy kaydedildi.");
});

commentsGroup.MapPost("/{id:guid}/report", [Authorize] async (Guid id, ReportRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var comment = await db.Comments.FindAsync(id);
    if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
    
    // In a real app we would save this to a Reports table. For now we just return Ok.
    return ResponseHelper.Ok<object>(null, "Raporunuz alındı.");
});

commentsGroup.MapDelete("/{id:guid}", [Authorize] async (Guid id, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var comment = await db.Comments.FindAsync(id);
    if (comment == null) return ResponseHelper.Error("Yorum bulunamadı", 404);
    if (comment.UserId != userId) return ResponseHelper.Error("Yetkisiz işlem", 403);
    
    db.Comments.Remove(comment);
    await db.SaveChangesAsync();
    return ResponseHelper.Ok<object>(null, "Yorum silindi.");
});

// Profile API
var profileGroup = app.MapGroup("/api/profile").RequireAuthorization();

profileGroup.MapGet("/", async (ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var user = await db.Users.Include(u => u.Detail).FirstOrDefaultAsync(u => u.Id == userId);
    
    if (user == null) return ResponseHelper.Error("Kullanıcı bulunamadı", 404);
    
    var dto = new UserProfileDto
    {
        Username = user.Username,
        Email = user.Email,
        AvatarUrl = user.Detail?.AvatarUrl,
        ReceiveNewsletter = user.Detail?.ReceiveNewsletter ?? false,
        ReceiveNotifications = user.Detail?.ReceiveNotifications ?? false
    };
    return ResponseHelper.Ok(dto);
});

profileGroup.MapGet("/mycomments", async (ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var commentsRaw = await db.Comments
        .Where(c => c.UserId == userId)
        .OrderByDescending(c => c.CreatedAt)
        .Select(c => new
        {
            c.Id,
            c.Url,
            c.Content,
            Username = c.User.Username,
            c.CreatedAt,
            Reactions = db.Reactions.Where(r => r.CommentId == c.Id).ToList()
        })
        .ToListAsync();

    var comments = commentsRaw.Select(c => new CommentDto
    {
        Id = c.Id,
        Url = c.Url,
        Content = c.Content,
        Username = c.Username, // It's their own username anyway
        CreatedAt = c.CreatedAt,
        Reactions = c.Reactions
            .GroupBy(r => r.Emoji)
            .Select(g => new ReactionDto
            {
                Emoji = g.Key,
                Count = g.Count(),
                DidIReact = g.Any(r => r.UserId == userId)
            })
            .OrderByDescending(r => r.Count)
            .ToList()
    }).ToList();
        
    return ResponseHelper.Ok(comments, "Yorumlarınız getirildi.");
});

profileGroup.MapPut("/username", async (UpdateUsernameRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    if (string.IsNullOrWhiteSpace(req.NewUsername)) return ResponseHelper.Error("Geçersiz kullanıcı adı", 400);
    
    if (await db.Users.AnyAsync(u => u.Username == req.NewUsername && u.Id != userId))
        return ResponseHelper.Error(loc["UsernameTaken"] ?? "Bu kullanıcı adı zaten alınmış.", 400);
        
    var user = await db.Users.FindAsync(userId);
    if (user == null) return ResponseHelper.Error("User not found", 404);
    
    user.Username = req.NewUsername;
    await db.SaveChangesAsync();
    return ResponseHelper.Ok<object>(null, "Kullanıcı adı güncellendi.");
});

profileGroup.MapPut("/password", async (UpdatePasswordRequest req, ClaimsPrincipal userClaims, AppDbContext db, JsonLocalizer loc) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var user = await db.Users.FindAsync(userId);
    if (user == null) return ResponseHelper.Error("User not found", 404);
    
    if (!BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash))
        return ResponseHelper.Error("Mevcut şifre hatalı.", 400);
        
    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
    await db.SaveChangesAsync();
    return ResponseHelper.Ok<object>(null, "Şifre güncellendi.");
});

profileGroup.MapPut("/avatar", async (UpdateAvatarRequest req, ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var detail = await db.UserDetails.FirstOrDefaultAsync(d => d.UserId == userId);
    if (detail == null)
    {
        detail = new UserDetail { Id = Guid.NewGuid(), UserId = userId };
        db.UserDetails.Add(detail);
    }
    
    detail.AvatarUrl = req.AvatarUrl;
    await db.SaveChangesAsync();
    return ResponseHelper.Ok<object>(null, "Profil resmi güncellendi.");
});

profileGroup.MapDelete("/", async (ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var user = await db.Users.FindAsync(userId);
    if (user != null)
    {
        db.Users.Remove(user);
        await db.SaveChangesAsync();
    }
    return ResponseHelper.Ok<object>(null, "Hesap başarıyla silindi.");
});

// Notifications API
var notificationsGroup = app.MapGroup("/api/notifications").RequireAuthorization();

notificationsGroup.MapGet("/", async (ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var notifs = await db.Notifications
        .Where(n => n.UserId == userId)
        .OrderByDescending(n => n.CreatedAt)
        .Select(n => new NotificationDto
        {
            Id = n.Id,
            Type = n.Type,
            Message = n.Message,
            Url = n.Url,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        })
        .ToListAsync();
        
    return ResponseHelper.Ok(notifs);
});

notificationsGroup.MapPut("/{id:guid}/read", async (Guid id, ClaimsPrincipal userClaims, AppDbContext db) =>
{
    var userId = Guid.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var notif = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
    if (notif != null)
    {
        notif.IsRead = true;
        await db.SaveChangesAsync();
    }
    return ResponseHelper.Ok<object>(null);
});

app.Run();
}
catch (Exception exception)
{
    // NLog: catch setup errors
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}

public partial class Program { }

// ── HELPERS & INFRASTRUCTURE ──

public static class ResponseHelper
{
    public static IResult Ok<T>(T? value, string message = "Success", int statusCode = 200)
    {
        var response = ApiResponse<T>.Success(value!, message, statusCode);
        return Results.Json(response, statusCode: statusCode);
    }

    public static IResult Error(string message, int statusCode = 400)
    {
        var response = ApiResponse<object>.Error(message, statusCode);
        return Results.Json(response, statusCode: statusCode);
    }
}

public class TranslationStore
{
    public Dictionary<string, Dictionary<string, string>> Languages { get; } = new();

    public TranslationStore(IWebHostEnvironment env)
    {
        var localesPath = Path.Combine(env.ContentRootPath, "locales");
        if (Directory.Exists(localesPath))
        {
            foreach (var file in Directory.GetFiles(localesPath, "*.json"))
            {
                var lang = Path.GetFileNameWithoutExtension(file);
                var json = File.ReadAllText(file);
                Languages[lang] = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
            }
        }
    }
}

public class JsonLocalizer
{
    private readonly TranslationStore _store;
    private string _currentLang = "tr";

    public JsonLocalizer(TranslationStore store)
    {
        _store = store;
    }

    public void SetLanguage(string lang) => _currentLang = lang;

    public string this[string key]
    {
        get
        {
            if (_store.Languages.TryGetValue(_currentLang, out var dict) && dict.TryGetValue(key, out var val))
                return val;
            return key;
        }
    }
}
