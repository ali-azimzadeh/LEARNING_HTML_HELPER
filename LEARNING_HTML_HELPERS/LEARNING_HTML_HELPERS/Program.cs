var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
//builder.Services.AddMvc();

var app = builder.Build();

app.MapRazorPages();

//app.MapDefaultControllerRoute();

app.Run();
