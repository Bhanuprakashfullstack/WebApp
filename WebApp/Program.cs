
using Microsoft.AspNetCore.Authentication;

using WebApp;
using WebApp.Service;
using WebApp.Middleware;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<IAuthenticateService, Authenticationservice>();

var app = builder.Build();

app.UseMiddleware<AuthenticationMiddelware>();




//app.UseMiddleware<HttpcontextMiddleware>();


//builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();



//app.UseMiddleware<AuthenticationMiddleware>();

//1st Middleware
//app.UseHttpcontextMiddlewareDemo();

//2nd Middleware



// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
