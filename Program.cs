using BookAPI.Data;
using BookAPI.Interfaces.Actions;
using BookAPI.Interfaces.Books;
using BookAPI.Interfaces.Users;
using BookAPI.Repositories.Actions;
using BookAPI.Repositories.Books;
using BookAPI.Repositories.Users;


var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.AddSingleton<MongoDbContext>();
// Add services to the container.

builder.Services.AddHttpClient();
builder.Services.AddScoped<IBookRepositories, BookRepositories>();
builder.Services.AddScoped<IAuthRepositories, AuthRepositories>();
builder.Services.AddScoped<ILikeRepositories, LikeRepositories>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
