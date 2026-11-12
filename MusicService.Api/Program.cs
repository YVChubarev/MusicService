using FluentValidation;
using Microsoft.AspNetCore.StaticFiles;
using MusicService.Api.Endpoints;
using MusicService.Api.Options;
using MusicService.Api.Providers;
using MusicService.Api.Services;
using MusicService.Api.Services.BackgroundServices;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


builder.Host.UseSerilog((context, loggerConfiguration) =>
    loggerConfiguration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddSingleton<IMusicCatalog, InMemoryMusicCatalog>();
builder.Services.AddSingleton<MusicFileExtensionContentTypeProvider>();
builder.Services.AddHostedService<CatalogScannerService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.Configure<AudioStorageOptions>(builder.Configuration.GetSection("AudioStorage"));

var app = builder.Build();

app.UseSerilogRequestLogging();

app.MapSongs();

app.Run();
