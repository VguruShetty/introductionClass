var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();//comment 

app.MapGet("/", () => "Hello World!");

app.Run();
