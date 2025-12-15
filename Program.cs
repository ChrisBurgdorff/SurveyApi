using Microsoft.EntityFrameworkCore;
using SurveyTool.Data;
using SurveyTool.Routes;

var builder = WebApplication.CreateBuilder(args);

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core
builder.Services.AddDbContext<SurveyDbContext>(options =>
    //options.UseInMemoryDatabase("SurveyDB"));
    options.UseSqlite("Data Source=survey.db"));

// Inject Repository
builder.Services.AddScoped<ISurveyRepository, SurveyRepository>();

var app = builder.Build();

// Configure Swagger UI
app.UseSwagger();
app.UseSwaggerUI(options => {
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = String.Empty;
});

// Register routes
app.MapSurveyRoutes();
app.MapQuestionRoutes();
app.MapResponseRoutes();

// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SurveyDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
