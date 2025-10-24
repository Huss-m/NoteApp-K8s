using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Mongo env vars (fallbacks)
string mongoHost = Environment.GetEnvironmentVariable("MONGODB_HOST") ?? "localhost";
string mongoPort = Environment.GetEnvironmentVariable("MONGODB_PORT") ?? "27017";
string mongoDb   = Environment.GetEnvironmentVariable("MONGODB_DATABASE") ?? "NotesDb";
string? mongoUser = Environment.GetEnvironmentVariable("MONGODB_USER");
string? mongoPass = Environment.GetEnvironmentVariable("MONGODB_PASS");

// Connection string
var conn = string.IsNullOrWhiteSpace(mongoUser)
    ? $"mongodb://{mongoHost}:{mongoPort}"
    : $"mongodb://{mongoUser}:{mongoPass}@{mongoHost}:{mongoPort}";

// Register Mongo + Repo
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(conn));
builder.Services.AddScoped<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(mongoDb));
builder.Services.AddScoped<NotesMvc.Models.INoteRepository, NotesMvc.Models.MongoNoteRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Sätt default route till Notes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}");

app.Run();
