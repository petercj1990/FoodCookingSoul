using FoodCookingSoul.Application.Common;
using FoodCookingSoul.Infrastructure.LLM;
using FoodCookingSoul.Infrastructure.Persistence.Mongo;
using FoodCookingSoul.Infrastructure.Persistence.Postgres;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(FoodCookingSoul.Application.Analysis.AnalyzeRecipeCommand).Assembly));

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

var mongoConnectionString = builder.Configuration.GetConnectionString("Mongo")!;
var mongoClient = new MongoClient(mongoConnectionString);
var mongoDatabase = mongoClient.GetDatabase("foodcookingsoul");
builder.Services.AddSingleton<IMongoDatabase>(mongoDatabase);
builder.Services.AddScoped<IConversationRepository, MongoConversationRepository>();

builder.Services.AddSingleton(_ =>
    new ChatClient("gpt-4o", builder.Configuration["OpenAI:ApiKey"]));
builder.Services.AddScoped<IAnalysisService, OpenAiAnalysisService>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "Bearer";
        options.DefaultChallengeScheme = "Bearer";
    })
    .AddJwtBearer()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Auth:Google:ClientId"]!;
        options.ClientSecret = builder.Configuration["Auth:Google:ClientSecret"]!;
    })
    .AddApple(options =>
    {
        options.ClientId = builder.Configuration["Auth:Apple:ClientId"]!;
        options.TeamId = builder.Configuration["Auth:Apple:TeamId"]!;
        options.KeyId = builder.Configuration["Auth:Apple:KeyId"]!;
        options.PrivateKey = (_, _) =>
            Task.FromResult(builder.Configuration["Auth:Apple:PrivateKey"]!.AsMemory());
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(opt => opt.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
