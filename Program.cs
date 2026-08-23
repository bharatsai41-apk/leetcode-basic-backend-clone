var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
string inlineConnectionString = "Server=localhost;Port=3306;Database=leetcode_db;User=root;Password=1234;";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        inlineConnectionString,
        ServerVersion.AutoDetect(inlineConnectionString) 
    ));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

