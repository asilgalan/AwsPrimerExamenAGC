using Amazon.S3;
using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using AwsPrimerExamenAGC.Data;
using AwsPrimerExamenAGC.Repositories;
using AwsPrimerExamenAGC.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddTransient<RepositoryZapatillas>();

builder.Services.AddDefaultAWSOptions(new Amazon.Extensions.NETCore.Setup.AWSOptions
{
    Region = RegionEndpoint.USEast2
});

var secretName = builder.Configuration["AWS:SecretsManager:SecretName"];
if (!string.IsNullOrWhiteSpace(secretName))
{
    try
    {
        using var secretsClient = new AmazonSecretsManagerClient(RegionEndpoint.USEast2);
        var secretResponse = await secretsClient.GetSecretValueAsync(new GetSecretValueRequest
        {
            SecretId = secretName
        });

        if (!string.IsNullOrWhiteSpace(secretResponse.SecretString))
        {
            try
            {
                using var json = JsonDocument.Parse(secretResponse.SecretString);
                if (json.RootElement.TryGetProperty("AWSMYSQL", out var directConn))
                {
                    builder.Configuration["ConnectionStrings:AWSMYSQL"] = directConn.GetString();
                }
                else if (json.RootElement.TryGetProperty("mysql", out var mysqlConn))
                {
                    builder.Configuration["ConnectionStrings:AWSMYSQL"] = mysqlConn.GetString();
                }
                else if (json.RootElement.TryGetProperty("ConnectionStrings", out var connSection)
                         && connSection.TryGetProperty("AWSMYSQL", out var connValue))
                {
                    builder.Configuration["ConnectionStrings:AWSMYSQL"] = connValue.GetString();
                }
            }
            catch (JsonException)
            {
                builder.Configuration["ConnectionStrings:AWSMYSQL"] = secretResponse.SecretString;
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Secrets Manager unavailable: {ex.Message}");
    }
}

builder.Services.AddAWSService<IAmazonS3>();
builder.Services.AddTransient<ServiceStorageS3>();

var connectionString = builder.Configuration.GetConnectionString("AWSMYSQL")
    ?? builder.Configuration["AWSMYSQL"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Missing MySQL connection string. Configure ConnectionStrings:AWSMYSQL or AWSMYSQL.");
}

builder.Services.AddDbContext<ZapatillasContext>(options =>
    options.UseMySQL(connectionString));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
