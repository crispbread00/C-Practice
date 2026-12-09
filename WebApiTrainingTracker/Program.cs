using Microsoft.EntityFrameworkCore;
using WebApiTrainingTracker.Data;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration
    .GetConnectionString("TrainingTracker")
    ?? throw new InvalidOperationException(
        "Не найдена строка подключения TrainingTracker.");

builder.Services.AddDbContext<TrainingContext>(
    options => options.UseSqlServer(connectionString));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    string xmlFile =
        $"{typeof(Program).Assembly.GetName().Name}.xml";
    string xmlPath = Path.Combine(
        AppContext.BaseDirectory,
        xmlFile);

    options.IncludeXmlComments(xmlPath);
});

WebApplication app = builder.Build();

// Apply pending migrations on startup (learning project).
using (IServiceScope scope = app.Services.CreateScope())
{
    TrainingContext context = scope.ServiceProvider
        .GetRequiredService<TrainingContext>();

    await context.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

await app.RunAsync();