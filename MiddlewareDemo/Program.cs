var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    Console.WriteLine("Request: " + context.Request.Path);

    await next();

    Console.WriteLine("Response Status: " + context.Response.StatusCode);
});

app.UseExceptionHandler("/error");

app.Map("/error", async context =>
{
    await context.Response.WriteAsync("An error occurred.");
});

app.Use(async (context, next) =>
{
    context.Response.Headers.Add(
        "Content-Security-Policy",
        "default-src 'self'"
    );

    await next();
});

app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/index.html"));
app.Run();