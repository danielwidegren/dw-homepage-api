using Azure.Identity;
using Azure.Storage.Blobs;
using dw_homepage_api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton(new SongService());

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    builder.Configuration.AddUserSecrets<Program>();
}

app.UseHttpsRedirection();
app.UseCors("Angular");

app.MapGet("/songs", (SongService songService) =>
{
    var songs = songService.GetSongs();
    var releases = songService.GetReleases();
    var result = new Dictionary<string, object[]>
    {
        { "data", songs },
        { "releases", releases }
    };
    return Results.Ok(result);
})
.WithName("GetSongs");

var connectionString = builder.Configuration["BlobConnectionString"];

app.MapGet("/play/{filename}", async (string filename) =>
{
    BlobClient? blobClient = null;
    if (app.Environment.IsDevelopment())
    {
        blobClient = new BlobContainerClient(connectionString, "music1").GetBlobClient(filename);
    }
    else
    {
        var blobServiceClient = new BlobServiceClient(new Uri("https://music.blob.core.windows.net/"), new DefaultAzureCredential());
        var containerClient = blobServiceClient.GetBlobContainerClient("music1");
        blobClient = containerClient.GetBlobClient(filename);
    }

    if (blobClient == null)
    {
        return Results.InternalServerError();
    }

    if (!await blobClient.ExistsAsync())
    {
        return Results.NotFound();
    }

    var blobStream = await blobClient.OpenReadAsync();
    var mimeType = "audio/wav";
    return Results.File(blobStream, contentType: mimeType, fileDownloadName: filename, enableRangeProcessing: true);
})
.WithName("playFile");

app.MapPost("/contact", (ContactRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Email))
    {
        return Results.BadRequest("Email is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest("Message is required.");
    }

    return Results.Ok();
});

app.Run();
