var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();

app.UseRouting();
app.MapControllers();
app.UseStaticFiles();
app.MapFallback((HttpContext context) => {
    context.Response.WriteAsync("Welcome");
});

app.Run();
