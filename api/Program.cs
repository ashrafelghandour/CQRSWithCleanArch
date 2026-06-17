using Application;
using Application.Behaviors;
using Application.Common;
using FluentValidation;
using infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// RegisterServices

builder.Services.AddDbContext<AppDBContext>(op => op.UseSqlite("Data Source=Todo.db"));
builder.Services.AddMediatR(ops =>
{
 ops.RegisterServicesFromAssembly(typeof(IAssembleMarker).Assembly);
});
builder.Services.AddValidatorsFromAssembly(typeof(IAssembleMarker).Assembly);


builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddScoped<IAppDbContext, AppDBContext>();



var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
