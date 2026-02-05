using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PolicyDbContext>(options =>
    options.UseNpgsql("Host=localhost;Database=policies;Username=sahithi;Password=divami")); // PostgreSQL database

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/policies", async (PolicyDbContext db) =>
{
    return await db.Policies.ToListAsync();
})
.WithName("GetAllPolicies");

app.MapGet("/policies/{id}", async (int id, PolicyDbContext db) =>
{
    var policy = await db.Policies.FindAsync(id);
    return policy is not null ? Results.Ok(policy) : Results.NotFound();
})
.WithName("GetPolicyById");

app.MapPost("/policies", async (Policy policy, PolicyDbContext db) =>
{
    db.Policies.Add(policy);
    await db.SaveChangesAsync();
    return Results.Created($"/policies/{policy.Id}", policy);
})
.WithName("CreatePolicy");

app.MapPut("/policies/{id}", async (int id, Policy updatedPolicy, PolicyDbContext db) =>
{
    var policy = await db.Policies.FindAsync(id);
    if (policy is null) return Results.NotFound();

    policy.Name = updatedPolicy.Name;
    policy.Description = updatedPolicy.Description;
    policy.StartDate = updatedPolicy.StartDate;
    policy.EndDate = updatedPolicy.EndDate;

    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("UpdatePolicy");

app.MapDelete("/policies/{id}", async (int id, PolicyDbContext db) =>
{
    var policy = await db.Policies.FindAsync(id);
    if (policy is null) return Results.NotFound();

    db.Policies.Remove(policy);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeletePolicy");

app.Run();
