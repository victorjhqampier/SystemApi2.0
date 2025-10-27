using Application;
using ApiUserManagement.Handlers;
using SystemWorkerServices;

/* ********************************************************************************************************          
# * Copyright © 2025 Arify Labs - All rights reserved.   
# * 
# * Info                  : System API Template.
# *
# * By                    : Victor Jhampier Caxi Maquera
# * Email/Mobile/Phone    : victorjhampier@gmail.com | 968991*14
# *
# * Creation date         : 03/08/2025
# * 
# **********************************************************************************************************/

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Health Checks
builder.Services.AddHealthChecks();

builder.Services.AddApplicationServices(builder.Configuration, builder.Environment.IsDevelopment());
//builder.Services.ConfigureJwtKeycloak(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.ConfigureJwtAuthentication(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.ConfigureJwtScopes(builder.Configuration, builder.Environment.IsDevelopment());
//builder.Services.ConfigureArixAuthentication(builder.Configuration);

// ***** Added Queue Worker Services *****
builder.Services.AddQueueWorkerServices();

var app = builder.Build();
app.Use(async (context, next) =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    await next.Invoke();
    if (context.Response.StatusCode != 200)
        logger.LogWarning("{Method} {StatusCode} {Path}", context.Request.Method, context.Response.StatusCode, context.Request.Path);
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Add Custom Header Response
//app.Use(async (context, next) =>
//{
//    context?.Response?.Headers?.Add("Access-Control-Allow-Origin", "*");
//    await next();
//});

// Add custom JWT Authentication
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
