using BusinessLogicLayer;
using DataAccessLayer;
using DataAccessLayer.Context;
using ProductsMicroservice.API.APIEndpoints;
using ProductsMicroservice.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Capas del proyecto (Acceso a datos + Lógica de negocio)
builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer();

// Swagger: documentación automática de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: permite las solicitudes desde el frontend Angular
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Manejo global de excepciones (debe ir primero en el pipeline)
app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

// Endpoints de productos
app.MapProductAPIEndpoints();

// Opcional: crea la base de datos y la tabla automáticamente si no existen
if (builder.Configuration.GetValue<bool>("Database:AutoCreate"))
{
    using IServiceScope scope = app.Services.CreateScope();
    ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
