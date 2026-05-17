using pcr_agent_backend.Services;
using pcr_agent_backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using pcr_agent_backend.Data;

// WebRoot punta a una sibling directory "wwwroot" rispetto alla cartella dei binari.
// Layout di deploy:
//   dist/
//     ├── bin/        ← binari del backend (ContentRoot)
//     └── wwwroot/    ← build del frontend servito come SPA
// In dev questa cartella può non esistere: lo static-files middleware in tal caso non serve nulla.
var webRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "wwwroot"));

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = webRoot
});

// Aggiunge il supporto ai Controller (le nostre classi in Controllers/)
builder.Services.AddControllers();

// Registra AppDbContext nel Dependency Injection container e la connection string "DefaultConnection" dalla configurazione
// in questo modo puoi richiederlo nei costruttori controller, service...
// inoltre imposta PostgreSQL come database per Entity Framework Core, quindi tutte le query che fai 
// tramite AppDbContext saranno eseguite su un database Postgres
// infine usa la connection string “DefaultConnection” dal file di configurazione appsettings.json
// per connettersi al database giusto
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Abilita la possibilità di fare chiamate HTTP (GET, POST) verso server esterni
builder.Services.AddHttpClient();

// Registra il servizio di sincronizzazione con ciclo di vita Scoped.
// Viene creata una nuova istanza di SyncService per ogni richiesta HTTP.
// ISyncService è l'interfaccia, SyncService è l'implementazione concreta.
builder.Services.AddScoped<ISyncService, SyncService>();

// Configura la policy CORS per permettere al frontend React di chiamare il backend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Registra i servizi nella Dependency Injection
builder.Services.AddScoped<IApparatoService, ApparatoService>();
builder.Services.AddScoped<IEnteService, EnteService>();
builder.Services.AddScoped<IVariabileService, VariabileService>();
builder.Services.AddScoped<ITemplateDeviceService, TemplateDeviceService>();
builder.Services.AddSingleton<ISimulazioneService, SimulazioneService>();
    
// SWAGGER
// Permette a Swagger di scoprire automaticamente gli endpoint del progetto
builder.Services.AddEndpointsApiExplorer();
// Genera la documentazione OpenAPI leggendo i controller
builder.Services.AddSwaggerGen();

// Costruisce l'applicazione con tutti i servizi registrati sopra
var app = builder.Build();

// AUTO-MIGRATION + AUTO-SYNC ALL'AVVIO
// Applica eventuali migrazioni EF Core pendenti e poi esegue una sincronizzazione iniziale
// con il sistema esterno. Errori sulla sync non bloccano l'avvio: vengono solo loggati.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        logger.LogInformation("Migrazioni EF Core applicate.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Errore durante l'applicazione delle migrazioni.");
        throw;
    }

    try
    {
        var syncService = services.GetRequiredService<ISyncService>();
        var risultato = await syncService.EseguiSincronizzazioneAsync();
        logger.LogInformation("Sync iniziale: {Risultato}", risultato);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Sync iniziale fallita. L'app continua a partire.");
    }
}

// SWAGGER MIDDLEWARE
// Attiva Swagger solo in ambiente di sviluppo (non in produzione)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // genera il file JSON della documentazione
    app.UseSwaggerUI();     // serve l'interfaccia grafica su /swagger
}

// Redirige automaticamente le chiamate HTTP verso HTTPS
app.UseHttpsRedirection();


// Attiva la policy CORS definita sopra — deve stare prima di UseAuthorization e MapControllers
app.UseCors("AllowReactApp");


// SPA STATIC SERVING
// Serve i file statici del frontend (index.html + bundle JS/CSS) dalla wwwroot.
// UseDefaultFiles deve precedere UseStaticFiles per servire index.html sulla root "/".
app.UseDefaultFiles();
app.UseStaticFiles();


// Attiva il middleware di autorizzazione (per ora non usato, ma serve per il futuro)
app.UseAuthorization();


// Collega le route HTTP ai Controller corrispondenti
app.MapControllers();


// SPA FALLBACK
// Per qualsiasi rotta che non corrisponda a un controller né a un file statico,
// restituisce index.html così la SPA può gestire il client-side routing.
app.MapFallbackToFile("index.html");


// Avvia il server e mette in ascolto le richieste
app.Run();