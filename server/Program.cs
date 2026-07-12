var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularLocalhost", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Error handling middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 500;
        
        await context.Response.WriteAsJsonAsync(new 
        { 
            error = "An unexpected error occurred",
            code = "INTERNAL_SERVER_ERROR"
        });
    }
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AngularLocalhost");

app.UseAuthorization();

app.MapControllers();

app.Run();
