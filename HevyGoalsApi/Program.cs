using HevyGoalsApi.Controllers;
using HevyGoalsApi.Data;
using HevyGoalsApi.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure MongoDB
var mongoConnectionString = builder.Configuration.GetSection("MongoDB:ConnectionString").Value;
var mongoDatabaseName = builder.Configuration.GetSection("MongoDB:DatabaseName").Value;

builder.Services.AddDbContext<HevyGoalsDbContext>(options =>
    options.UseMongoDB(new MongoClient(mongoConnectionString), mongoDatabaseName!));

// Register controllers
builder.Services.AddScoped<GoalsController>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Goals endpoints
app.MapGet("/goals", (GoalsController controller) => 
    Results.Ok(controller.GetGoals()))
    .WithName("GetGoals");

app.MapGet("/goals/{id}", (string id, GoalsController controller) =>
{
    var goal = controller.GetGoalById(new GoalId(id));
    return goal is not null ? Results.Ok(goal) : Results.NotFound();
})
.WithName("GetGoalById");

app.MapPost("/goals", (Goal goal, GoalsController controller) =>
{
    controller.AddGoal(goal);
    return Results.Created($"/goals/{goal.Id}", goal);
})
.WithName("AddGoal");

app.MapPut("/goals/{id}", (string id, Goal goal, GoalsController controller) =>
{
    var goalId = new GoalId(id);
    var existingGoal = controller.GetGoalById(goalId);
    if (existingGoal is null)
        return Results.NotFound();
    
    goal.Id = goalId;
    controller.UpdateGoal(goal);
    return Results.NoContent();
})
.WithName("UpdateGoal");

app.MapDelete("/goals/{id}", (string id, GoalsController controller) =>
{
    var goalId = new GoalId(id);
    var goal = controller.GetGoalById(goalId);
    if (goal is null)
        return Results.NotFound();
    
    controller.DeleteGoal(goalId);
    return Results.NoContent();
})
.WithName("DeleteGoal");

await app.RunAsync();

