// this file starts & configures the API
var builder = WebApplication.CreateBuilder(args);

// add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// add CORS to allow Astro frontend to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAstro", builder =>
    {
        builder.WithOrigins("http://localhost:3000", "http://localhost:4321")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// disable HTTPS redirect for easier testing
// app.UseHttpsRedirection();
app.UseCors("AllowAstro");
app.UseAuthorization();
app.MapControllers();

app.Run();
