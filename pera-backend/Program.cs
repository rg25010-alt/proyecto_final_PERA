using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.GraphQL;
using Pera.Backend.Seguridad;
using Pera.Backend.Services.Email;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Falta configurar ConnectionStrings:Default");

builder.Services.AgregarSeguridadPera(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UsuarioActual>();
builder.Services.AddScoped<ServicioAcceso>();

builder.Services.AddDbContext<PeraDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

var ajustesSmtp = SmtpSettings.Bind(builder.Configuration);
builder.Services.AddSingleton(ajustesSmtp);
builder.Services.AddSingleton<IEmailService, MailKitEmailService>();
builder.Services.AddHostedService<NotificacionEmailWorker>();

builder.Services
    .AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Query>()
    .AddTypeExtension<AuthQueries>()
    .AddTypeExtension<CatalogosQueries>()
    .AddTypeExtension<DocentesQueries>()
    .AddTypeExtension<EstudiantesQueries>()
    .AddTypeExtension<SesionesQueries>()
    .AddTypeExtension<SeguimientoQueries>()
    .AddTypeExtension<NotificacionesQueries>()
    .AddTypeExtension<HabilitacionesEgresoQueries>()
    .AddTypeExtension<ReportesQueries>()
    .AddMutationType<Mutation>()
    .AddTypeExtension<AuthMutations>()
    .AddTypeExtension<EstudiantesMutations>()
    .AddTypeExtension<SesionesMutations>()
    .AddTypeExtension<SeguimientoMutations>()
    .AddTypeExtension<NotificacionesMutations>()
    .AddTypeExtension<HabilitacionesEgresoMutations>()
    .AddTypeExtension<DocentesMutations>()
    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = builder.Environment.IsDevelopment());


builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularLocal", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "http://127.0.0.1:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();


app.UseCors("AngularLocal");
app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL();

app.Run();
