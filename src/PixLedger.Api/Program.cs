using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PixLedger.Application;
using PixLedger.Application.Contracts;
using PixLedger.Application.Services;
using PixLedger.Domain.Exceptions;
using PixLedger.Infrastructure;
using PixLedger.Infrastructure.Persistence;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration).ReadFrom.Services(services).WriteTo.Console());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PixLedgerDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSerilogRequestLogging();
app.MapOpenApi();
app.MapScalarApiReference();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
    }
    catch (DomainException ex)
    {
        context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "pix-ledger" }));

app.MapPost("/accounts", async (OpenAccountRequest request, AccountAppService service, CancellationToken ct) =>
{
    var created = await service.OpenAsync(request, ct);
    return Results.Created($"/accounts/{created.Id}", created);
});

app.MapGet("/accounts/{id:guid}", async (Guid id, AccountAppService service, CancellationToken ct) =>
    Results.Ok(await service.GetAsync(id, ct)));

app.MapPost("/accounts/{id:guid}/pix-keys", async (Guid id, RegisterPixKeyRequest request, AccountAppService service, CancellationToken ct) =>
{
    var created = await service.RegisterKeyAsync(id, request, ct);
    return Results.Created($"/accounts/{id}/pix-keys", created);
});

app.MapGet("/accounts/{id:guid}/pix-keys", async (Guid id, AccountAppService service, CancellationToken ct) =>
    Results.Ok(await service.ListKeysAsync(id, ct)));

app.MapGet("/accounts/{id:guid}/ledger", async (Guid id, PixTransferAppService service, CancellationToken ct) =>
    Results.Ok(await service.ListLedgerAsync(id, ct)));

app.MapPost("/pix/transfers", async (HttpRequest http, TransferPixRequest request, PixTransferAppService service, CancellationToken ct) =>
{
    var idempotencyKey = http.Headers["Idempotency-Key"].ToString();
    var created = await service.TransferAsync(idempotencyKey, request, ct);
    return Results.Created($"/pix/transfers/{created.Id}", created);
});

app.MapGet("/pix/transfers/{id:guid}", async (Guid id, PixTransferAppService service, CancellationToken ct) =>
    Results.Ok(await service.GetAsync(id, ct)));

app.Run();

public partial class Program;
