using System.Globalization;
using FluentValidation;
using Shop4Devs.Application;
using Shop4Devs.Infrastructure;
using Shop4Devs.WebAPI;

ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("pt-BR");

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Shop")
    ?? throw new InvalidOperationException("The connection string 'Shop' is missing");

builder.Services
    .AddApplication()
    .AddInfrastructure(connectionString)
    .AddProblemDetails()
    .AddExceptionHandler<ApiExceptionHandler>()
    .AddSwaggerGen(options => options.IncludeXmlComments(typeof(Program).Assembly))
    .AddCors(options => options.AddDefaultPolicy(policy => policy
        .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod()))
    // FluentValidation answers for every rule, so a missing field gets the same kind of message as the others.
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

var app = builder.Build();

DatabaseMigrator.Run(connectionString);

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI(options => options.RoutePrefix = string.Empty);
app.UseCors();
app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();
