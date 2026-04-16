using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddSingleton<UserService>();   // in-memory store lives for app lifetime

var app = builder.Build();

// ── Middleware pipeline (order matters) ─────────────────────────────────────
//
// 1. Error handling — outermost wrapper so every exception is caught and
//    returned as a structured JSON response before it reaches the client.
app.UseGlobalErrorHandling();

// 2. Authentication — rejects unauthenticated requests early, before any
//    business logic runs, minimising unnecessary processing.
app.UseTokenAuthentication();

// 3. Logging — innermost layer so we record the *final* status code that
//    was actually sent (including 401s produced by authentication middleware).
app.UseRequestLogging();

// ── Endpoints ────────────────────────────────────────────────────────────────
app.MapControllers();

app.Run();
