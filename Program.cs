using System.Net.Mime;
using FocusBot.Common;
using FocusBot.Data;
using FocusBot.Modules.Hangfire;
using FocusBot.Modules.Telegram;
using FocusBot.Modules.User;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebApp();

builder.AddSerilog();
builder.AddHangfire();
builder.AddTelegram();
builder.AddUser();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<MainContext>();
    dbContext.Database.Migrate();
}

app.UseTheHangfire();

app.UseStaticFiles();

app.UseRouting();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();