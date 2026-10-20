using Microsoft.AspNetCore.Http.Features;
using MusicService.Api;
using MusicService.Api.ExceptionHandling;
using MusicService.Application.Service;
using MusicService.Music.Domain;
using MusicService.Music.Infrastructure.File;
using MusicService.SharedKernel.Repos;

var builder = WebApplication.CreateBuilder(args);

// --- Инфраструктура ---
builder.Services.AddControllers();

// Встроенная генерация OpenAPI-документа (Microsoft.AspNetCore.OpenApi, .NET 9+).
// Эндпоинт: GET /openapi/v1.json
builder.Services.AddOpenApi();

// --- Обработка ошибок ---
// Регистрирует DomainExceptionHandler (IExceptionHandler) + ProblemDetails.
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 2L * 1024 * 1024 * 1024; // 2 ГБ
});

// --- Репозитории ---
builder.Services.AddSingleton<IRepository<Artist>>(sp =>
    new ArtistRepository(
        builder.Configuration["Storage:ArtistsFilePath"]
            ?? throw new InvalidOperationException("Storage:ArtistsFilePath is not configured.")));
builder.Services.AddSingleton<IRepository<Song>>(sp =>
    new SongRepository(
        builder.Configuration["Storage:SongsFilePath"]
            ?? throw new InvalidOperationException("Storage:SongsFilePath is not configured.")));
builder.Services.AddSingleton<IRepository<Record>>(sp =>
    new RecordRepository(
        builder.Configuration["Storage:RecordsFilePath"]
            ?? throw new InvalidOperationException("Storage:RecordsFilePath is not configured.")));
builder.Services.AddSingleton<IUploadStorage>(sp =>
    new LocalUploadStorage(
        builder.Configuration["Storage:UploadsPath"]
            ?? throw new InvalidOperationException("Storage:UploadsPath is not configured.")));
builder.Services.AddSingleton<ArtistService>();
builder.Services.AddSingleton<SongService>();
builder.Services.AddSingleton<RecordService>(sp =>
    new(sp.GetRequiredService<IRepository<Record>>(),
        sp.GetRequiredService<IRepository<Song>>(),
        sp.GetRequiredService<IUploadStorage>(),
        builder.Configuration["Storage:MediaPath"]
            ?? throw new InvalidOperationException("Storage:MediaPath is not configured.")));

var app = builder.Build();

// Единая обработка исключений через IExceptionHandler.
// ArgumentException -> 400, KeyNotFoundException -> 404, остальное -> 500.
app.UseExceptionHandler();

StorageInitializer.EnsureStorageInitialized(app);

if (app.Environment.IsDevelopment())
{
    // Открывает JSON-документ: GET /openapi/v1.json
    app.MapOpenApi();

    // Swagger UI (пакет Swashbuckle.AspNetCore.SwaggerUI).
    // UI: GET /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MusicService v1");
        options.DocumentTitle = "MusicService API";
        options.DisplayRequestDuration();
    });
}

app.MapControllers();

app.Run();