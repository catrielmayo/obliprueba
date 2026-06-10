using CasosDeUso.InterfacesCasosDeUso.ICUAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUObservacion;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICURol;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuario;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosUsoAuditoria;
using LogicaAplicacion.CasosUsoEnumerado;
using LogicaAplicacion.CasosUsoEquipo;
using LogicaAplicacion.CasosUsoObservacion;
using LogicaAplicacion.CasosUsoPrestamo;
using LogicaAplicacion.CasosUsoUsuario;
using LogicaNegocio.InterfacesRepositorios;
using LogicaNegocio.InterfacesServicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
builder.Services.AddScoped<IRepositorioPrestamo, RepositorioPrestamo>();
builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();
builder.Services.AddScoped<IRepositorioObservacion, RepositorioObservacion>();
builder.Services.AddScoped<ICULoginUsuario, CULoginUsuario>();
builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
builder.Services.AddScoped<ICUListadoRol, CUListadoRol>();
builder.Services.AddScoped<ICUAltaTelescopio, CUAltaTelescopio>();
builder.Services.AddScoped<ICUAltaCamara, CUAltaCamara>();
builder.Services.AddScoped<ICUAltaMontura, CUAltaMontura>();
builder.Services.AddScoped<ICUAltaOcular, CUAltaOcular>();
builder.Services.AddScoped<ICUEliminarEquipo, CUEliminarEquipo>();
builder.Services.AddScoped<ICUEditarEquipo, CUEditarEquipo>();
builder.Services.AddScoped<ICUBuscarEquipo, CUBuscarEquipo>();
builder.Services.AddScoped<ICUListarEquipos, CUListarEquipos>();
builder.Services.AddScoped<ICUAltaPrestamo, CUAltaPrestamo>();
builder.Services.AddScoped<ICUDevolucionPrestamo, CUDevolucionPrestamo>();
builder.Services.AddScoped<ICURegistroAuditoria, CURegistroAuditoria>();
builder.Services.AddScoped<ICUAltaObservacion, CUAltaObservacion>();
builder.Services.AddScoped<ICUListarPrestamosUsuarioLogueado, CUListarPrestamosUsuarioLogueado>();
builder.Services.AddScoped<ICUObtenerObjetosCelestes, CUObtenerObjetosCelestes>();
builder.Services.AddScoped<ICUListarUsuarioConPrestamoActivo, CUListarUsuarioConPrestamoActivo>();
builder.Services.AddScoped<ICUAltaPrestamo, CUAltaPrestamo>();
builder.Services.AddScoped<ICUListarPrestamosDeUsuario, CUListarPrestamosDeUsuario>();
builder.Services.AddScoped<ICUListarUsuarios, CUListarUsuarios>();
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();


string cadenaConexion = builder.Configuration.GetConnectionString("CadenaConexion");
builder.Services.AddDbContext<StellarMindsContexto>(opt => opt.UseSqlServer(cadenaConexion));

var claveSecreta = "ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=";

builder.Services.AddAuthentication(aut =>
{
    aut.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    aut.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(aut =>
{
    aut.RequireHttpsMetadata = false;
    aut.SaveToken = true;
    aut.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(claveSecreta)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true
    };
});

//GEMINI
builder.Services.AddHttpClient<IServicioEvaluacionIA, EvaluadorGemini>(c =>
{
    c.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
});



var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
