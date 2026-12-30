using GraphQL_Project.Data;
using GraphQL_Project.Exceptions;
using GraphQL_Project.GraphQL;
using GraphQL_Project.Repositories;
using GraphQL_Project.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectService, ProjectService>();

// Set up GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType(d => d.Name(OperationTypeNames.Query))
    .AddMutationType(d => d.Name(OperationTypeNames.Mutation))
    .AddTypeExtension<EmployeeQuery>()
    .AddTypeExtension<EmployeeMutation>()
    .AddTypeExtension<ProjectQuery>()
    .AddTypeExtension<ProjectMutation>()
    .AddTypeExtension<EmployeeProjectsResolver>()
    .AddDataLoader<ProjectsByEmployeeDataLoader>()
    .AddErrorFilter<ApiErrorFilter>();

var app = builder.Build();

app.UseHttpsRedirection();

// Create /graphql
app.MapGraphQL();

app.Run();
